namespace AutoMagicalBallPower.Core;

public enum Phase { Idle, WaitingForQueue, WaitingForCommence, InDuty, WaitingForCompletion, WaitingForExit, Stopped, Failed }
public enum QueueKind { Leveling, HighLevel, Trials, NormalRaids, AllianceRaids }
public enum QueueStatus { None, Queued, Ready, DutyEntered }
public enum RunResult { Unknown, Cleared, Failed, Abandoned }

public sealed record Settings(QueueKind Roulette, int TargetClears, TimeSpan QueueTimeout, TimeSpan DutyTimeout,
    bool AutoAcceptMatch = true, bool AutoStartAutoDuty = true, bool AcceptRaise = true)
{
    public void Validate() {
        if (TargetClears < 1 || TargetClears > 100) throw new ArgumentOutOfRangeException(nameof(TargetClears));
        if (QueueTimeout <= TimeSpan.Zero || DutyTimeout <= TimeSpan.Zero) throw new ArgumentException("Timeouts must be positive");
    }
}

// Implement using verified CN Dalamud interfaces, not guessed UI callback IDs.
public interface IGameBridge {
    DateTimeOffset UtcNow { get; }
    bool IsLoggedIn { get; }
    bool IsInDuty { get; }
    bool IsDead { get; }
    bool IsRaisePromptVisible { get; }
    QueueStatus QueueStatus { get; }
    RunResult LastDutyResult { get; }
    bool QueueRoulette(QueueKind roulette);
    bool AcceptCommence();
    bool StartAutoDuty();
    bool AcceptRaise();
    void Log(string message);
}

public sealed class Controller {
    private readonly IGameBridge game;
    private Settings? settings;
    private DateTimeOffset phaseStarted;
    private bool dutyClearRecorded;
    private bool autodutyStarted;
    private bool raiseRequestSent;
    public Phase Phase { get; private set; } = Phase.Idle;
    public int CompletedRuns { get; private set; }
    public string Status { get; private set; } = "Not started";
    public Controller(IGameBridge game) => this.game = game;
    public void Start(Settings selected) {
        if (Phase is not Phase.Idle and not Phase.Stopped and not Phase.Failed) throw new InvalidOperationException("Already active");
        selected.Validate();
        if (!game.IsLoggedIn || game.IsInDuty || game.QueueStatus != QueueStatus.None)
            throw new InvalidOperationException("Start while logged in, outside duties, with no active queue");
        settings = selected;
        CompletedRuns = 0;
        Enter(Phase.WaitingForQueue, "Starting queue cycle");
    }
    public void Stop(string reason = "Stopped by user") => Enter(Phase.Stopped, reason);
    public void Tick() {
        if (settings is null || Phase is Phase.Idle or Phase.Failed or Phase.Stopped) return;
        if (!game.IsLoggedIn) { Stop("Logged out"); return; }
        if (Phase is Phase.InDuty or Phase.WaitingForCompletion) {
            if (!game.IsDead) raiseRequestSent = false;
            else if (settings.AcceptRaise && game.IsRaisePromptVisible && !raiseRequestSent) {
                raiseRequestSent = game.AcceptRaise();
                if (raiseRequestSent) game.Log("Accepted player resurrection");
            }
        }
        switch (Phase) {
            case Phase.WaitingForQueue:
                if (game.QueueRoulette(settings.Roulette)) Enter(Phase.WaitingForCommence, "Roulette queued");
                else Fail("Queue adapter could not submit the selected roulette");
                break;
            case Phase.WaitingForCommence:
                if (game.IsInDuty || game.QueueStatus == QueueStatus.DutyEntered) { EnterDuty(); break; }
                if (game.QueueStatus == QueueStatus.Ready && settings.AutoAcceptMatch)
                    if (!game.AcceptCommence()) game.Log("Commence prompt not accepted; awaiting verified match");
                if (Elapsed() > settings.QueueTimeout) Fail("Queue/match timeout");
                break;
            case Phase.InDuty:
                if (!game.IsInDuty) { Fail("Exited duty before a confirmed clear"); break; }
                if (settings.AutoStartAutoDuty && !autodutyStarted) {
                    autodutyStarted = game.StartAutoDuty();
                    if (!autodutyStarted) { Fail("AutoDuty start not confirmed"); break; }
                }
                Enter(Phase.WaitingForCompletion, "Duty active");
                break;
            case Phase.WaitingForCompletion:
                if (game.LastDutyResult == RunResult.Cleared && !dutyClearRecorded) {
                    dutyClearRecorded = true;
                    CompletedRuns++;
                    Enter(Phase.WaitingForExit, $"Clear confirmed ({CompletedRuns}/{settings.TargetClears})");
                    break;
                }
                if (!game.IsInDuty) { Fail("Duty left without confirmed completion"); break; }
                if (Elapsed() > settings.DutyTimeout) Fail("Duty timeout");
                break;
            case Phase.WaitingForExit:
                if (!game.IsInDuty) {
                    if (CompletedRuns >= settings.TargetClears) Stop("Target clear count reached");
                    else Enter(Phase.WaitingForQueue, "Ready for next roulette");
                } else if (Elapsed() > settings.DutyTimeout) Fail("Exit timeout; player action required");
                break;
        }
    }
    private void EnterDuty() { dutyClearRecorded = false; autodutyStarted = false; raiseRequestSent = false; Enter(Phase.InDuty, "Entered duty"); }
    private TimeSpan Elapsed() => game.UtcNow - phaseStarted;
    private void Enter(Phase next, string message) { Phase = next; phaseStarted = game.UtcNow; Status = message; game.Log($"[{Phase}] {message}"); }
    private void Fail(string reason) => Enter(Phase.Failed, reason);
}

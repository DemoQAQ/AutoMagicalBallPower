using AutoMagicalBallPower.Core;

var game = new FakeGame();
var ctl = new Controller(game);
ctl.Start(new Settings(QueueKind.NormalRaids, 2, TimeSpan.FromMinutes(10), TimeSpan.FromMinutes(30)));
for (int run = 0; run < 2; run++) {
    ctl.Tick(); Assert(ctl.Phase == Phase.WaitingForCommence, "queue");
    game.QueueStatus = QueueStatus.Ready;
    ctl.Tick(); Assert(game.AcceptCount == run+1, "accept match");
    game.IsInDuty = true; game.QueueStatus = QueueStatus.DutyEntered;
    ctl.Tick(); ctl.Tick(); Assert(game.AutoDutyStarts == run+1, "start AutoDuty once");
    game.IsDead = true; game.IsRaisePromptVisible = true;
    ctl.Tick(); ctl.Tick(); Assert(game.Raises == run+1, "raise once per death");
    game.IsDead = false; game.IsRaisePromptVisible = false;
    game.LastDutyResult = RunResult.Cleared;
    ctl.Tick(); Assert(ctl.CompletedRuns == run+1, "clear recorded once");
    ctl.Tick(); Assert(ctl.CompletedRuns == run+1, "no double count");
    game.IsInDuty = false; game.QueueStatus = QueueStatus.None; game.LastDutyResult = RunResult.Unknown;
    ctl.Tick();
}
Assert(ctl.Phase == Phase.Stopped, "completed");
Console.WriteLine("PASS: queue -> accept -> duty -> AutoDuty -> raise -> confirmed clear -> repeat x2");

var interrupted = new FakeGame(); var c2 = new Controller(interrupted);
c2.Start(new Settings(QueueKind.Trials,1,TimeSpan.FromMinutes(1),TimeSpan.FromMinutes(2)));
c2.Tick(); interrupted.QueueStatus = QueueStatus.DutyEntered; interrupted.IsInDuty = true; c2.Tick(); c2.Tick();
interrupted.IsInDuty = false; c2.Tick(); Assert(c2.Phase == Phase.Failed && c2.CompletedRuns == 0, "exit is not success");
Console.WriteLine("PASS: premature duty exit never counts as clear");

AutoMagicalBallPower.Smoke.GuidedSmoke.Run();

static void Assert(bool ok, string label) { if (!ok) throw new Exception("FAILED: " + label); }
sealed class FakeGame : IGameBridge {
    public DateTimeOffset UtcNow => DateTimeOffset.UtcNow;
    public bool IsLoggedIn => true;
    public bool IsInDuty {get;set;}
    public bool IsDead {get;set;}
    public bool IsRaisePromptVisible {get;set;}
    public QueueStatus QueueStatus {get;set;}
    public RunResult LastDutyResult {get;set;}
    public int AcceptCount, AutoDutyStarts, Raises;
    public bool QueueRoulette(QueueKind _) {QueueStatus=QueueStatus.Queued; return true;}
    public bool AcceptCommence() {AcceptCount++; QueueStatus=QueueStatus.Queued; return true;}
    public bool StartAutoDuty() {AutoDutyStarts++; return true;}
    public bool AcceptRaise() {Raises++; return true;}
    public void Log(string message) => Console.WriteLine(message);
}

namespace AutoMagicalBallPower.Core;

/// <summary>
/// Session tracker for roulette duties queued manually. Unlike Controller, this has no
/// capability to press game UI. DutyCompleted is the only source of a successful clear.
/// </summary>
public sealed class GuidedSession {
    public bool Armed { get; private set; }
    public int TargetClears { get; private set; }
    public int CompletedClears { get; private set; }
    public bool InsideDuty { get; private set; }
    public bool DutyStarted { get; private set; }
    public bool AutoDutyCommandSent { get; private set; }
    public string Status { get; private set; } = "Not armed";
    private bool clearRecorded;

    public void Arm(int targetClears, bool currentlyInDuty) {
        if (targetClears is < 1 or > 100) throw new ArgumentOutOfRangeException(nameof(targetClears));
        if (currentlyInDuty) throw new InvalidOperationException("Arm outside a duty to prevent attaching mid-instance");
        TargetClears = targetClears; CompletedClears = 0;
        InsideDuty = false; DutyStarted = false;
        AutoDutyCommandSent = false; clearRecorded = false;
        Armed = true; Status = "Armed; queue the selected roulette manually";
    }

    public void Disarm(string reason = "Stopped") { Armed = false; Status = reason; }

    public bool Observe(bool isInDuty, bool dutyStarted) {
        if (!Armed) return false;
        bool entered = isInDuty && !InsideDuty;
        if (entered) {
            InsideDuty = true; DutyStarted = false; AutoDutyCommandSent = false;
            clearRecorded = false; Status = "Entered a duty";
        }
        if (isInDuty && dutyStarted) DutyStarted = true;
        if (!isInDuty && InsideDuty) {
            InsideDuty = false; DutyStarted = false; AutoDutyCommandSent = false;
            if (!clearRecorded) Status = "Exited without confirmed clear; not counted";
            else if (CompletedClears < TargetClears) Status = "Clear counted; queue next roulette manually";
        }
        return entered;
    }

    /// <returns>True once per duty instance only.</returns>
    public bool OnDutyCompleted() {
        if (!Armed || !InsideDuty || clearRecorded) return false;
        clearRecorded = true; CompletedClears++;
        Status = $"Confirmed clear {CompletedClears}/{TargetClears}";
        if (CompletedClears >= TargetClears) Disarm("Target clear count reached");
        return true;
    }

    public bool CanStartAutoDuty => Armed && InsideDuty && DutyStarted && !AutoDutyCommandSent;
    public void RecordAutoDutySent() { if (CanStartAutoDuty) AutoDutyCommandSent = true; }
}

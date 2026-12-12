using AutoMagicalBallPower.Core;

namespace AutoMagicalBallPower.Smoke;
public static class GuidedSmoke {
    public static void Run() {
        var session = new GuidedSession();
        session.Arm(2, false);
        Check(!session.OnDutyCompleted(), "no pre-duty completion");
        session.Observe(true, false);
        Check(!session.CanStartAutoDuty, "not started");
        session.Observe(true, true);
        Check(session.CanStartAutoDuty, "should start AD");
        session.RecordAutoDutySent();
        Check(!session.CanStartAutoDuty, "dispatch only once");
        Check(session.OnDutyCompleted(), "first clear");
        Check(!session.OnDutyCompleted(), "duplicate event ignored");
        session.Observe(false, false);
        Check(session.CompletedClears == 1 && session.Armed, "first clear registered");
        session.Observe(true, true);
        session.Observe(false, false);
        Check(session.CompletedClears == 1, "abandoned instance not counted");
        session.Observe(true, true);
        Check(session.OnDutyCompleted(), "second clear");
        Check(!session.Armed && session.CompletedClears == 2, "target automatically disarmed");
        Console.WriteLine("PASS: guided clear events, abandoned instance, AD once, target stop");
    }
    private static void Check(bool b, string s) { if (!b) throw new Exception("GuidedSmoke failed: " + s); }
}

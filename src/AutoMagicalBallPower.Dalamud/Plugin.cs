using System.Numerics;
using AutoMagicalBallPower.Core;
using Dalamud.Bindings.ImGui;
using Dalamud.Game.Command;
using Dalamud.Game.ClientState.Conditions;
using Dalamud.Interface.Windowing;
using Dalamud.IoC;
using Dalamud.Plugin;
using Dalamud.Plugin.Services;

namespace AutoMagicalBallPower.Dalamud;

/// <summary>
/// CN Dalamud guided integration. No unverified UI callbacks or raw game memory.
/// Roulette selection, queue confirmation and resurrection remain user-controlled.
/// </summary>
public sealed class Plugin : IDalamudPlugin {
    [PluginService] internal static IDalamudPluginInterface Interface { get; private set; } = null!;
    [PluginService] internal static ICommandManager Commands { get; private set; } = null!;
    [PluginService] internal static IClientState Client { get; private set; } = null!;
    [PluginService] internal static ICondition Conditions { get; private set; } = null!;
    [PluginService] internal static IFramework Framework { get; private set; } = null!;
    [PluginService] internal static IDutyState Duty { get; private set; } = null!;
    [PluginService] internal static IGameGui GameGui { get; private set; } = null!;
    [PluginService] internal static IPluginLog Log { get; private set; } = null!;

    private readonly WindowSystem windows = new("AutoMagicalBallPower");
    private readonly MainWindow main;
    private readonly GuidedSession guided = new();
    private const string Command = "/ambp";
    private bool autoStartAd;
    private bool loggedIn;
    private bool inDuty;
    private bool commencePrompt;
    private int targetRuns = 3;
    private string lastAutoDutyResult = "Not requested";

    public Plugin() {
        main = new MainWindow(this);
        windows.AddWindow(main);
        Commands.AddHandler(Command, new CommandInfo((_, _) => main.Toggle()) {
            HelpMessage = "打开 AutoMagicalBallPower 国服引导模式"
        });
        Framework.Update += OnFrame;
        Duty.DutyCompleted += OnDutyCompleted;
        Interface.UiBuilder.Draw += windows.Draw;
        Interface.UiBuilder.OpenMainUi += Open;
        Interface.UiBuilder.OpenConfigUi += Open;
        Log.Information("AutoMagicalBallPower guided mode initialized (no automatic queue/commence/raise).");
    }
    private void OnDutyCompleted(Dalamud.Game.DutyState.IDutyStateEventArgs _) {
        // Trusted service event: leaving an instance by itself is NOT a clear.
        if (guided.OnDutyCompleted())
            Log.Information($"AutoMagicalBallPower: confirmed clear {guided.CompletedClears}/{guided.TargetClears}");
    }
    private void OnFrame(IFramework _) {
        loggedIn = Client.IsLoggedIn;
        inDuty = Conditions[ConditionFlag.BoundByDuty];
        // Read-only pop detection; do not click buttons without verified CN callback mapping.
        commencePrompt = GameGui.GetAddonByName("ContentsFinderConfirm") != nint.Zero;
        if (!loggedIn) {
            if (guided.Armed) guided.Disarm("Logged out");
            return;
        }
        guided.Observe(inDuty, inDuty && Duty.IsDutyStarted);
        if (!autoStartAd || !guided.CanStartAutoDuty) return;
        // AutoDuty upstream registers /ad start as a route navigation command.
        // Check command handler presence; "sent" is NOT equivalent to confirmed running.
        if (!Commands.Commands.ContainsKey("/ad")) {
            lastAutoDutyResult = "AutoDuty /ad command not registered";
            autoStartAd = false;
            return;
        }
        try {
            bool dispatched = Commands.ProcessCommand("/ad start");
            if (dispatched) {
                guided.RecordAutoDutySent();
                lastAutoDutyResult = "Dispatched /ad start (route execution not confirmed)";
                Log.Information(lastAutoDutyResult);
            } else {
                lastAutoDutyResult = "Unable to dispatch /ad start";
                autoStartAd = false;
            }
        } catch (Exception ex) {
            lastAutoDutyResult = $"AutoDuty command error: {ex.GetType().Name}";
            Log.Error(ex, "AutoDuty command dispatch failed");
            autoStartAd = false;
        }
    }
    private void Open() => main.IsOpen = true;

    public void Dispose() {
        guided.Disarm("Plugin unloaded");
        Framework.Update -= OnFrame;
        Duty.DutyCompleted -= OnDutyCompleted;
        Interface.UiBuilder.Draw -= windows.Draw;
        Interface.UiBuilder.OpenMainUi -= Open;
        Interface.UiBuilder.OpenConfigUi -= Open;
        Commands.RemoveHandler(Command);
        windows.RemoveAllWindows();
    }

    private sealed class MainWindow : Window {
        private readonly Plugin owner;
        public MainWindow(Plugin plugin) : base("AutoMagicalBallPower | 国服引导模式") {
            owner = plugin;
            SizeConstraints = new WindowSizeConstraints {
                MinimumSize = new Vector2(520, 360), MaximumSize = new Vector2(950, 760)
            };
        }
        public override void Draw() {
            ImGui.TextWrapped("当前：手动选择日随/报名/接受匹配/接受复活；支持自动统计真实通关，并可选在入本后发送一次 AutoDuty 启动命令。");
            ImGui.Separator();
            ImGui.Text($"已登录：{owner.loggedIn}  副本内：{owner.inDuty}  已开战：{Duty.IsDutyStarted}");
            ImGui.Text($"匹配确认窗口（只读探测）：{owner.commencePrompt}");
            ImGui.Text($"AutoDuty /ad 命令已注册：{Commands.Commands.ContainsKey("/ad")}");
            ImGui.Separator();
            if (!owner.guided.Armed) {
                ImGui.InputInt("目标通关次数", ref owner.targetRuns);
                ImGui.Checkbox("入本开战后自动发送 /ad start（测试功能）", ref owner.autoStartAd);
                if (ImGui.Button("开始通关记录（需要自行排队）")) {
                    try {
                        if (!owner.loggedIn) throw new InvalidOperationException("请先登录角色");
                        owner.guided.Arm(owner.targetRuns, owner.inDuty);
                        owner.lastAutoDutyResult = "Not requested";
                    } catch (Exception ex) { owner.lastAutoDutyResult = ex.Message; }
                }
            } else if (ImGui.Button("立即停止记录")) owner.guided.Disarm();
            ImGui.Text($"确认通关：{owner.guided.CompletedClears}/{owner.guided.TargetClears}");
            ImGui.TextWrapped($"状态：{owner.guided.Status}");
            ImGui.TextWrapped($"AutoDuty：{owner.lastAutoDutyResult}");
            ImGui.Separator();
            ImGui.TextWrapped("未实现：自动选择日随、提交报名、自动点击参加、自动接受玩家复活。请不要将本版本用于无人值守真人匹配。");
        }
    }
}

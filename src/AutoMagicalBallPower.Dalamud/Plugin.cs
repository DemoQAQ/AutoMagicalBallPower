using System.Numerics;
using Dalamud.Bindings.ImGui;
using Dalamud.Game.Command;
using Dalamud.Game.ClientState.Conditions;
using Dalamud.Interface.Windowing;
using Dalamud.IoC;
using Dalamud.Plugin;
using Dalamud.Plugin.Services;
using AutoMagicalBallPower.Core;

namespace AutoMagicalBallPower.Dalamud;

// Read-only diagnostic Dalamud shell. Game action adapters are intentionally disabled.
public sealed class Plugin : IDalamudPlugin {
    [PluginService] internal static IDalamudPluginInterface Interface { get; private set; } = null!;
    [PluginService] internal static ICommandManager Commands { get; private set; } = null!;
    [PluginService] internal static IClientState Client { get; private set; } = null!;
    [PluginService] internal static ICondition Conditions { get; private set; } = null!;
    [PluginService] internal static IFramework Framework { get; private set; } = null!;
    [PluginService] internal static IPluginLog Log { get; private set; } = null!;

    private readonly WindowSystem windows = new("AutoMagicalBallPower");
    private readonly MainWindow main;
    private readonly RuntimeBridge bridge = new();
    private readonly Controller core;
    private const string Command = "/ambp";

    public Plugin() {
        core = new Controller(bridge);
        main = new MainWindow(core, bridge);
        windows.AddWindow(main);
        Commands.AddHandler(Command, new CommandInfo((_, _) => main.Toggle()) {
            HelpMessage = "打开 AutoMagicalBallPower (国服对接诊断版)"
        });
        Framework.Update += OnFrame;
        Interface.UiBuilder.Draw += windows.Draw;
        Interface.UiBuilder.OpenMainUi += Open;
        Interface.UiBuilder.OpenConfigUi += Open;
        Log.Information("AutoMagicalBallPower diagnostic shell loaded; game automation disabled.");
    }
    private void OnFrame(IFramework _) {
        // Controller.Tick is NOT invoked: action adapters have not been validated on CN client.
        bridge.LoggedIn = Client.IsLoggedIn;
        bridge.InDuty = Conditions[ConditionFlag.BoundByDuty];
    }
    private void Open() => main.IsOpen = true;
    public void Dispose() {
        Framework.Update -= OnFrame;
        Interface.UiBuilder.Draw -= windows.Draw;
        Interface.UiBuilder.OpenMainUi -= Open;
        Interface.UiBuilder.OpenConfigUi -= Open;
        Commands.RemoveHandler(Command);
        windows.RemoveAllWindows();
    }
    private sealed class RuntimeBridge : IGameBridge {
        public bool LoggedIn { get; set; }
        public bool InDuty { get; set; }
        public DateTimeOffset UtcNow => DateTimeOffset.UtcNow;
        public bool IsLoggedIn => LoggedIn;
        public bool IsInDuty => InDuty;
        public bool IsDead => false;
        public bool IsRaisePromptVisible => false;
        public QueueStatus QueueStatus => QueueStatus.None;
        public RunResult LastDutyResult => RunResult.Unknown;
        public bool QueueRoulette(QueueKind _) => false;
        public bool AcceptCommence() => false;
        public bool StartAutoDuty() => false;
        public bool AcceptRaise() => false;
        public void Log(string message) => Plugin.Log.Information(message);
    }
    private sealed class MainWindow : Window {
        private readonly Controller controller;
        private readonly RuntimeBridge bridge;
        public MainWindow(Controller ctl, RuntimeBridge b) : base("AutoMagicalBallPower | 国服卫月诊断版") {
            controller = ctl; bridge = b;
            SizeConstraints = new WindowSizeConstraints {
                MinimumSize = new Vector2(480, 280), MaximumSize = new Vector2(900, 720)
            };
        }
        public override void Draw() {
            ImGui.TextWrapped("已接入：卫月插件运行时、/ambp、登录状态及副本区域条件读取。");
            ImGui.TextWrapped("尚未接入：日随报名、自动参加、AutoDuty IPC、复活提示、可靠通关事件。");
            ImGui.Separator();
            ImGui.Text($"客户端已登录：{(bridge.IsLoggedIn ? "是" : "否")}");
            ImGui.Text($"当前处于副本：{(bridge.IsInDuty ? "是" : "否")}");
            ImGui.Text($"循环核心状态：{controller.Phase}（自动执行已禁用）");
            if (ImGui.Button("测试状态读取日志")) bridge.Log($"probe login={bridge.IsLoggedIn}, inDuty={bridge.IsInDuty}");
        }
    }
}

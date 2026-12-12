# AutoMagicalBallPower — 国服日随魔球盘辅助

**v0.4 引导模式源码（未经编译/国服实机验证）**

> 本版本不是自动刷本成品。队列选择、报名、确认匹配、死亡复活均需手动进行。

## 已编写的可运行逻辑
- `/ambp` 插件界面，目标通关次数、停止按钮与状态显示。
- `IDutyState.DutyCompleted` 成功通关事件驱动计数；中途退出不算成功。
- 受控、可选的 AutoDuty 联动：开战后检查 `/ad` 命令是否注册，发送一次 `/ad start`。
- 匹配确认界面存在性只读检测；没有自动点击。
- 核心状态机单元模拟测试（含重复事件、中途退本及计数终止）。

## 当前阻塞
用户报告的 **6.8.1.0** 很可能是国服启动器版本而不是游戏版本；仍需确定 Dalamud API level 和 AutoDutyCN build。源码尚未在真实 SDK 上构建，**自动排队、点击参加与复活未接入**。

```powershell
dotnet run --project tests/AutoMagicalBallPower.Smoke
dotnet build src/AutoMagicalBallPower.Dalamud/AutoMagicalBallPower.Dalamud.csproj -c Debug -p:DalamudLibPath="D:\\YOUR\\DALAMUD\\"
```

查看 [CN-DALAMUD.md](docs/CN-DALAMUD.md) 和 [INTEGRATION.md](docs/INTEGRATION.md)。

插件非官方，自动化操作存在违反 FF14 游戏规则与干扰其他玩家的风险。

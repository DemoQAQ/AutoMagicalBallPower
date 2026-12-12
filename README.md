# AutoMagicalBallPower（国服魔球盘日随循环编排器）

> **v0.3 开发者预览**：已有独立状态机和 Dalamud 诊断壳；尚未完成国服任务搜索器、匹配确认、AutoDutyCN、复活提示和通关事件的实际对接，**不能自动刷本**。未进行国服客户端编译或实机验证。

## 预期工作流程

按指定次数：选择日随并排队 → 确认匹配 → 入本启动 AutoDuty → 如果收到队友复活请求则接受 → **确认通关** → 下一轮。重复相同日随用于魔球盘基础能量积累；请以游戏内任务说明核验奖励机制。

## 已提交
- `src/AutoMagicalBallPower.Core`：独立可测试状态机、超时、主动停止，失败不计数。
- `src/AutoMagicalBallPower.Dalamud`：`/ambp`、诊断窗口、只读登录及副本条件。
- `tests/AutoMagicalBallPower.Smoke`：模拟双循环与中断不计数。
- `docs`：国服适配及风险说明。

## 本地测试
```bash
dotnet run --project tests/AutoMagicalBallPower.Smoke
```

使用当前国服卫月的程序集进行编译（需要 .NET 8 SDK，具体目标框架以国服插件环境为准）：
```powershell
dotnet build src/AutoMagicalBallPower.Dalamud/AutoMagicalBallPower.Dalamud.csproj -c Debug -p:DalamudLibPath="D:\\PATH\\TO\\DALAMUD\\"
```
`DalamudLibPath` 必须指向包含 `Dalamud.dll` 与 `Dalamud.Bindings.ImGui.dll` 的目录并以反斜杠结尾。

## 尚未完成
`RuntimeBridge` 中的游戏写操作故意返回 `false`，避免不经核验地点击游戏 UI。参阅 [docs/INTEGRATION.md](docs/INTEGRATION.md)；目前无需在真人随机匹配环境中尝试挂机测试。

第三方自动化可能违反游戏运营规则，并可能干扰其他队员。

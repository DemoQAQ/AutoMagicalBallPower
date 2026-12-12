# 国服卫月运行说明（v0.4 引导模式）

用户提供版本号：**6.8.1.0**。注意：公开安装教程中 `6.8.1-0` 是 XIVLauncherCN 启动器版本表示，**不能单凭此数字推定游戏补丁版本、Dalamud API 级别、或 AutoDutyCN 版本**。

本次在现有 v0.3 诊断基础上添加：
- 通过 `IDutyState.DutyCompleted` 只在收到游戏确认的成功通关事件后计数。
- 通过 `IDutyState.IsDutyStarted` 判断开战，避免入本加载中调用 AutoDuty。
- 使用 `ICommandManager.ProcessCommand("/ad start")` 发出 AutoDuty 已公开的启动命令；**发出成功不代表路线运行成功**。
- `ContentsFinderConfirm` 只读探测、`/ad` 注册检测、可设置目标次数及主动停止。
- 对掉线、中途退本、重复完成事件、达到目标次数均做明确处理。

**尚未实现**：选日随/提交队列、确认参加、自动接受复活、AutoDuty 确认运行状态、自动退出副本后续排。本版本需玩家手动排队和操作所有系统确认。

## 编译
需要当前国服卫月程序集和匹配的 .NET SDK。当前项目的 net8.0-windows 只是尝试的目标框架，并未核验用户实际 Dalamud API 版本：
```powershell
dotnet build src/AutoMagicalBallPower.Dalamud/AutoMagicalBallPower.Dalamud.csproj -c Debug -p:DalamudLibPath="D:\\YOUR\\DALAMUD\\"
```
本开发环境缺少 dotnet SDK 和用户本地程序集，**尚未通过构建或游戏内加载测试**。若接口类型与实际 SDK 不符，应按实际 SDK 修正，不能猜测偏移量或回调 ID。

## 使用方式
1. 安装与当前国服卫月 API 兼容的 AutoDutyCN，先确认 `/ad start` 在受支持副本中正常运行。
2. 编译并添加开发者插件路径，输入 `/ambp`。
3. 在非副本区域设置目标通关次数，选择是否尝试自动发送 AutoDuty 命令，点击开始记录。
4. 手动选择日随、匹配、点击参加；插件只在进入副本并确认开战后尝试发一次 `/ad start`。
5. 手动处理死亡复活与副本退出；确认通关后计数，继续手动排队。

## 安全及适配限制
自动匹配真人副本时，插件可能违反游戏规则并影响队友。没有可靠可审核的国服 UI 回调/复活窗口识别方案前，不应执行后台误点、循环排本或任何泛化 Yes/No 点击。

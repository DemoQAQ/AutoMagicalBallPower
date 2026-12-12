# 国服 Dalamud 诊断接入说明

v0.3 是源码诊断原型，**未经本机编译和国服游戏测试**。

目前：`/ambp`、ImGui、只读登录与副本状态；控制器不调用 `Tick`，游戏写操作返回 false。

需要 .NET 8 SDK 及当前国服卫月的 `Dalamud.dll` 和 `Dalamud.Bindings.ImGui.dll`：
```powershell
dotnet build src/AutoMagicalBallPower.Dalamud/AutoMagicalBallPower.Dalamud.csproj -c Debug -p:DalamudLibPath="D:\\PATH\\TO\\DALAMUD\\"
```
在国服卫月开发者插件设置中加入输出 DLL 路径后尝试加载，输入 `/ambp` 进行诊断；若 API 版本变动导致构建失败，按当前国服 SDK 修正，不要猜 UI 回调 ID。

## 真实接入阻塞
1. 选定随机任务并提交匹配。
2. 验证 `ContentsFinderConfirm` 具体弹窗并接受。
3. 校验 AutoDutyCN IPC、启动反馈及路线适配。
4. 区分玩家复活请求与返回起点弹窗。
5. 根据可信通关事件递增次数，切勿退出即计数。

不要将模拟测试通过理解为国服实机验证。 

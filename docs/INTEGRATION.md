# 适配清单（截至 v0.4）

| 功能 | 现状 | 证据 |
|---|---|---|
| 登录 / 副本状态 | 已编码，只读 | IClientState / ICondition |
| 真实成功通关次数 | 已编码，待国服验证 | IDutyState.DutyCompleted |
| 开战后调用 AutoDuty | 已编码命令派发，未验证运行状态 | ICommandManager.ProcessCommand 与 AutoDuty /ad start |
| 自动选择日随、提交排队 | 未完成 | 缺国服验证的安全回调 |
| 匹配就绪后自动参加 | 只读匹配弹窗探测，未自动点击 | ContentsFinderConfirm |
| 收到队友复活后自动点击 | 未完成 | 必须区别复活与返回起点 |
| 自动退出副本 / 下一轮排队 | 未完成 | 依赖通关结果及队列实现 |
| 国服编译/实机 | 未完成 | 当前环境缺 SDK 和运行客户端 |

6.8.1.0 不足以证明 Dalamud 的 API 版本。需记录 `/xldev` 中 API 级别及 AutoDutyCN 版本后再进行精确适配。

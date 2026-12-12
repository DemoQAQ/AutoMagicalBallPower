# 国服接口接入清单

所有操作由 `IGameBridge` 适配；**此处均不是已核验国服 API**。

| 接口 | 目标 | 先决核验 |
|---|---|---|
| QueueRoulette | 选择并提交指定随机任务 | 国服任务搜索器实际状态和选择 |
| QueueStatus | 排队和匹配状态 | 避免误点和重复报名 |
| AcceptCommence | 匹配就绪时参加 | 精确验证目标弹窗和角色职业 |
| StartAutoDuty | 开始路线 | AutoDutyCN 版本、IPC/命令与路线支持 |
| IsRaisePromptVisible / AcceptRaise | 接受队友复活 | 必须排除返回起点等普通 YesNo |
| LastDutyResult | 确认完成 | 不能把退出副本视为通关 |

先在本地验证只读数据，然后针对每个写操作添加独立确认、日志和超时。真人匹配前须考虑游戏运营规则和对其他玩家的影响。

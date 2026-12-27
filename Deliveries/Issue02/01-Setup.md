# P0 · 01 镜影门廊 · 第一阶段半成品 · 工程入口

- 相关工单　[#2 跑跳穿过镜影门廊](https://github.com/lupele/Hourmorrow_make/issues/2)。[神殿接入约定](../../Game/README.md)供 #42 后续使用。
- 本次成果　[Unity 工程](../../Game)已创建。Unity 6000.7.1f1、URP 2D、Input System 和 Unity Pipeline 1.2.0 可用。入口和门廊各有独立场景。水彩远景依据概念图 A 辅助生成，不带可站平台。
- 查看　用 Unity Hub 添加 Game 目录，双击 [Boot 场景](../../Game/Assets/Boot/Boot.unity)，按 ▶。本次提交只用于检查场景切换和远景。
- 实测　已通过官方 CLI 核对版本及 Pipeline 目标，脚本编译 0 错误、0 警告。构建场景依次为 Boot 和 MirrorPorch。未执行 T01 或 T08。
- 已知限制　此交接点尚无角色、碰撞和独立试玩包。新手请等第一阶段完成版。
- 下一步　加入两岸、移动吊盘、操作和坠落重试，交付 Windows 可运行版本。

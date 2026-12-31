# Hourmorrow_make · 时烬之庭

**时间有限，可能无限。** 在 3D 时间神殿里操控 3D 主角选择关卡，进入纯 2D 横版世界，运用时间能力创造自己的解法。

## 仓库分工与阶段交付

- **[Hourmorrow_make](https://github.com/lupele/Hourmorrow_make)（本仓库）** 记录开发计划、游戏策划和设计决策，保存各阶段的成果与说明。
- **[Hourmorrow](https://github.com/lupele/Hourmorrow)** 存放最终游戏产品。

每个阶段都要先写好说明，再把说明和对应成果一起上传到本仓库。

| 交付时点 | 要上传的内容 |
| --- | --- |
| 阶段中已有半成品时 | 当前成果和[半成品说明](docs/delivery.md#半成品)，写清已完成的部分、查看或试用方法、已知问题和下一步。 |
| 本阶段完成时 | 本阶段的完整成果和[阶段完成说明](docs/delivery.md#阶段完成)，写清交付内容、使用方法、验收情况和遗留问题。即使之前已上传半成品，也要再次提交完成版。 |

![时烬之庭手绘方向概念图，吊盘横跨两岸](Art/Concepts/Direction_v01/A_Painted.png)

上图为手绘方向概念图。**镜影门廊已有 Windows 试玩版**，可以借吊盘过桥，也可以沿藤墙登上钟台。设计文档仍为 **V0.3 设计评审稿**。

**[下载门廊 0.5.0](https://github.com/lupele/Hourmorrow_make/releases/download/porch-v0.5.0/Hourmorrow-0.5.0-Win64.zip)**　·　[主角落脚与明暗切换](Deliveries/Issue06/README.md)　·　[登钟台与换墙](Deliveries/Issue03/README.md)　·　[过桥与吊盘](Deliveries/Issue02/README.md)　·　[实机短片](https://github.com/lupele/Hourmorrow_make/releases/download/porch-v0.5.0/Hourmorrow-0.5.0-Porch.mp4)　·　[Unity 工程](Game/README.md)

双击 `Hourmorrow.exe`，按 D 跑、轻点空格跳。按 L 让画面在落地时停住，按 V 放大看支撑脚，P 继续。F5 切换银杏林与幽暗钟塔，F6 可在同一路线上试其他布景。

## 走进时间神殿

[下载神殿试玩版 · Windows 64 位](https://github.com/lupele/Hourmorrow_make/releases/download/temple-42-v1/Hourmorrow-Temple42-Win64.zip)　·　[五阶段图文与验收](Deliveries/Issue42/README.md)　·　[Blender 源文件](https://github.com/lupele/Hourmorrow_make/releases/download/temple-42-v1/Hourmorrow-Temple42-Blender.zip)　·　[Unity 工程](https://github.com/lupele/Hourmorrow_make/releases/download/temple-42-v1/Hourmorrow-Temple42-Unity.zip)

全部解压后双击 **进入时间神殿.cmd**。用 WASD 绕过水池，走到左侧双灯拱门的圆印上，按 **E** 打开选关。用上下键查看两章和锁定原因，按 **Esc** 取消，再沿回廊走到云海上方。另有两关解锁试验和毛笔字版。直接运行同一个 Hourmorrow.exe 仍进入二维门廊。正式出发与返回由 [#43](https://github.com/lupele/Hourmorrow_make/issues/43) 接入。

![时间神殿，南阶实机画面](Deliveries/Issue42/04_Player/Dawn.png)

## 选一份开始读

| 想了解什么 | 推荐入口 |
| --- | --- |
| 先做什么、如何并行 | [分阶段工单索引 · 56 项](docs/roadmap.md) · [GitHub 总工单与子任务](https://github.com/lupele/Hourmorrow_make/issues/1) |
| 从头读完整设计 | [45 页设计稿 PDF](docs/design/Hourmorrow_GDD_v0.3.pdf) · [可编辑图文版](docs/design/Hourmorrow_GDD_v0.3.md) |
| 看游戏究竟要实现什么 | [总体规格与 100 条用户故事](docs/Hourmorrow.spec.md) |
| 追查 Q1～Q217，了解方案为什么改动 | [设计稿附录](docs/design/Hourmorrow_GDD_v0.3.md#decisions) · [设计演变、数值与创作备忘](docs/decisions.md) |
| 了解时间、存档、纯 2D 关卡和 3D 神殿 | [技术方案与待验边界](docs/engineering.md) |
| 亲手验收或反馈问题 | [镜影门廊验收手册 · T01～T39](docs/acceptance.md) |
| 对照初始方案 | [V0.2 历史草案](docs/design/Hourmorrow_GDD_v0.2.pdf) |

## 第一间房怎样玩

从左岸借吊盘跳到右岸灯台。按 A、D 移动，按住空格蓄力、松开起跳，空中再按一次可以借力。按 R 重试。

按 **Tab** 进入登台练习。先跳上白花平台，再向右跳到藤墙。贴墙滑落时按空格蹬离，按住 A 向左，在空中再跳一次。落到钟台，铜钟就会亮起来。按 F2 可比较藤墙和蓝釉墙。

后续设计中，主角跳过吊盘，踩下压板，看着闸门升起。走开，门就开始落下。玩家能录一段等待，让残影留在板上，也能等门完全升起，再把世界停住。只要主角穿过出口，关卡就承认这个办法。

同一间“镜影门廊”也用来分阶段验收。先试跑跳与镜头，再试主角表现和可编辑地图，接入时间能力，最后把它连到其他房间。每次都从正常游玩或创作入口开始。

## 版本和范围

- 已定或修订是当前设计方向。试调是数值起点，待验需要样房证据，候选留待后续取舍。V0.2 中的常驻倒计时、循环多残影和冻结覆盖方案已被修订。
- **所有横版关卡均为纯 2D。** 主角、残影、未来回响、敌人、首领、地形、背景、机关与特效全部采用二维素材，移动和碰撞在二维平面内完成。
- **时间神殿是 3D 选关大厅。** 玩家操控带骨架和动作的 3D 主角探索庭院、选择关卡和装配增幅。确认出发后切换至 2D 手绘主角，返回神殿时恢复 3D 主角。
- 两套主角共用人设图。既有模型的复用评估仅针对神殿。设计评审稿与开发成果分开维护。验收手册记录预期行为，各工单的阶段说明记录已做的实测与待验项目。
- 以编辑稿和决策编号维护改动。变更规则时一并更新相关故事、技术约定与验收项。保留旧版本用于对照。

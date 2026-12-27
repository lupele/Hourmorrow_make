# 时烬之庭 · 分阶段工单索引

[总规格 #1](https://github.com/lupele/Hourmorrow_make/issues/1) 下有 **56 张子工单**，其中 54 张属于主计划，2 张是后期候选。每张都有可演示的结果和验收清单。进度与最新依赖以 GitHub Issues 为准。

## 从哪里开始

- **横版关卡**　从 [#2 跑跳穿过镜影门廊](https://github.com/lupele/Hourmorrow_make/issues/2) 开始。所有横版内容均为纯 2D，包括角色、敌人、首领、地形、机关、背景、特效和碰撞。
- **神殿主角**　可同时处理 [#41 让神殿主角真正走起来](https://github.com/lupele/Hourmorrow_make/issues/41)。先核对原建模 Agent 的工作，以已有成果为起点。验收看骨架、蒙皮和实际动作播放。3D 主角仅用于 3D 时间神殿。
- **亲手验收**　先试 [#18 在改过的门廊两法过门](https://github.com/lupele/Hourmorrow_make/issues/18)，再试 [#34 交付第一段可独立试玩的样关](https://github.com/lupele/Hourmorrow_make/issues/34) 和 [#43 从神殿选择两关并返回](https://github.com/lupele/Hourmorrow_make/issues/43)，最后看 [#54 从苏醒到终章连贯通关](https://github.com/lupele/Hourmorrow_make/issues/54)。

阶段用于安排演示。接单时打开对应 Issue，检查列出的直接前置是否已完成。所有子工单都有 ready-for-agent 标签，仍有前置未完成的工单须等待。序号对应工单标题里的计划编号，带 # 的数字对应 GitHub Issue。

交付半成品或阶段完成版时，先按[阶段交付说明模板](delivery.md)写好说明，再将成果和说明一起上传到本仓库。交过半成品的阶段，完成后仍要提交完整成果和新的说明。

对照 [100 条用户故事](Hourmorrow.spec.md) 和 [39 个验收场景](acceptance.md) 理解每项工作。先验证样房，再依实测节奏和品质增补房间。10～15 小时是长期目标。

## P0　移动与镜头 · 3 项

从游戏入口进门廊，跑跳、滑墙和冲刺，在落地前救回一次失误。

| 序号 | 工单 | 交付后可以做什么 | 直接前置 | 验收参考 |
| --- | --- | --- | --- | --- |
| 01 | [#2 跑跳穿过镜影门廊](https://github.com/lupele/Hourmorrow_make/issues/2) | 在 PC 上启动纯 2D 样房，跨过吊盘到达右岸，掉下去能立即再试。 | **无前置** | T01、T08 |
| 02 | [#3 借力二段跳与蹬墙](https://github.com/lupele/Hourmorrow_make/issues/3) | 沿可抓墙攀上高台，利用离地宽限、二段跳和滑墙修正一次失误。 | [#2](https://github.com/lupele/Hourmorrow_make/issues/2) | T02 |
| 03 | [#4 八向冲刺化解坠伤](https://github.com/lupele/Hourmorrow_make/issues/4) | 在高台用冲刺、二段跳或滑墙改变落地速度，失败时看见伤害并重试。 | [#3](https://github.com/lupele/Hourmorrow_make/issues/3) | T03 |

## P1　手绘与地图 · 3 项

更改地图后重玩，确认手绘画面、真实落点和机关响应一致。

| 序号 | 工单 | 交付后可以做什么 | 直接前置 | 验收参考 |
| --- | --- | --- | --- | --- |
| 04 | [#5 改一份地图，重玩同一间房](https://github.com/lupele/Hourmorrow_make/issues/5) | 改变地图里的吊盘高度再加载，画面、支撑和可走路线一起改变。 | [#2](https://github.com/lupele/Hourmorrow_make/issues/2) | T04 |
| 05 | [#6 看清手绘主角的每次落脚](https://github.com/lupele/Hourmorrow_make/issues/6) | 在明暗两种纯 2D 布景中跑跳，分得清朝向、金影、落点和装饰。 | [#3](https://github.com/lupele/Hourmorrow_make/issues/3) | T05 |
| 06 | [#7 踩压板让闸门升降](https://github.com/lupele/Hourmorrow_make/issues/7) | 玩家在右岸踩板试探开门条件，能看到门的行程和出口的通关判定。 | [#5](https://github.com/lupele/Hourmorrow_make/issues/5) | T23 |

## P2　本地编辑 · 4 项

新手亲手改图、修复接线，再让智能体只调整指定物件。

| 序号 | 工单 | 交付后可以做什么 | 直接前置 | 验收参考 |
| --- | --- | --- | --- | --- |
| 07 | [#8 拖动平台并立即试玩](https://github.com/lupele/Hourmorrow_make/issues/8) | 第一次改图的人能在二维画布移动吊盘，试玩、撤销、重做和保存。 | [#5](https://github.com/lupele/Hourmorrow_make/issues/5) | T04、T07 |
| 08 | [#9 接线、定位错误并修复](https://github.com/lupele/Hourmorrow_make/issues/9) | 在画布上把压板连接到门，删错物件能定位并撤销，换材质后能试玩验证。 | [#3](https://github.com/lupele/Hourmorrow_make/issues/3)、[#7](https://github.com/lupele/Hourmorrow_make/issues/7)、[#8](https://github.com/lupele/Hourmorrow_make/issues/8) | T06、T07 |
| 09 | [#10 导出地图给另一位作者](https://github.com/lupele/Hourmorrow_make/issues/10) | 把编辑后的门廊交给另一位成员，在本地重新打开、修改并从游戏入口游玩。 | [#9](https://github.com/lupele/Hourmorrow_make/issues/9) | T06、T32 |
| 10 | [#11 让智能体只改指定区域](https://github.com/lupele/Hourmorrow_make/issues/11) | 作者描述目标，由智能体生成可拖动的房间草图，再要求它只调整吊盘。 | [#10](https://github.com/lupele/Hourmorrow_make/issues/10) | T07 |

## P3　时间能力 · 17 项

在同一房间两法过门，再验证锚点、残影、加速、时停、倒流的组合和退出续玩。

| 序号 | 工单 | 交付后可以做什么 | 直接前置 | 验收参考 |
| --- | --- | --- | --- | --- |
| 11 | [#12 留住一次跳跃并回归](https://github.com/lupele/Hourmorrow_make/issues/12) | 在移动吊盘或半空按下建锚键，失手后回到当时的位置、速度和平台状态。 | [#5](https://github.com/lupele/Hourmorrow_make/issues/5) | T10、T12 |
| 12 | [#13 用轮盘保留三条时间线](https://github.com/lupele/Hourmorrow_make/issues/13) | 建立 A、B、C 后回到 A，仍能选 B 或 C，并可主动指定下一次覆盖哪一份。 | [#12](https://github.com/lupele/Hourmorrow_make/issues/12) | T08、T09、T10 |
| 13 | [#14 从危险锚点脱困](https://github.com/lupele/Hourmorrow_make/issues/14) | 死亡后回到生效点，遇到连续必死局面能选其他锚点、区域检查点或彻底重开。 | [#4](https://github.com/lupele/Hourmorrow_make/issues/4)、[#13](https://github.com/lupele/Hourmorrow_make/issues/13) | T09、T11 |
| 14 | [#15 录下等待并放出残影](https://github.com/lupele/Hourmorrow_make/issues/15) | 在空地录下跑跳和真实等待，再到墙边放出一个按原方向行动的残影。 | [#2](https://github.com/lupele/Hourmorrow_make/issues/2) | T13 |
| 15 | [#16 让残影替我压板](https://github.com/lupele/Hourmorrow_make/issues/16) | 录一段等待，放出残影留下压板，主角独自穿门，还能借残影站上高处。 | [#7](https://github.com/lupele/Hourmorrow_make/issues/7)、[#15](https://github.com/lupele/Hourmorrow_make/issues/15) | T14 |
| 16 | [#17 停住敞开的门](https://github.com/lupele/Hourmorrow_make/issues/17) | 主角亲自踩板，在闸门升起时停止世界，再独自穿过。 | [#7](https://github.com/lupele/Hourmorrow_make/issues/7) | T20、T23 |
| 17 | [#18 在改过的门廊两法过门](https://github.com/lupele/Hourmorrow_make/issues/18) | 把板与门拉开到直接跑不过的距离，让玩家自行发现残影与时停两条路。 | [#8](https://github.com/lupele/Hourmorrow_make/issues/8)、[#16](https://github.com/lupele/Hourmorrow_make/issues/16)、[#17](https://github.com/lupele/Hourmorrow_make/issues/17) | T14、T20、T23 |
| 18 | [#19 在岩浆中救回残影](https://github.com/lupele/Hourmorrow_make/issues/19) | 同一个残影落入深浅不同的岩浆池，玩家可趁它活着收回，或承担死亡反噬。 | [#4](https://github.com/lupele/Hourmorrow_make/issues/4)、[#15](https://github.com/lupele/Hourmorrow_make/issues/15) | T15、T16 |
| 19 | [#20 加速自己或锁定吊盘](https://github.com/lupele/Hourmorrow_make/issues/20) | 用时间感知选取目标，赶上移动吊盘，施法期间仍可独立冲刺。 | [#4](https://github.com/lupele/Hourmorrow_make/issues/4)、[#5](https://github.com/lupele/Hourmorrow_make/issues/5) | T19 |
| 20 | [#21 让一棵树托人架桥](https://github.com/lupele/Hourmorrow_make/issues/21) | 引水促使树苗生长，移开过重障碍让树枝托举主角，最后推倒枯树架桥。 | [#20](https://github.com/lupele/Hourmorrow_make/issues/20) | T18 |
| 21 | [#22 倒流自己，回到失误之前](https://github.com/lupele/Hourmorrow_make/issues/22) | 沿真实轨迹回退，预览新障碍，并在挑选的时刻接续动作。 | [#4](https://github.com/lupele/Hourmorrow_make/issues/4) | T21、T28 |
| 22 | [#23 搭乘倒流平台改变现场](https://github.com/lupele/Hourmorrow_make/issues/23) | 锁定吊盘向过去移动，带着仍在正常时间中的主角回到另一侧。 | [#20](https://github.com/lupele/Hourmorrow_make/issues/20)、[#22](https://github.com/lupele/Hourmorrow_make/issues/22) | T22 |
| 23 | [#24 纠正录制并挽回反噬](https://github.com/lupele/Hourmorrow_make/issues/24) | 改掉录错的起跳，倒流活着的残影延长协作，失去残影后只能挽回自己的伤害。 | [#19](https://github.com/lupele/Hourmorrow_make/issues/19)、[#23](https://github.com/lupele/Hourmorrow_make/issues/23) | T16、T17、T22 |
| 24 | [#25 时停中施法与跨段倒流](https://github.com/lupele/Hourmorrow_make/issues/25) | 让主角在停止的世界里加速录制或倒流自己，验证冻结目标和时间边界。 | [#15](https://github.com/lupele/Hourmorrow_make/issues/15)、[#17](https://github.com/lupele/Hourmorrow_make/issues/17)、[#23](https://github.com/lupele/Hourmorrow_make/issues/23) | T20、T21、T35 |
| 25 | [#26 把复杂现场存进锚点](https://github.com/lupele/Hourmorrow_make/issues/26) | 在录制、回放或时停时留锚，回来后精确继续同一片段和机关状态。 | [#13](https://github.com/lupele/Hourmorrow_make/issues/13)、[#24](https://github.com/lupele/Hourmorrow_make/issues/24)、[#25](https://github.com/lupele/Hourmorrow_make/issues/25) | T12、T34 |
| 26 | [#27 退出后接回正在施放的能力](https://github.com/lupele/Hourmorrow_make/issues/27) | 在加速或倒流中正常退出，再启动游戏接续原挑战及三份锚点。 | [#26](https://github.com/lupele/Hourmorrow_make/issues/26) | T24 |
| 27 | [#28 在残影轮盘切换三段输入](https://github.com/lupele/Hourmorrow_make/issues/28) | 保留多个真实录制片段，在轮盘里选一段用来压板或跑跳。 | [#15](https://github.com/lupele/Hourmorrow_make/issues/15) | T13 |

## P4　完整样关 · 6 项

从头独立试玩门廊和邻房，保留可重现的反馈与上一版对照。

| 序号 | 工单 | 交付后可以做什么 | 直接前置 | 验收参考 |
| --- | --- | --- | --- | --- |
| 28 | [#29 跨房带钥匙，回归不刷奖励](https://github.com/lupele/Hourmorrow_make/issues/29) | 从门廊带着临时钥匙进入邻房，开箱拿唯一碎片，再回到门廊锚点。 | [#7](https://github.com/lupele/Hourmorrow_make/issues/7)、[#12](https://github.com/lupele/Hourmorrow_make/issues/12) | T25 |
| 29 | [#30 在邻房观察残影守门](https://github.com/lupele/Hourmorrow_make/issues/30) | 让残影在门廊压板，主角走进邻房，仍能掌握它的方向、生命和剩余时间。 | [#18](https://github.com/lupele/Hourmorrow_make/issues/18)、[#19](https://github.com/lupele/Hourmorrow_make/issues/19)、[#29](https://github.com/lupele/Hourmorrow_make/issues/29) | T14、T36 |
| 30 | [#31 把散落的桥板复原](https://github.com/lupele/Hourmorrow_make/issues/31) | 玩家在断桥重聚同源碎片，并能明确选择近期轨迹或更早的遗迹形态。 | [#23](https://github.com/lupele/Hourmorrow_make/issues/23) | T37 |
| 31 | [#32 序章教学与短暂撤离](https://github.com/lupele/Hourmorrow_make/issues/32) | 在门廊练习建锚和冲刺，再主动触发一次短追逐，失败只重来这一段。 | [#4](https://github.com/lupele/Hourmorrow_make/issues/4)、[#12](https://github.com/lupele/Hourmorrow_make/issues/12) | T08、T26 |
| 32 | [#33 用手柄、字幕与声音读懂时间](https://github.com/lupele/Hourmorrow_make/issues/33) | 不用默认键位或关闭声音时也能分清落点、时停状态和危险信号。 | [#6](https://github.com/lupele/Hourmorrow_make/issues/6)、[#17](https://github.com/lupele/Hourmorrow_make/issues/17) | T26 |
| 33 | [#34 交付第一段可独立试玩的样关](https://github.com/lupele/Hourmorrow_make/issues/34) | 让首次接触游戏的人从正常入口完成门廊与邻房，保存途中进度，再独立完成挑战。 | [#14](https://github.com/lupele/Hourmorrow_make/issues/14)、[#27](https://github.com/lupele/Hourmorrow_make/issues/27)、[#30](https://github.com/lupele/Hourmorrow_make/issues/30)、[#32](https://github.com/lupele/Hourmorrow_make/issues/32)、[#33](https://github.com/lupele/Hourmorrow_make/issues/33) | T05、T11、T23、T24、T25、T26、T36 |

## P5　战斗与叙事 · 6 项

用时间能力改变战斗，分别靠战斗和机关取胜，从插画线索理解主角。

| 序号 | 工单 | 交付后可以做什么 | 直接前置 | 验收参考 |
| --- | --- | --- | --- | --- |
| 34 | [#35 读招、闪避并击败守卫](https://github.com/lupele/Hourmorrow_make/issues/35) | 在门廊旁的纯 2D 战斗房看懂一个守卫的前摇，用闪避和近战取胜。 | [#4](https://github.com/lupele/Hourmorrow_make/issues/4) | T27 |
| 35 | [#36 用残影引敌、挡矛与反击](https://github.com/lupele/Hourmorrow_make/issues/36) | 放出会攻击的残影引走守卫，用它掩护主角或承受一次弹体袭击。 | [#16](https://github.com/lupele/Hourmorrow_make/issues/16)、[#19](https://github.com/lupele/Hourmorrow_make/issues/19)、[#35](https://github.com/lupele/Hourmorrow_make/issues/35) | T15、T27 |
| 36 | [#37 让冻结与免疫的敌人同场](https://github.com/lupele/Hourmorrow_make/issues/37) | 在时停中对付仍会行动的哨兵，借用冻结的矛杆，解冻后核对伤害。 | [#12](https://github.com/lupele/Hourmorrow_make/issues/12)、[#17](https://github.com/lupele/Hourmorrow_make/issues/17)、[#36](https://github.com/lupele/Hourmorrow_make/issues/36) | T27 |
| 37 | [#38 让敌人衰老或复活](https://github.com/lupele/Hourmorrow_make/issues/38) | 加速守卫观察其先变快再衰老，再倒流受伤或刚被击败的敌人。 | [#23](https://github.com/lupele/Hourmorrow_make/issues/23)、[#29](https://github.com/lupele/Hourmorrow_make/issues/29)、[#35](https://github.com/lupele/Hourmorrow_make/issues/35) | T28 |
| 38 | [#39 两种方式战胜守钟人](https://github.com/lupele/Hourmorrow_make/issues/39) | 在纯 2D 首领房正面击破核心，或利用机关解除束缚，两条路都能取胜。 | [#37](https://github.com/lupele/Hourmorrow_make/issues/37) | T29 |
| 39 | [#40 在门框记忆里认识主角](https://github.com/lupele/Hourmorrow_make/issues/40) | 进入剧情房，查看重复的身高刻痕，通过主角的短句与一件遗物获得身世线索。 | [#29](https://github.com/lupele/Hourmorrow_make/issues/29) | T29、T39 |

## P6　神殿与章节 · 15 项

在三维庭院选关，完成二维挑战后回家。用七处主要区域的代表性内容串起一条主线。

| 序号 | 工单 | 交付后可以做什么 | 直接前置 | 验收参考 |
| --- | --- | --- | --- | --- |
| 40 | [#41 让神殿主角真正走起来](https://github.com/lupele/Hourmorrow_make/issues/41) | 在独立预览中让神殿用的 3D 主角完成待机、行走、转身和选关交互。 | **无前置** | T30 |
| 41 | [#42 走进 3D 庭院并打开选关](https://github.com/lupele/Hourmorrow_make/issues/42) | 在可启动的时间神殿操控绑定好的 3D 主角走到拱门，查看关卡和取消选择。 | [#2](https://github.com/lupele/Hourmorrow_make/issues/2)、[#41](https://github.com/lupele/Hourmorrow_make/issues/41) | T30 |
| 42 | [#43 从神殿选择两关并返回](https://github.com/lupele/Hourmorrow_make/issues/43) | 在 3D 神殿分别选择两个已解锁入口，进入对应的纯 2D 挑战，完成或放弃再回神殿。 | [#29](https://github.com/lupele/Hourmorrow_make/issues/29)、[#42](https://github.com/lupele/Hourmorrow_make/issues/42) | T30 |
| 43 | [#44 装配增幅回访旧路](https://github.com/lupele/Hourmorrow_make/issues/44) | 探索得到一个新能力或槽位和一项可选增幅，从神殿装配后回访门廊打开捷径。 | [#28](https://github.com/lupele/Hourmorrow_make/issues/28)、[#43](https://github.com/lupele/Hourmorrow_make/issues/43) | T30 |
| 44 | [#45 唤醒灯芯并修复时烬之庭](https://github.com/lupele/Hourmorrow_make/issues/45) | 在神殿苏醒，见到常驻灯灵，带回第一块碎片后庭院出现看得见的变化。 | [#43](https://github.com/lupele/Hourmorrow_make/issues/43) | T30 |
| 45 | [#46 用未来回响跨屋合作](https://github.com/lupele/Hourmorrow_make/issues/46) | 回到旧锚点，让未来回响完整重演已放弃的长行动，主角同时走另一条路。 | [#26](https://github.com/lupele/Hourmorrow_make/issues/26)、[#30](https://github.com/lupele/Hourmorrow_make/issues/30) | T31 |
| 46 | [#47 带三份锚点跨章续玩](https://github.com/lupele/Hourmorrow_make/issues/47) | 在神殿进入关卡，带着在途弹体、离屏残影和三锚点退出，再次启动直接续接关卡。 | [#27](https://github.com/lupele/Hourmorrow_make/issues/27)、[#30](https://github.com/lupele/Hourmorrow_make/issues/30)、[#36](https://github.com/lupele/Hourmorrow_make/issues/36)、[#43](https://github.com/lupele/Hourmorrow_make/issues/43) | T30、T38 |
| 47 | [#48 永恒之森的树阶与居民](https://github.com/lupele/Hourmorrow_make/issues/48) | 从神殿走进一间手绘森林房，用树的生命变化抵达高处并读到居民的选择。 | [#6](https://github.com/lupele/Hourmorrow_make/issues/6)、[#21](https://github.com/lupele/Hourmorrow_make/issues/21)、[#43](https://github.com/lupele/Hourmorrow_make/issues/43) | T18、T30 |
| 48 | [#49 静止之城的水柱通道](https://github.com/lupele/Hourmorrow_make/issues/49) | 进入停在钟响前的街市，踏冻结水柱越过阻碍，发现一名希望留下今天的居民。 | [#6](https://github.com/lupele/Hourmorrow_make/issues/6)、[#17](https://github.com/lupele/Hourmorrow_make/issues/17)、[#43](https://github.com/lupele/Hourmorrow_make/issues/43) | T20、T30 |
| 49 | [#50 无昼钟塔的首领关](https://github.com/lupele/Hourmorrow_make/issues/50) | 从神殿进入钟塔，借摆锤抵达守钟人面前，胜利后带着线索返回。 | [#6](https://github.com/lupele/Hourmorrow_make/issues/6)、[#39](https://github.com/lupele/Hourmorrow_make/issues/39)、[#43](https://github.com/lupele/Hourmorrow_make/issues/43) | T29、T30 |
| 50 | [#51 逆流之海的返航谜题](https://github.com/lupele/Hourmorrow_make/issues/51) | 从海岸搭乘回程小船，复原断裂通道，拾起一封尚未寄出的信。 | [#6](https://github.com/lupele/Hourmorrow_make/issues/6)、[#31](https://github.com/lupele/Hourmorrow_make/issues/31)、[#43](https://github.com/lupele/Hourmorrow_make/issues/43) | T30、T37 |
| 51 | [#52 无名者之乡的双路会合](https://github.com/lupele/Hourmorrow_make/issues/52) | 在相邻的两屋与长回响配合开门，从两位居民的记忆发现主角的来源。 | [#6](https://github.com/lupele/Hourmorrow_make/issues/6)、[#43](https://github.com/lupele/Hourmorrow_make/issues/43)、[#46](https://github.com/lupele/Hourmorrow_make/issues/46) | T30、T31 |
| 52 | [#53 时间尽头与普通结局](https://github.com/lupele/Hourmorrow_make/issues/53) | 在可单独试玩的终章面对守护者，亲手完成一次让时间继续的行动，看见门框的新刻痕。 | [#40](https://github.com/lupele/Hourmorrow_make/issues/40)、[#43](https://github.com/lupele/Hourmorrow_make/issues/43) | T39 |
| 53 | [#54 从苏醒到终章连贯通关](https://github.com/lupele/Hourmorrow_make/issues/54) | 用新档穿过七处主要区域的代表性内容，从首次选关一路走到普通结局。 | [#34](https://github.com/lupele/Hourmorrow_make/issues/34)、[#44](https://github.com/lupele/Hourmorrow_make/issues/44)、[#45](https://github.com/lupele/Hourmorrow_make/issues/45)、[#48](https://github.com/lupele/Hourmorrow_make/issues/48)、[#49](https://github.com/lupele/Hourmorrow_make/issues/49)、[#50](https://github.com/lupele/Hourmorrow_make/issues/50)、[#51](https://github.com/lupele/Hourmorrow_make/issues/51)、[#52](https://github.com/lupele/Hourmorrow_make/issues/52)、[#53](https://github.com/lupele/Hourmorrow_make/issues/53) | T26、T30、T39 |
| 54 | [#55 让探索改变结局和后日谈](https://github.com/lupele/Hourmorrow_make/issues/55) | 在一条可回访的支线中作出选择，解锁一段隐藏真结局并改变一处地区后日谈。 | [#44](https://github.com/lupele/Hourmorrow_make/issues/44)、[#53](https://github.com/lupele/Hourmorrow_make/issues/53) | T39 |

## P7　后期候选 · 2 项

单独排期。先验证本地地图分享和独立挑战，不阻塞主线。

| 序号 | 工单 | 交付后可以做什么 | 直接前置 | 验收参考 |
| --- | --- | --- | --- | --- |
| 55 | [#56 分享带通关演示的地图](https://github.com/lupele/Hourmorrow_make/issues/56) | 两位作者在本地交换有署名、版本和参考路线的门廊，接收者可复玩、改图并再分享。 | [#10](https://github.com/lupele/Hourmorrow_make/issues/10)、[#18](https://github.com/lupele/Hourmorrow_make/issues/18) | T32 |
| 56 | [#57 独立计时挑战与故事隔离](https://github.com/lupele/Hourmorrow_make/issues/57) | 从门廊单独进入一次计时挑战，查看成绩后返回普通故事关。 | [#17](https://github.com/lupele/Hourmorrow_make/issues/17)、[#32](https://github.com/lupele/Hourmorrow_make/issues/32) | T33 |

## 为何这些任务可以并行

例如，[#18 在改过的门廊两法过门](https://github.com/lupele/Hourmorrow_make/issues/18) 只等 [#8](https://github.com/lupele/Hourmorrow_make/issues/8)、[#16](https://github.com/lupele/Hourmorrow_make/issues/16)、[#17](https://github.com/lupele/Hourmorrow_make/issues/17)，因此在移动平台、残影压板和冻结闸门可用后就能验收，不需要先做完编辑器的所有能力或三维神殿。

后期候选 [#56](https://github.com/lupele/Hourmorrow_make/issues/56) 和 [#57](https://github.com/lupele/Hourmorrow_make/issues/57) 保留自己的技术前置，主线没有依赖它们。

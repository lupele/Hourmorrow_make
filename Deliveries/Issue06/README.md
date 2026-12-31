# 镜影门廊 · P1 05 · 主角落脚

[工单 #6](https://github.com/lupele/Hourmorrow_make/issues/6) · [发布校验与独立重建](Verified.md) · [下载 0.5.0 Windows 版](https://github.com/lupele/Hourmorrow_make/releases/download/porch-v0.5.0/Hourmorrow-0.5.0-Win64.zip) · [23 秒实机录像](https://github.com/lupele/Hourmorrow_make/releases/download/porch-v0.5.0/Hourmorrow-0.5.0-Porch.mp4) · [Unity 工程包](https://github.com/lupele/Hourmorrow_make/releases/download/porch-v0.5.0/Hourmorrow-0.5.0-Unity.zip)

第一次玩请看[图文操作说明](02-Play.md)。最快的试法是按 L 后轻点空格，等落地自动暂停，按 V 放大，F5 直接换到钟塔。看一眼鞋底，再按 P 继续。

![银杏林里，兜帽前倾，外披风向后展开](02/stride.png)

| 阶段 | 可玩内容 | 记录 |
| --- | --- | --- |
| [01 · 森林预览](01-Preview.md) | 短披风动作、转身、小跳、落盘自动暂停、金影 | [预览包](https://github.com/lupele/Hourmorrow_make/releases/tag/porch-v0.5.0-preview.1) · [实测](01) |
| [02 · 明暗两景](02-Play.md) | 幽暗钟塔、前景避让、三倍放大、试景、两条路线 | [0.5.0 交付包](https://github.com/lupele/Hourmorrow_make/releases/tag/porch-v0.5.0) · [实测](02) |

## 三项验收

**一、看朝向和轮廓。** 对照[起跑](02/stride.png)、[转身](02/turn.png)和[夜景落地](02/night-contact.png)。眼睛先换向，披风和环跟随。跑动时仅露出短短的小腿和鞋尖。普通视野下测得鞋底到兜帽精灵边界占屏高 12.576%～15.843%，符合 12%～16% 的目标。角色只有一个 0.43 × 1.64 的二维碰撞框，偏移始终为 (0, 0.82)。[银杏林记录](02/foot.txt) 和[钟塔记录](02/tower.txt) 都覆盖 6 个兜帽、9 个外披风、4 个内衬姿势。

**二、看得见要去哪里。** [银杏林藤墙](02/grip.png)与[钟塔藤墙](02/night-grip.png)都用金色箭头和横档标明抓握段。上方蓝色釉面不能借力。[过桥日景](02/sight.txt)、[过桥夜景](02/tower-sight.txt)、[高台日景](02/sight-climb.txt)、[高台夜景](02/tower-sight-climb.txt)各在真实渲染画面放置 6 个测试点。每次都测得前景在 5 个关键位置让开，空白处的对照点仍能显示。[场景检查](02/T01-editor.txt)记录正交相机、7 个二维碰撞框、2 个运动学刚体，未发现三维物理、模型或神殿依赖。运行时按路线分别启用 4 或 5 个碰撞框。

**三、暂停看鞋底和金影。** [银杏林放大](02/detail.png)和[同一时刻换到钟塔](02/compare.png)的脚与盘停在同一位置。按一次句点推进 2 个模拟步，即 1/60 秒。[吊盘全周期](02/T05-editor.txt)覆盖 576 种起跳时机、5,441 次支撑和 412,244 对连续采样，最大横移 0.0000002 个游戏单位，正、侧鞋图最低可见像素与枢轴偏差均为 0 像素。[借力金影](02/night-borrow.png)下坠时主角仍向上，影子没有碰撞体或刚体。[连续录像检查](02/film.txt)覆盖过桥、两景切换和登顶。

## Windows 回放记录

2026 年 12 月 31 日，Windows 11、RTX 4060 Laptop GPU、Unity 6000.7.1f1。每行的四种检查在两种起始布景下各跑一遍。下表 32 次均通过。帧率指回放设置的模拟频率，用于检查按键和物理时序。游戏每秒计算 120 个运动步。表内链接可打开原始结果摘要。

| 分辨率 | 模拟帧/秒 | 过桥 T01 | 登台 T02 | 落脚 T05 | 换景 T05 |
| --- | ---: | --- | --- | --- | --- |
| 1024 × 768 | 30 | [林](02/route-30-1024.txt) · [塔](02/tower-route-30-1024.txt) | [林](02/ascent-30-1024.txt) · [塔](02/tower-ascent-30-1024.txt) | [林](02/foot-30-1024.txt) · [塔](02/tower-foot-30-1024.txt) | [林](02/studies-30-1024.txt) · [塔](02/tower-studies-30-1024.txt) |
| 1280 × 720 | 60 | [林](02/route-60-1280.txt) · [塔](02/tower-route-60-1280.txt) | [林](02/ascent-60-1280.txt) · [塔](02/tower-ascent-60-1280.txt) | [林](02/foot-60-1280.txt) · [塔](02/tower-foot-60-1280.txt) | [林](02/studies-60-1280.txt) · [塔](02/tower-studies-60-1280.txt) |
| 1920 × 1080 | 120 | [林](02/route-120-1920.txt) · [塔](02/tower-route-120-1920.txt) | [林](02/ascent-120-1920.txt) · [塔](02/tower-ascent-120-1920.txt) | [林](02/foot-120-1920.txt) · [塔](02/tower-foot-120-1920.txt) | [林](02/studies-120-1920.txt) · [塔](02/tower-studies-120-1920.txt) |
| 2560 × 1080 | 144 | [林](02/route-144-2560.txt) · [塔](02/tower-route-144-2560.txt) | [林](02/ascent-144-2560.txt) · [塔](02/tower-ascent-144-2560.txt) | [林](02/foot-144-2560.txt) · [塔](02/tower-foot-144-2560.txt) | [林](02/studies-144-2560.txt) · [塔](02/tower-studies-144-2560.txt) |

- **过桥与登台**　过桥测试含故意失足与安全重试。短按跳高约 0.79，满蓄力跳高约 2.60，助跑和蓄力移动速度均为每秒 6.6 个游戏单位。[登台边界检查](02/T02-editor.txt)覆盖墙跳、边角修正、最高点缓降和提前按键。
- **等待**　[银杏林](02/observe.txt)和[钟塔](02/tower-observe.txt)各按真实时钟静置 185 秒，无输入、无加速。两边均保持起点坐标，吊盘转向 77 次，重试 0 次。当前没有运行中的资源消耗或时间轮系统。
- **换景**　[普通窗口](02/studies.txt)依次切换 9 套已备布景，检查反向选择、暂停返回，登台途中又切换 6 次，包含[借力](02/studio-jump.png)和[贴墙](02/studio-grip.png)。最终成功登顶并重试。开发中曾遇到窗口回放停在平台的情况。回放现已绑定自己的虚拟键盘。换景测试会让另一只键盘成为当前设备，持续检查操作是否仍能完成。正常玩时切走窗口仍会清除蓄力和旧输入。
- **打包与入口**　Windows 包重新解压，205 个文件与打包目录逐一比对一致。[压缩包夜景落脚](02/zip-tower-foot-60-1280.txt)和[压缩包换景](02/zip-studies-60-1280.txt)均通过。同一程序的独立神殿入口也通过了[初始进度](02/Temple-0-1280-720-60.txt)与[两关解锁](02/Temple-1-1280-720-60.txt)回归。

## 接手开发

用 Unity 6000.7.1f1 打开 [Game](../../Game/README.md)，双击 `Assets/Boot/Boot.unity` 再按播放。默认进入 [MirrorPorch](../../Game/Assets/SideScroll/Porch)。独立程序加 `--tower` 进入夜景，`--climb` 进入高台，`--temple` 直达神殿。场景间的正式出发与返回由 [#43](https://github.com/lupele/Hourmorrow_make/issues/43) 接入。

[素材来源和原提示词](Art.md)记录分层图集、切片和可选布景。F6 可以在同一条路线上对比九套试景。当前角色用图像模型辅助制作的手绘风格素材与程序动画，仍需试玩者在正常大小下评价朝向、墙面辨识度和手感。正式残影开放后需按 T05 再和主角同屏对照。

# 时间神殿 · 从南阶走到双灯门

[工单 #42](https://github.com/lupele/Hourmorrow_make/issues/42)　[Windows 试玩包](https://github.com/lupele/Hourmorrow_make/releases/download/temple-42-v1/Hourmorrow-Temple42-Win64.zip)　[Blender 三阶段源文件](https://github.com/lupele/Hourmorrow_make/releases/download/temple-42-v1/Hourmorrow-Temple42-Blender.zip)　[Unity 工程](https://github.com/lupele/Hourmorrow_make/releases/download/temple-42-v1/Hourmorrow-Temple42-Unity.zip)　[验收与校验值](05_Checks/README.md)

![从南阶出发，右手是灯芯，正前是水池和沙漏](04_Player/Dawn.png)

## 怎么玩

1. 在 Windows 上解压整个 **Win64** 压缩包。双击 **进入时间神殿.cmd**。直接运行 Hourmorrow.exe 仍会进入二维镜影门廊。
2. 用 **WASD** 上台阶，沿水池左侧走，找到金线勾边的双灯拱门。按住鼠标右键可以环视，按 **C** 回正。
3. 站在圆印上按 **E**。按 **↓** 查看「永恒树阶」的锁定原因，按 **Esc** 回到原地，继续往前走到云海上方。按 **F1** 看操作，按 **F2** 隐藏提示。**Alt + F4** 关闭试玩。
4. 关闭后可以双击 **两关解锁试验.cmd**。想看另一套标题和关卡字形，双击 **毛笔字版神殿.cmd**。

默认字体为站酷小薇体，毛笔版的标题和关卡名使用马善政楷书。[默认字体](04_Player/Locked.png)　[毛笔字版](04_Player/Brush.png)

## 制作过程

| 阶段 | 看什么 | 文件与说明 |
| --- | --- | --- |
| 01　布局 | [平面路线](../../Art/Environments/Sanctuary/01_Layout/Plan.png)，主角、台阶、门洞尺度 | [白模与机位](../../Art/Environments/Sanctuary/01_Layout/README.md) |
| 02　建筑 | [黄铜星盘与沙漏](../../Art/Environments/Sanctuary/02_Architecture/Clock.png)，拱廊、桌案与检修结构 | [建筑源文件](../../Art/Environments/Sanctuary/02_Architecture/README.md) |
| 03　光影 | [清晨的神殿](../../Art/Environments/Sanctuary/03_Lighting/Arrival.png)，旧石、银杏、水池与云海远塔 | [可编辑场景](../../Art/Environments/Sanctuary/03_Lighting/README.md) · [天空制作记录](../../Art/Environments/Sanctuary/03_Lighting/FirstLight.md) |
| 04　实机 | [池畔倒影](04_Player/Glimmer.png)，原主角、四种动作与两章选关 | [操作、字体和实机预览](04_Player/README.md) |
| 05　验收 | [门前交互](05_Checks/Gate.png)，接地、遮挡、取消、横版回归 | [检查记录](05_Checks/README.md) · [重建步骤](../../Game/Tools/Temple/README.md) |

## 打开源文件

- **Blender 5.2**　解压 Blender 包，打开 `Art/Environments/Sanctuary/03_Lighting/Sanctuary.blend`，按 F12 看第一帧光影。01、02 目录保留布局和建筑制作过程。三份文件都保留了角色副本。
- **Unity 6000.7.1f1**　解压 Unity 包，添加 `Game` 文件夹，在 Project 双击 `Assets/Temple/Scenes/Temple.unity` 并播放。修改场景、转交给 #43 或重新构建时，请看[工程说明](../../Game/README.md)。

这是 [Hourmorrow_make 的开发试玩版](https://github.com/lupele/Hourmorrow_make/releases/tag/temple-42-v1)。进度只用于试验，查看关卡后可取消。正式出发与返回由 [#43](https://github.com/lupele/Hourmorrow_make/issues/43) 接续。

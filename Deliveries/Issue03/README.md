# 镜影门廊 · 借力登台

**[下载 0.4.0 Windows 试玩版](https://github.com/lupele/Hourmorrow_make/releases/download/porch-v0.4.0/Hourmorrow-0.4.0-Win64.zip)**　·　[看 14.5 秒演示](https://github.com/lupele/Hourmorrow_make/releases/download/porch-v0.4.0/Hourmorrow-0.4.0-Porch.mp4)　·　[可编辑的 Unity 工程](https://github.com/lupele/Hourmorrow_make/releases/download/porch-v0.4.0/Hourmorrow-0.4.0-Unity.zip)　·　[工单 #3](https://github.com/lupele/Hourmorrow_make/issues/3)

解压后双击 Hourmorrow.exe。进入门廊按 **Tab**，看到白花平台和右侧藤墙就走对了。**按住空格蓄力，松开起跳，在空中再按一次**。往右跳上白花平台，再往右贴藤墙。趁滑落时先按空格蹬离，立即按住 A 向左，再按一次空格登上钟台。

![从白花平台向上跳，贴住右侧的藤墙](02/slide.png)

| 版本 | 适合验收的内容 | 操作、结果与遗留问题 |
| --- | --- | --- |
| [0.4.0](https://github.com/lupele/Hourmorrow_make/releases/tag/porch-v0.4.0) | 蓄力离地、预输入、借力、蹬墙刷新、材质和两项辅助的对照 | [阶段完成](02-Play.md) |
| [0.4.0-preview.1](https://github.com/lupele/Hourmorrow_make/releases/tag/porch-v0.4.0-preview.1) | 首次登台和换墙，便于对照手感、提示和画面 | [半成品](01-Preview.md) |

## 开发和复测

[工程说明](../../Game/README.md) · [门廊源码](../../Game/Assets/SideScroll/Porch) · [玩家测试脚本](../../Game/Tools/Test-Player.ps1)

使用 Unity 6000.7.1f1 打开解压后的 Game 文件夹。双击 Assets/Boot/Boot.unity，再按播放。保留与神殿共用的 Boot，门廊不加载三维对象。独立工程以 [504717f](https://github.com/lupele/Hourmorrow_make/commit/504717f) 的 Game 为基础，只包含启动、门廊和所需设置。主仓库的合并工程还保存了 #42 的工作。两者共用本版门廊代码、场景、图片和输入测试。集成工程的构建版本号由整合时设定。

在编辑模式打开 MirrorPorch，点击 Hourmorrow 菜单下的 Test bell ascent in open room。可以与 [T02 数据](02/climb-lab.txt) 核对。T01 的 Test porch movement in open room 与 [过桥数据](02/porch-lab.txt) 对应。两项均使用场景实际碰撞框，不改变保存的关卡。

| 窗口与模拟帧率 | T01 过岸、坠落和回到吊盘 | T02 登台、换墙和离地再跳 |
| --- | --- | --- |
| 1024 × 768，30 | [通过](02/route-30-1024.txt) | [通过](02/ascent-30-1024.txt) |
| 1280 × 720，60 | [通过](02/route-60-1280.txt) | [通过](02/ascent-60-1280.txt) |
| 1920 × 1080，120 | [通过](02/route-120-1920.txt) | [通过](02/ascent-120-1920.txt) |
| 2560 × 1080，144 | [通过](02/route-144-2560.txt) | [通过](02/ascent-144-2560.txt) |

普通窗口另测了 [未打包神殿时的启动回退](02/window.txt)、[攀登截图](02/ascent.txt) 和 [录制全程](02/film.txt)。[T08](02/observe.txt) 使用真实时间，无输入。各份日志只保留与本次验收有关的行。

![进入高台练习的起点](02/garden.png)

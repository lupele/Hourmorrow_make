# 镜影门廊 · 三次试玩

[GitHub #2](https://github.com/lupele/Hourmorrow_make/issues/2)　·　[下载当前 Windows 版](https://github.com/lupele/Hourmorrow_make/releases/download/porch-v0.3.0/Hourmorrow-0.3.0-Win64.zip)　·　[看 14.5 秒实机演示](https://github.com/lupele/Hourmorrow_make/releases/download/porch-v0.3.0/Hourmorrow-0.3.0-Porch.mp4)　·　[Unity 工程与神殿交接](../../Game/README.md)

![从左岸跳上移动吊盘后的实机画面](03/ride.png)

建议先玩第三阶段。下载 ZIP，右键选“全部解压”，保留同一目录里的文件，双击 **Hourmorrow.exe**。进入后先找脚下的草边、会动的吊盘和右岸的沙漏灯，再尝试过岸。每版都能独立运行，无需 Unity。

| 阶段 | 试玩时看什么 | 半成品 | 完成说明和实测 | Windows x64 |
| --- | --- | --- | --- | --- |
| 一 · 路线原型 | 从左岸跳到盘上，再去右岸。踩空后能否马上再试 | [工程搭建](01-Setup.md) | [0.1.0](01-Play.md) | [下载](https://github.com/lupele/Hourmorrow_make/releases/download/porch-v0.1.0/Hourmorrow-0.1.0-Win64.zip) |
| 二 · 手感与镜头 | 对照小跳和满跳。盘面换向时看脚底，落空时看镜头 | [运动调试](02-Motor.md) | [0.2.0](02-Play.md) | [下载](https://github.com/lupele/Hourmorrow_make/releases/download/porch-v0.2.0/Hourmorrow-0.2.0-Win64.zip) |
| 三 · 水彩门廊 | 观察蓄力、空中转向、落地与亮灯。确认落点依然清楚 | [水彩预览](03-Art.md) | [0.3.0](03-Play.md) | [下载](https://github.com/lupele/Hourmorrow_make/releases/download/porch-v0.3.0/Hourmorrow-0.3.0-Win64.zip) |

前两版保留几何占位画面供对照。第三版使用独立的水彩场景与角色精灵。以上均为制作阶段的试玩版，版本号与设计稿的版本号分别管理。

0.3.0 已在带中文和空格的路径中重新解压。203 个文件与打包前逐个比对一致，解压版从 Boot 进入，按 1366×768 重跑过岸和重试通过。[解压复测记录](03/unpacked.txt)　·　[试玩包、工程与短片的 SHA-256](03/SHA256SUMS.txt)

## 单独下载 Unity 工程

[可编辑工程 ZIP，约 30 MB](https://github.com/lupele/Hourmorrow_make/releases/download/porch-v0.3.0/Hourmorrow-0.3.0-Unity.zip) 取自 [0.3.0 的提交](https://github.com/lupele/Hourmorrow_make/commit/0195f8bb6e11c75f08624ae57223e50fb1b23a8c)，包含 Game 工程和本工单的交付记录。解压到独立目录，在 Unity Hub 中添加其中的 `Game` 文件夹，使用 **6000.7.1f1**，打开 `Assets/Boot/Boot.unity` 后按 ▶。直接试玩请选页面顶部的 Windows 包。

已用这份 ZIP 在没有旧 Library 缓存的目录里从头导入。场景检查和运动重放与[原实测](03/motion.txt)一致，Windows 构建通过。在尚未注册神殿的版本中，带 `--temple` 启动会进入门廊，再次完成了过岸、跌落和重试。[独立构建复测记录](03/source-build.txt)

## 键盘

**A、D** 或 **←、→** 移动，松开立即停。**空格** 轻点小跳，按住蓄力，松开起跳。**R** 回到左岸。若坠落时一直按着键，先松开再按。**Esc** 退出。在第三版可用 **F1** 切换操作提示。

手感验收最有用的反馈是第一次犹豫的位置、当时按了什么，以及期待角色落在哪里。可以先自行尝试，再看每个版本说明中的示范步骤。

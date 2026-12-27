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

## 发布包复测

[0.4.0 发布页](https://github.com/lupele/Hourmorrow_make/releases/tag/porch-v0.4.0) · [对应提交](https://github.com/lupele/Hourmorrow_make/commit/55d76c4f0dff9874c9a9b63a11d867013ca1ff2d)

- **Windows 试玩包**　解压至另一个中文目录，逐一核对 203 个文件后运行。过桥、跌落重试、登台、换墙全部通过。[解压复测日志](02/unpacked.txt)
- **Unity 工程包**　解压后核对 167 个文件，Unity 6000.7.1f1 无旧缓存首次导入用时 99 秒。确认 Boot 和 MirrorPorch，重放 T01、T02 的输出与本页两份编辑器记录逐项相同。在该副本重新构建 Windows 程序，利用包内的测试脚本重跑两条路线均通过。[重新构建后的日志](02/rebuild.txt)
- **演示短片**　H.264，1280 × 720，30 帧每秒，无声。解码检查 435 帧，共 14.50 秒。在第 6 秒和第 10 秒可对照蓝釉和藤墙，第 13 秒可以看到铜钟点亮。

| 文件 | SHA-256 |
| --- | --- |
| Hourmorrow-0.4.0-Win64.zip | `b84744ccb3f3ee64b874eab7e80d1ada184da107af4f6fb4680d69f59e404216` |
| Hourmorrow-0.4.0-Unity.zip | `cad5dfd71ade3a615d7bfdaa8178e3fa9337348745e8f1fe006152cc42af1a98` |
| Hourmorrow-0.4.0-Porch.mp4 | `65a2d3775af342e648797d38e4bd26ca8fc595a62d4126aa3440758c372f4d16` |

发布后从上面的三个 GitHub 公开下载链接逐个读取附件，三个 SHA-256 值均与本机验收文件一致。

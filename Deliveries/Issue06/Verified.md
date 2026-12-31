# 0.5.0 下载与复测

[返回落脚验收](README.md) · [打开 GitHub 发布页](https://github.com/lupele/Hourmorrow_make/releases/tag/porch-v0.5.0) · [查看发布时的源码](https://github.com/lupele/Hourmorrow_make/tree/40a1500a98f5337e64e899bbb75a4a22cc168189)

2026 年 12 月 31 日复核。三个附件的文件名、大小和 GitHub 提供的 SHA-256 都与本地交付文件一致。未登录状态下，向三个公开下载链接请求文件开头 64 字节，均返回 HTTP 206，内容与总长度相符。

| 文件 | 字节数 | SHA-256 |
| --- | ---: | --- |
| [Windows 试玩包](https://github.com/lupele/Hourmorrow_make/releases/download/porch-v0.5.0/Hourmorrow-0.5.0-Win64.zip) | 180,042,413 | `62fe26e664cac9ed013c84a806711615e40fe65c32d970c61572f26397cfa6d5` |
| [Unity 工程](https://github.com/lupele/Hourmorrow_make/releases/download/porch-v0.5.0/Hourmorrow-0.5.0-Unity.zip) | 116,626,107 | `1b94f2cf0d57ecd547bfe37cd9c4d319759780c94f00f31d87d7f2943d3d5978` |
| [连续实机录像](https://github.com/lupele/Hourmorrow_make/releases/download/porch-v0.5.0/Hourmorrow-0.5.0-Porch.mp4) | 12,796,062 | `fb7a3d309c82ab4b851bcf88a2729cf80ca844897be23721ee24ae132b0a4172` |

## 解压后复测

- Windows 包共 205 个文件。解压到新目录后逐文件比对通过，实际运行了[钟塔落脚](02/zip-tower-foot-60-1280.txt)和[换景登顶](02/zip-studies-60-1280.txt)。
- 工程包共 443 个文件。使用 Unity 6000.7.1f1 在两个不同目录分别从空白缓存导入，确认可用的 19 个角色姿势切片、9 套试景、4 个自定义着色器，以及 Boot、MirrorPorch、Temple 的构建顺序。编辑器的过桥、登台和落脚测试与原工程逐行一致。核对时控制台无错误或警告。
- 录像完整解码 690 帧。分辨率 1280 × 720，每秒 30 帧，时长 23 秒，无音轨。约第 5 秒放大看接触点，第 7 秒原地换夜景，第 16 秒看金影下坠，第 19 秒看抓墙。

## 从交付源码重建

从发布的工程包再次解压，通过 Unity Pipeline 调用 `Hourmorrow > Build Windows playtest` 对应的构建方法，生成独立的 Windows 程序。重建环境为 Unity 6000.7.1f1，在无图形界面、两个工作线程下运行。Windows 程序的两次回放均使用本机 RTX 4060 Laptop GPU。在独立构建中重放以下两项，比较游戏内记录。除耗时外，两个版本对应的结果逐行相同。

| 1280 × 720，模拟 60 帧 | 发布包解压程序 | 工程重新构建 | 对照结果 |
| --- | --- | --- | --- |
| 夜景落脚 | [记录](02/zip-tower-foot-60-1280.txt) | [记录](02/rebuild-tower-foot-60-1280.txt) | 第 547 帧完成。288 对连续采样，含 121 对吊盘采样 |
| 试景和登顶 | [记录](02/zip-studies-60-1280.txt) | [记录](02/rebuild-studies-60-1280.txt) | 第 538 帧完成。9 套布景，登台途中过渡 6 次，登顶并重试成功 |

## 退出日志中的已知提示

[退出检查摘要](02/exit-checks.txt)对照了 0.4.0 的 12 份、0.5.0 的 44 份和独立重建的 2 份运行日志。每次都在输入系统关闭后看到两条 `ComputeBuffer` 回收提示，Direct3D 12 还记录了两块各 4,096 字节的资源未主动释放。58 次都已完成各自的检查。在 185 秒的静置、频繁换景和正常操作过程中没有出现这些提示。项目脚本没有直接分配该类缓冲区，具体来源尚未确定。后续升级渲染管线时可对照这些记录复查。

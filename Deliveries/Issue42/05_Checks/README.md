# P6 · 41 / 05　神殿与选关验收 · 阶段完成 · v5b

[工单 #42](https://github.com/lupele/Hourmorrow_make/issues/42)　[阶段索引](../README.md)　[初测记录](https://github.com/lupele/Hourmorrow_make/tree/3422dc5/Deliveries/Issue42/05_Checks)　[三份下载](https://github.com/lupele/Hourmorrow_make/releases/tag/temple-42-v1)　[SHA-256](SHA256SUMS.txt)

![上台阶后，在双灯之间的圆印按 E](Gate.png)

## 验收结论

**#42 三项均已通过。** 从[初测提交](https://github.com/lupele/Hourmorrow_make/commit/3422dc563548e559946738de4a8367890e3b63c8)导出 Unity 工程包，在没有 Library 的新目录导入、编译和构建。表内证据来自重新解压的 Windows 包。验收程序只通过 Input System 输入，角色由实际控制脚本驱动。

| 要核对的行为 | 怎么试 | 结果 |
| --- | --- | --- |
| 同一入口、四种动作、台阶与拱门 | 运行「进入时间神殿.cmd」，停一下，向左右转身，绕池沿左路到双灯门，按 E，取消并穿过门洞。走到尽头拉远俯看，再转身下阶 | 通过。Boot 首场景只加载一个目标场景，庭院只有一个启用的主相机。HM.01、03、04、05 均已触发。两处台阶各 2 级，实测单级高 51.2 毫米。[完整路线](Win64-Sealed.txt) |
| 至少两关、两种进度、章节名与原因 | 在选关中选第二项，按 E 查看。关闭程序，用「两关解锁试验.cmd」再试 | 通过。默认「序章 · 时烬之庭／镜影门廊」已开，「第一章 · 永恒之森／永恒树阶」锁定并提示先完成序章。试验进度 1 两关均开放。[锁定原因](../04_Player/Locked.png) · [双关解锁](Unlocked.png) · [进度 1 记录](Win64-Opened.txt) |
| 原位取消、恢复控制、无重复输入 | 菜单中按住 S 再按 Esc，保持 S 并按 W。反复按住 E 取消，离开圆印后再按 E。加测鼠标和手柄 | 通过。两种进度各打开及取消 6 次，原位偏移均为 0 毫米。按住的确认键不重开，新的方向即时生效，按 E 查看不会转场。虚拟鼠标与手柄分别验证选项与取消 |

![两关解锁试验](Unlocked.png)

## 脚底、衣摆和镜头

- 在从工程包导入的编辑器中，运行 **Hourmorrow → Temple → Measure stair contact**。脚本[按主导骨骼分开测量](../../../Game/Assets/Temple/Editor/TempleFootfall.cs)，不依赖角色控制器给出的鞋底目标值。两处石阶均按约 −1°、24°、−41° 三条方向上、下行，错开步相并在边缘停步、原地转身。
- 原先的低点检测混合了鞋底和下摆，转身时也可能漏掉划过立面的鞋尖。现已分别处理披风抬升和鞋面探测。每个姿态读取 60,517 个顶点，5,010 个姿态均在 3 毫米容差内，衣摆最低净空约 9 毫米。见[重建记录](Rebuild.txt)。
- 仅靠碰撞射线会漏掉贴在镜头前的藤叶。现在同时对比角色显示与隐藏两次绘制，按人物投影取样。1080p 下穿门、绕柱、俯看拱顶、银杏旁四处，取样区域中发生显著变化的像素占 74.6%、84.1%、82.7%、69.6%。这些百分比用于筛查遮挡，不能当作全身可见面积。

![回廊尽头，镜头俯看约 45 度](Vault.png)
![银杏旁的东廊，回望角色正面](Ginkgo.png)

## 程序与复测

环境为 Windows 11、Unity 6000.7.1f1、RTX 4060 Laptop GPU。神殿实机使用 Direct3D 11。运行 [Test-Temple.ps1](../../../Game/Tools/Temple/Test-Temple.ps1) 和 [Test-Player.ps1](../../../Game/Tools/Test-Player.ps1) 即可复测。下列命令在 Game 目录使用，替换为自己的解压路径。

```powershell
$player = 'D:\Hourmorrow-Temple42-Win64\Hourmorrow.exe'
& '.\Tools\Temple\Test-Temple.ps1' -Player $player -Width 1920 -Height 1080 -Hz 60 -Progress 0 -Explore -Devices -Vault -Capture -Lettering
& '.\Tools\Temple\Test-Temple.ps1' -Player $player -Width 1280 -Height 720 -Hz 30 -Progress 1 -Lite -Devices -Vault -Capture
& '.\Tools\Test-Player.ps1' -Player $player -Width 1280 -Height 720 -Hz 60
& '.\Tools\Test-Player.ps1' -Player $player -Ascent -Width 1024 -Height 768 -Hz 30
```

| 运行 | 实际记录 |
| --- | --- |
| [1080p 默认进度](Win64-Sealed.txt) | 56.768 米，3,890 帧，501 帧触发避让，物理视线被挡 0 帧。独立蒙皮抽样 15 次，最低点离地误差最大 0.0232 毫米 |
| [720p 试验进度 1](Win64-Opened.txt) | 22.063 米，1,018 帧，关闭多重采样，物理视线被挡 0 帧，完整俯视环绕通过 |
| [1024 × 768 毛笔版](Win64-Brush.txt) | 另用 `--temple-brush` 启动，6 次打开与取消。核对了[小屏菜单的文字、图标和锁定原因](Brush-4x3.png) |
| [过桥 T01](Win64-T01.txt) | 未指定神殿，跌落后再次过桥成功，正交相机，3D 物理组件计数 0 |
| [登台 T02](Win64-T02.txt) | 同一个程序登上钟台，验证藤墙和蓝釉墙，正交相机，3D 物理组件计数 0 |

程序记录的 0.3.0 继承自共用项目设置。该验收包以 **temple-42-v1** 和压缩包哈希识别。目标 30 或 60 Hz 用于比较输入与接地。隐藏窗口截帧有额外读回耗时，记录不代表长时间全屏帧率。图像均由运行中 Unity 的游戏相机直接输出。日志只保留测试标记行。

## 发布后核验

[开发预发布页](https://github.com/lupele/Hourmorrow_make/releases/tag/temple-42-v1)的标签指向 [ef41d5d](https://github.com/lupele/Hourmorrow_make/commit/ef41d5deb90ef8b233d497eb1365182bdf0211b7)。构建使用的 3422dc5 至该标签之间只增加交付记录，Game 与 Art 内容没有改动。发布后三份压缩包均已从 GitHub 重新下载。实收字节数与远端一致，回读文件、GitHub 资产摘要和本地打包文件的 [SHA-256](SHA256SUMS.txt) 三方相同。

| 文件 | 实收字节 | 核验 |
| --- | ---: | --- |
| [Hourmorrow-Temple42-Blender.zip](https://github.com/lupele/Hourmorrow_make/releases/download/temple-42-v1/Hourmorrow-Temple42-Blender.zip) | 62,821,335 | 通过 |
| [Hourmorrow-Temple42-Unity.zip](https://github.com/lupele/Hourmorrow_make/releases/download/temple-42-v1/Hourmorrow-Temple42-Unity.zip) | 60,654,659 | 通过 |
| [Hourmorrow-Temple42-Win64.zip](https://github.com/lupele/Hourmorrow_make/releases/download/temple-42-v1/Hourmorrow-Temple42-Win64.zip) | 120,700,089 | 通过 |

## 边界和待验收项

本次验收范围为选关与取消。进度是进程内的试验值，关卡名称和解锁关系可在接入正式数据时调整。正式进关和返回由 [#43](https://github.com/lupele/Hourmorrow_make/issues/43) 接入，庭院修复和灯芯交互未接入，完整 T30 留待集成后复测。实体手柄、其他显卡、长期性能以及美术偏好仍待实机或玩家验收。

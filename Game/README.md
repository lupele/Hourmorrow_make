# 时烬之庭 · Unity 工程

[镜影门廊 #2](https://github.com/lupele/Hourmorrow_make/issues/2) 和 [时间神殿 #42](https://github.com/lupele/Hourmorrow_make/issues/42) 共用本工程。目标平台为 Windows x64。制作版本只放在 Hourmorrow_make。

**直接试玩**　[下载门廊 0.5.0](https://github.com/lupele/Hourmorrow_make/releases/download/porch-v0.5.0/Hourmorrow-0.5.0-Win64.zip)，全部解压后双击 `Hourmorrow.exe`。默认过桥，按 Tab 进入 [#3 登钟台](https://github.com/lupele/Hourmorrow_make/blob/porch-v0.5.0/Deliveries/Issue03/README.md)。A、D 移动，空格蓄力，松开起跳，空中再按一次借力。按 L 在下次落地时自动停住，V 放大，英文句点键逐帧，P 继续。F5 切换银杏林和钟塔，F6 试景。F1 控制提示，R 重试，Esc 退出。[#6 操作与落脚验收](../Deliveries/Issue06/README.md)。[过桥的三阶段记录](https://github.com/lupele/Hourmorrow_make/tree/porch-v0.3.0/Deliveries/Issue02)。

## 启动和目录约定

- Unity Hub 中选“添加本地项目”，选本目录 `Game`。本机绝对路径为 `C:\Users\32297\Downloads\Hourmorrow\Hourmorrow_make\Game`。使用 **Unity 6000.7.1f1**、Universal 2D、C# 和 Input System。无需创建 Unity Cloud 项目。
- 统一入口定在 `Assets/Boot/Boot.unity`。打开后按 ▶ 默认进入 `Assets/SideScroll/Porch/MirrorPorch.unity`。房间编号为 `mirror-porch`。第一次打开如看到空白或模板场景，先双击 Boot。编辑器里再次按 ▶ 停止。[独立的 0.5.0 工程包](https://github.com/lupele/Hourmorrow_make/releases/download/porch-v0.5.0/Hourmorrow-0.5.0-Unity.zip) 包含 Boot、二维门廊及独立神殿场景，解压后选择其中的 `Game` 文件夹。独立程序加 `--climb` 可直达高台，加 `--tower` 从幽暗钟塔开始。
- 入口及构建由 #2 维护。所有横版内容在 `Assets/SideScroll/`，使用正交相机、二维精灵、二维碰撞，单位向右为 +X，向上为 +Y。角色位置以鞋底为准。神殿的模型、材质、三维角色和碰撞均留在独立场景。
- 本机使用 Unity CLI 时给每条编辑器命令传 `--project-path` 和上面的完整工程路径。写入前检查目标场景和未保存状态。不要让两个编辑器同时打开同一工程。Git 提交只选自己负责的路径，连同相应的 `.meta` 一起提交。

## 给 #42 和 #43 的约定

1. [时间神殿](https://github.com/lupele/Hourmorrow_make/blob/porch-v0.5.0/Deliveries/Issue42/04_Player/README.md)已在独立目录 [Assets/Temple](Assets/Temple/) 接入，场景为 `Assets/Temple/Scenes/Temple.unity`。神殿使用独立的三维 Renderer，横版的二维 Renderer 保持为索引 0。主角只在神殿场景中载入。
2. 工程的启用场景依次为 Boot、MirrorPorch、Temple。由 **Hourmorrow → Temple → Build Windows player** 构建后，运行 `Hourmorrow.exe --temple` 可直达神殿。WASD 绕过水池，在左侧双灯拱门的圆印按 E 选关，按 Esc 取消。追加 `--temple-progress=1` 试两关解锁，追加 `--temple-brush` 试毛笔标题。早期仅含门廊的独立压缩包没有这座庭院。[复测与打包](Tools/Temple/README.md)。
3. #43 确认出发时只传关卡编号、能力和增幅数据，用 `LoadSceneMode.Single` 切换。禁止跨场景保留三维主角、相机或输入组件。完成或确认放弃后再单独加载神殿。正常续玩与存档属于后续工单。

## 开发和复测

- 用 Unity Hub 安装对应版本的 Windows 构建支持。工程已记录 URP、Input System 和 Unity Pipeline 1.2.0 的依赖。第一次导入需要等待 Package Manager 准备包。进入 `Hourmorrow > Build Windows playtest` 可生成 `Builds/<版本>/Hourmorrow.exe`。先保存场景。为保留旧版，同名程序已存在时请先在 Player Settings 更改 Version。
- 选中 `MirrorPorch.unity` 并在编辑模式打开，运行 `Hourmorrow > Test porch movement in open room`。菜单在 Console 输出两种跳高、助跑速度、起跳宽限、落地预输入、整周期的过岸成功数与盘上漂移。它会检查 Boot 的构建顺序、门廊的相机和二维组件，以及有无误接模型或神殿依赖。
- `Hourmorrow > Test bell ascent in open room` 在同一场景执行 T02。`Editor/ClimbLab.cs` 逐步重放离地、按键缓冲、换墙和登台，输出 F3 边角修正、F4 顶点缓降的对照结果。`ClimbRoute` 管理启用的二维物件，墙体的 `gripHeight` 从碰撞框下沿往上量，不随皮肤变化。`GoldEcho` 使用角色的精灵副本，不带碰撞体。
- `PorchRoom` 以每秒 120 步驱动两个运动学 Rigidbody2D。水平方向直接响应按键，`PorchMotor` 读取当前路线的 BoxCollider2D 包围盒，过桥启用四个，登台启用五个，用上一步与本步的相对高度判定落脚，并记录脚底相对吊盘的水平偏移。吊盘只能从上方落上去。当前只适用于本房间的轴对齐平面，后续斜坡、其他朝向的墙和旋转平台需另行测试。
- 在编辑模式运行 `Hourmorrow > Test foot contacts in open room` 验证换脚和吊盘支撑，见 `Editor/FootfallLab.cs`。运行时 `KeeperGait` 在模拟步里锁定承重脚，`KeeperActor` 负责换帧和衣摆，`PorchScenery` 用二维精灵和材质切换明暗与试景。`Art/Footfalls`、`Art/Studies` 保存素材、切片和着色器，详见 [#6 美术记录](../Deliveries/Issue06/Art.md)。
- 画面、视差和提示分别见 `PorchView`、`PorchAutumn`、`PorchCaptions`。分层素材已由生图工具根据本项目原画和人设辅助制作，见 `Art/Watercolor` 与 `Art/Valley.png`。切图、枢轴和导入参数保存在相应 `.meta`。早期几何占位素材与 `Tools/Art/porch-art.cjs` 留作对照，构建时无需 Node。重新生成小图时可按文件名传 `Bootlet Wash`，以免覆盖其他占位图。

在 Game 目录用 PowerShell 可重放以下独立程序测试。日志会写入程序旁的 `Checks`。指定自动回放参数后，门廊读取单独的虚拟键盘。换景测试会把第二个空闲键盘设为当前设备，复查输入隔离。脚本逐项核对结束标记，任何一项丢失都会报错。静置测试使用真实时间且不注入输入。

```powershell
$player = '.\Builds\0.5.0\Hourmorrow.exe'
& '.\Tools\Test-Player.ps1' -Player $player -Width 1280 -Height 720 -Hz 60
& '.\Tools\Test-Player.ps1' -Player $player -Ascent -Width 1024 -Height 768 -Hz 30
& '.\Tools\Test-Player.ps1' -Player $player -Footfalls -Tower
& '.\Tools\Test-Player.ps1' -Player $player -Studies -Width 1920 -Height 1080 -Hz 120
& '.\Tools\Test-Player.ps1' -Player $player -Observe
```

需要截图时，直接在普通窗口运行 `Hourmorrow.exe --porch-check`。追加 `--ascent-check` 检查登台和换墙。单独追加 `--foot-check` 检查角色、落脚和暂停，`--study-check` 检查换景，`--sight-check` 检查真实前景像素，均可配合 `--tower`。前景测试可再加 `--climb` 复测高台。追加 `--porch-film --foot-film` 可保存 690 张连续 PNG，请预留 2 GB。程序会自动结束。此选项只记录游戏渲染的内容。

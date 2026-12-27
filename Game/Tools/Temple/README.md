# 时间神殿的制作与复测

[第四阶段实机图与操作](../../../Deliveries/Issue42/04_Player/README.md)　[Blender 场景](../../../Art/Environments/Sanctuary/03_Lighting/README.md)　[游戏工程](../../README.md)

## 直接运行

用 Unity 6000.7.1f1 打开 `Game`，双击 [Temple.unity](../../Assets/Temple/Scenes/Temple.unity) 并播放。现有资源已齐备，无需导出或重新烘焙。独立程序由 [Boot](../../Assets/Boot/Boot.unity) 加载，带 `--temple` 进入庭院，无参数时仍由二维门廊接管。

[TempleBuilder.cs](../../Assets/Temple/Editor/TempleBuilder.cs) 只在明确调用时运行。停止播放、保存工作并单独打开 Boot，选 **Hourmorrow → Temple → Build Windows player**，在 `Builds/Temple42/BuildStatus.txt` 看到 PASS 后启动程序。菜单会重建同名测试目录下的程序，请把希望保留的旧包另存。用同一编辑器的 Unity Pipeline 调用 `TempleBuilder.Check()` 可复查材质引用、字体、主角和相机。共享 Renderer 0 保留给横版，Renderer 1 为 [Sanctuary](../../Assets/Temple/Settings/Sanctuary.asset)。神殿相机临时复制当前 URP 配置，离开时恢复。

## 修改环境时

1. 保留 [#41 原始角色](../../../Art/Characters/Protagonist/TempleRig_v01/README.md)。在 [场景副本](../../../Art/Environments/Sanctuary/03_Lighting/Sanctuary.blend) 编辑物件，保留分组前缀、材质名与顶点色。使用米制单位。Blender 平面 XY 对应 Unity XZ，高度 Z 对应 Unity Y。
2. 保存到仓库内原有布局，处于对象模式，检查没有选错文件或隐藏需要导出的物件。用 Blender 5.2 在场景中执行 [export_parts.py](export_parts.py)。它按 10+20、30+50、40、60 导出无动画 GLB 到 `Game/Builds/TempleSource`，保留硬边、活动顶点色及两套天空 UV，不保存或改写 .blend。旧的 GLB 会阻止二次导出，请先把上次结果另存。
3. 在 Game 目录用全新 PowerShell 会话运行下方命令。外部 Python 需 3.10 以上及 NumPy。默认输出是尚不存在的 `Builds/TempleTransfer`。也可以传 `-Source` 与 `-Output` 指向新的一对目录。脚本不写 Assets。
4. 对比 `TempleTransfer/Court` 中的四份 `.hmregion` 和两份 `.hmlight`。验证后将它们作为一组复制到 [Assets/Temple/Court](../../Assets/Temple/Court)，保留 Unity 的 .meta。网格导入器按名称关联材质与现有场景物件。改分组时要一起维护 [pack.py](pack.py) 和场景装配，新增材质时更新 [palette.json](palette.json)。改石阶、碰撞体、拱门或日光方向时，也要核对 [TempleLayout.cs](../../Assets/Temple/Runtime/TempleLayout.cs)、TempleBuilder、[着色器](../../Assets/Temple/Shaders) 和烘焙参数。
5. 回到 Unity，检查编译、材质和场景引用，再按下方方法复测。仅当需要从头装配时才在单独副本中调用 `TempleBuilder.Assemble(true)`，它会覆盖副本中的 Temple.unity。已有编辑可直接保存在当前场景，不必重新装配。

```powershell
& '.\Tools\Temple\Rebake.ps1' -Python 'python'
```

## 资源约定

- [pack.py](pack.py) 合并同类的静态网格，保留可独立转动的环、微粒和灯芯。叶脉由叶片拓扑生成的 UV 驱动。36 字节的顶点包含位置、法线、遮蔽、颜色、UV 和材质参数。
- [Daybreak.cs](Daybreak.cs) 独立采样 48 个环境方向与 28 个日光方向。AO 写进顶点和地面光照。3584 像素日深度图约束光束和接触阴影，1792 像素双通道地面图保存漫射遮蔽和日照。移动静态物件后需重烘。水面通过关闭自身与 UI 图层的倒影相机更新。
- [主角 FBX](../../Assets/Temple/Hero/HM_TempleRig_Sanctuary.fbx) 是经过筛选的角色副本。运行时缩放 0.32，保留骨骼名，使用 HM.01、03、04、05 的原地动作。步相按实际行程推进，腿部解析求解，披风和前襟在台阶上分别采样、共同抬升。不要把完整排演 HM.00 接到输入控制上。
- 两个原字体均附带 SIL OFL 1.1 许可。发布试玩包时一并分发 [站酷小薇体许可](../../Assets/Temple/Fonts/zcoolxiaowei-OFL.txt) 和 [马善政楷书许可](../../Assets/Temple/Fonts/mashanzheng-OFL.txt)。

## 检查实机

```powershell
$player = '.\Builds\Temple42\Hourmorrow.exe'
& '.\Tools\Temple\Test-Temple.ps1' -Player $player -Width 1920 -Height 1080 -Hz 60 -Progress 0 -Explore -Devices -Vault -Capture
& '.\Tools\Temple\Test-Temple.ps1' -Player $player -Width 1280 -Height 720 -Hz 30 -Progress 1 -Devices -Capture
```

脚本启动指定程序，使用 Input System 虚拟设备，不向桌面发按键。记录在程序旁 `Checks`，两种进度的静帧分别在 `Sealed` 与 `Opened` 中。同参数复跑会更新旧日志。基本路线走过两组台阶和双灯门，打开与取消四次。下表参数按需组合。

| 参数 | 增加的内容 |
| --- | --- |
| `-Explore` | 沿外环经长椅、银杏、东廊、书桌到水池，检查边界和帮助 |
| `-Devices` | 加测虚拟鼠标、手柄的打开、切换和取消 |
| `-Vault` | 走至回廊尽头，向下俯视 45 度，拉远并旋转一周 |
| `-Capture` | 将实机相机含后处理与界面的结果写成 PNG。与 Vault 同用时还比较主角可见与隐藏两次绘制的中心区域 |
| `-Lettering` | 同一菜单追加另一套标题字形的静帧 |
| `-Lite` | 关闭多重采样以比较负载，保留主要光影与倒影 |

测试进度仅影响这一次进程。隐藏运行时的循环间隔包括截帧和读回耗时，不能代表显示器上的实际帧率。未串接正式进入关卡或存档。

## 交付 Windows 试玩包

在 Game 目录运行以下命令。请为每次打包指定新的输出名。脚本只带上独立程序、运行库、说明、启动脚本和许可，排除检查结果与符号备份。ZIP 包含一层同名文件夹。

```powershell
& '.\Tools\Temple\Package-Temple.ps1' -Player '.\Builds\Temple42\Hourmorrow.exe' -Output '.\Builds\Hourmorrow-Temple42-Win64'
```

[TempleFootfall.cs](../../Assets/Temple/Editor/TempleFootfall.cs) 在编辑器菜单 **Hourmorrow → Temple → Measure stair contact** 中运行。它新建临时预览场景，按主导骨骼分别评估靴底与衣摆，检查完即关闭预览场景。

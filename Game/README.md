# 时烬之庭 · Unity 工程

[镜影门廊 #2](https://github.com/lupele/Hourmorrow_make/issues/2) 和 [时间神殿 #42](https://github.com/lupele/Hourmorrow_make/issues/42) 共用本工程。目标平台为 Windows x64。制作版本只放在 Hourmorrow_make。

## 启动和目录约定

- Unity Hub 中选“添加本地项目”，选本目录 `Game`。本机绝对路径为 `C:\Users\32297\Downloads\Hourmorrow\Hourmorrow_make\Game`。使用 **Unity 6000.7.1f1**、Universal 2D、C# 和 Input System。无需创建 Unity Cloud 项目。
- 统一入口定在 `Assets/Boot/Boot.unity`。打开后按 ▶ 默认进入 `Assets/SideScroll/Porch/MirrorPorch.unity`。房间编号为 `mirror-porch`。第一次打开如看到模板场景，先双击 Boot。准备期间以阶段交付记录为准。
- 入口及构建由 #2 维护。所有横版内容在 `Assets/SideScroll/`，使用正交相机、二维精灵、二维碰撞，单位向右为 +X，向上为 +Y。角色位置以鞋底为准。神殿的模型、材质、三维角色和碰撞均留在独立场景。
- 本机使用 Unity CLI 时给每条编辑器命令传 `--project-path` 和上面的完整工程路径。写入前检查目标场景和未保存状态。不要让两个编辑器同时打开同一工程。Git 提交只选自己负责的路径，连同相应的 `.meta` 一起提交。

## 给 #42 和 #43 的约定

1. 神殿源美术继续独立制作。导入用副本放在 `Assets/Temple/`，场景约定为 `Assets/Temple/Scenes/Temple.unity`。本次不创建或覆盖该目录。神殿需自行配置 URP 的三维 Renderer，在其相机选择对应索引，保留横版默认的 2D Renderer。
2. 神殿准备好后，把该场景**追加**到启用的构建场景。保持 Boot 排第一、MirrorPorch 可独立启动。在启动参数中加 `--temple` 即可从同一入口预览已注册的神殿。没有注册时仍进入门廊。只负责选关的 #42 不必实现切关。
3. #43 确认出发时只传关卡编号、能力和增幅数据，用 `LoadSceneMode.Single` 切换。禁止跨场景保留三维主角、相机或输入组件。完成或确认放弃后再单独加载神殿。正常续玩与存档属于后续工单。

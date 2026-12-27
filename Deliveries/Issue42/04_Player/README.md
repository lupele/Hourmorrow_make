# P6 · 41 / 04　庭院实机与选关 · 半成品 · v4a

[工单 #42](https://github.com/lupele/Hourmorrow_make/issues/42)　[Unity 场景](../../../Game/Assets/Temple/Scenes/Temple.unity)　[第三阶段的 Blender 场景](../../../Art/Environments/Sanctuary/03_Lighting/README.md)

![由 Unity 主相机输出的第一版晨光](Dawn.png)

## 试走

用 Unity 6000.7.1f1 打开共用 [Game](../../../Game)，在 Project 里打开 `Assets/Temple/Scenes/Temple.unity`，按播放。构建版从 Boot 启动，追加 `--temple` 进入神殿，默认仍去镜影门廊。

沿石阶向前，绕过水池向左走到双灯拱门下的圆印。WASD 移动，左右方向键转身，按住鼠标右键环视，滚轮调整距离，C 回正。E 打开选关，上下切换，E 查看，Esc 取消。F1 查看操作，F2 暂时隐藏提示。

![锁定关卡与原因](Locked.png)

## 进度

庭院四组美术网格、主角蒙皮和四段动作已接入。入口、横版和神殿共用一个程序，只有神殿相机选择了新增的 3D 渲染器。Win64 初测已触发待机、行走、转身、选关，连续四次取消回到原地。插图由同一运行中的 Unity 相机输出，虚拟键盘只在启动检查时创建。

## 待调整

入口灯和沙漏还缺少柔和亮部，石面细孔过密，主角背光处的铜环偏淡。将继续核对水中倒影、斜角穿门时的镜头、中文清晰度、另一种试验进度及横版回归。当前关卡与解锁关系只用于演示，无写档。正式出发与返回由 [#43](https://github.com/lupele/Hourmorrow_make/issues/43) 接入。

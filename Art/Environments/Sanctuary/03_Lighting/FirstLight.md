# 云海纹理 First Light

[原始图像](FirstLight.png)　[时间神殿 #42](https://github.com/lupele/Hourmorrow_make/issues/42)

这张 2172 × 724 的横幅只提供晨曦和云层。使用内置 ImageGen 按下方英文提示词生成。神殿、人物、池水、浮岛钟塔与植物由场景内三维模型形成，预览由场景相机直接输出。图像已打包进 .blend，可直接在材质 S42.First light 的两个图像节点里替换。

穹顶有两套 UV。朝北看，曙光穿过右侧拱门。朝南回望时，另一套 UV 采样同幅画面的无日区域，避免出现第二轮太阳。远塔独立于穹顶，走动时有视差。

## 生成提示词

```text
Use case: stylized-concept
Asset type: seamless panoramic environment sky texture for an original 3D fantasy game. Wide horizontal 3:1 panorama at the highest detail, 3840 x 1280 if possible. Create only SKY AND CLOUDS, edge-to-edge.
A breathtaking sea of luminous clouds at first dawn, viewed from a few metres above their tops at the elevation of a floating sanctuary. A flat horizon exactly halfway up. From there to the bottom of the frame, an infinite layer of opalescent billowing rounded cloud tops with chasms of atmospheric haze in between, layered in scale from rolling soft foreground to fine distant low stratus. In the upper half, tranquil blue periwinkle sky fading to peach pink and apricot along the horizon, with graceful isolated towering cumulus, thin luminous wisps and high cirrus, plenty of breathing space around the horizon in the middle. Low gentle buttery-gold light originating from a small pale sun at 74% of the image width, 46% from top, partly screened by warm haze. The left third is cooler, airy blue-mauve, pale silver, and rose. Horizontal open sky, generous negative space in the middle band. Subtle atmospheric scattering, silver and honey linings on sunlit cloud edges, rich blue-violet occlusion below the clouds.
A painterly, high-budget animated feature background, finely blended, luminous and gently textured, clear silhouettes. Soft, radiant, wistful and hopeful. Nothing dramatic or threatening. Match the far left and far right edges in brightness and colour for horizontal wrapping. No borders or panels, no text, no objects, no ground, no skyline, no mountains, no rocks, no ocean or water, no birds, no islands, no figures, no architecture whatsoever. Unlike a fisheye, do not curve the horizon.
```

# 镜影门廊 0.5.0 · 美术来源与接入

[本阶段记录](README.md) · [角色图集](../../Game/Assets/SideScroll/Porch/Art/Footfalls) · [可选布景](../../Game/Assets/SideScroll/Porch/Art/Studies)

本阶段沿用项目概念图、主角设定和门廊已有水彩图层，借助图像模型制作素材。以下保留制作时的原始提示词，便于后续画师接手。引用只列文件名，主角设定原件和用户分享的拼贴参考图未随包上传。后者用于研究蓝、白、黑的对比、撕纸边和错位印刷。

## 运行时怎样用

- [KeeperActor](../../Game/Assets/SideScroll/Porch/KeeperActor.cs) 选择兜帽、外披风、内衬和鞋。内衬素材原稿尝试过较长的下摆，游戏按短披风的肩高和鞋底重新裁定显示高度。跑步时收住膝盖和大腿，外轮廓主要靠前倾的兜帽、扬起的外披风和滞后的时间环表现速度。图集中的完整肢体没有直接作为整腿播放。
- [KeeperGait](../../Game/Assets/SideScroll/Porch/KeeperGait.cs) 在脚着地时记住它相对落脚面的水平位置。鞋底的枢轴按最低可见像素校正。角色图、环、借力金影和装饰都没有承重碰撞。
- [PorchScenery](../../Game/Assets/SideScroll/Porch/PorchScenery.cs) 控制 F5 的两套布景与 F6 的九套试景。原画只提供图层。悬挂物、墙段亮边和平台顶边跟随游戏中的真实位置。前景用 [ClearSight](../../Game/Assets/SideScroll/Porch/Art/Footfalls/ClearSight.shader) 在关键位置让出视线，试景地形使用 [StudySurface](../../Game/Assets/SideScroll/Porch/Art/Studies/StudySurface.shader)。
- 美术是手绘风格的分层动画。换帧、摆动与停顿由程序驱动，仍可由画师替换切片。修改精灵后应重新运行 T05，检查脚底、转向和接触阴影。

## 制作记录

### [Hoods.png](../../Game/Assets/SideScroll/Porch/Art/Footfalls/Hoods.png) · 眼睛和兜帽的六个朝向

参考文件为 主角人设图.png、Keeper.png。采用透明背景。

<details>
<summary>原始提示词</summary>

```text
A production watercolor animation sheet of the little spirit keeper's HEAD only. Match the exact pointed teardrop monk's hood and luminous eyes in the character design (image 1), and hand painted texture of the top left head in image 2. Clean 3 columns by 2 rows, six isolated complete head drawings evenly spaced in 6 identical square cells on a 3:2 wide canvas. Real transparent alpha behind. No body, NO collars, no mantle or pendant, no ring, no neck, no feet, no cast shadows. Only the six heads, same proportions and size. Each lower point comes together to a precise tiny graphite black V chin. The top point is a curled elegant asymmetrical flame tip. The little main character has an empty deep soot BLACK shadow oval face inside a folded graphite black hood with hairline golden brass piping on the opening and two SMALL, BRIGHT, warm, solid luminous vertical oval eyes WITHOUT pupils (simple ivory seeds of light). No other facial features. The side turned faces should show a larger mass of hood behind, and a compressed opening at the right. This is beautifully crafted 2D ink and gouache watercolor on textured paper, cold gray layered folds and delicate luminous honey-gold sunlight touching the top left rim, rich contrast, readable when the head is just 48 pixels. No plastic, no lettering, no borders, no background, no labels.
Top row LEFT to RIGHT: 1) The regular keeper from reference image 2 looking right in a relaxed 3/4 view with two eyes slightly offset right. 2) Facing DIRECTLY FRONT in a symmetric pivot frame, two evenly spaced glowing oval eyes. 3) turning further to the right, a perfectly clear RIGHT profile with ONE bright eye near the right rim, the large dark fabric of the hood swelling to the left.
Bottom row LEFT to RIGHT: 4) determined fast running, head pitched forward at 18 degrees toward the RIGHT, looking right, tip blown back, near right profile with two foreshortened glowing eyes. 5) head tilted back looking UP and RIGHT watching the next landing, lifted gaze, both eyes clearly visible, hood curl leans back. 6) head bowed looking down and RIGHT after the landing eyes visible but slightly narrowed, folded hood top curling over, solemn. Six drawings, two rows of THREE, fill cells without cropping. Keep the same dark fabric and same identity throughout.
```

</details>

### [Mantles.png](../../Game/Assets/SideScroll/Porch/Art/Footfalls/Mantles.png) · 外披风的九个姿势

参考文件为 主角人设图.png、Keeper.png。采用透明背景。

<details>
<summary>原始提示词</summary>

```text
Create production animation sprite art for the original Chinese watercolor game Hourmorrow. Use the first image as the exact character/costume design, the second image (upper right cloak) as the EXACT painting, shading, value contrast, layer style to match. Output a single square PNG with a genuinely transparent background, absolutely no matte or backdrop. This asset is a neatly spaced sprite atlas of ONLY 9 headless cloak drawings, three rows and three columns, one complete hand-painted separate sprite centered in each equally sized square cell, with clear transparent gutters all around each, no cropping, no overlap, no dividing lines. Do NOT draw any head, hood, limbs, boots, people, ring, hourglass pendant, shadow on the ground, sparkle effects or captions. All are garments ready to be put on the little shadow keeper, invisible neck under a short raised folded cowl with a tiny, simple, polished diamond shaped gold clasp at front. We will attach the pendant separately. Each garment must have the same anatomy, soot charcoal graphite BLACK fabric, deep ink-black pleated inner tunic and a short overlapping shoulder cape, distinctive fine antique-gold clock minute ticks along the bottom of the scalloped pointed petals with narrow gold piping. Subtle painterly textured wet watercolor and gouache with warm reflected rim light, meticulously shaded folds on substantial cloth. Keep clear long tapering points, not ragged. Vary the outline and the direction of the cloth across ALL nine frames to show a lively wind response; consistently oriented three-quarter side facing RIGHT with tiny clasp on the RIGHT of center, longer tails trailing to the LEFT except the middle cell in row 1.
ROW 1: (1) idle hanging low, bell silhouette as in concept. (2) a pivot viewed straight from front, near symmetric flared hems, center clasp. (3) standing anticipation crouch, foreshortened and spreading low left and right so that the hem is lifted.
ROW 2: Three consecutive frames of a fast run to the right, clothes sweeping back LEFT in three distinct flowing wave shapes. (4) streamlined, pulled to the left on a downward arc (5) speeding, wider with tips swept horizontally left (6) fastest airborne stride, long petals bending up to the left.
ROW 3: (7) leaping up, fabric pointing sharply diagonally down left. (8) falling, fabric fanning upwards, flaring wide to both sides like an open dark lily, with a black short center skirt. (9) landing impact, compressed body with a broad low sweep of cloth to the left, outer tails arcing above the hem. This is a clean sprite atlas, lovingly hand-drawn with luxurious readable gold ornament on the hems, maintain stable collar width for each drawing, balanced use of canvas, no text whatsoever.
```

</details>

### [Hems.png](../../Game/Assets/SideScroll/Porch/Art/Footfalls/Hems.png) · 短披风内侧的四种衣褶

参考文件为 Mantles.png。采用透明背景。

<details>
<summary>原始提示词</summary>

```text
Create a square transparent sprite sheet as a production art asset for this same watercolor game. Exactly FOUR disjoint isolated drawings, two columns by two rows with generous empty transparent gutters that never touch. The subject is ONLY the unadorned long DARK UNDERSIDE of the character’s cloak, an opaque floor-length pleated bell of smoke-black cloth. This is the seamless under-layer that sits BEHIND the ornate cloak in reference 1. Palette and brushwork must precisely match that reference. Deep charcoal, ink-black scalloped shadows, a subtle warm ocher reflected edge of light tracing each ragged hem, a few tiny dusty-gold thread flecks at the lower outer sides. Do not draw the outer cape, collar, clasp or hood. Imagine a solid, simple, nearly conical shape which hides the entire wearer from shoulders to the ground, with broad glossy curved pleats thinning into soft asymmetrical leaf shaped tips at the bottom. A SINGLE continuous mass of fabric from its narrow rounded summit down to its wide heavy hem with NO openings, no splits. Height about 1.35 times width. Lowest part of hem near lower center, several curved sweeping wisps adjacent but slightly higher. EACH is a coherent closed silhouette, richly shaded and just as finished as the reference. Top left: still relaxed vertical drape fanning out softly at the bottom. Top right: wider, compressed drape billowing outward just above ground as if landing. Bottom left: moving right, a tall robe with weight on the right half, edges streaming back toward left, hem curling upward on left. Bottom right: both edges lift out at sides and cloth swells like a round flower bell in the wind, weight in a central point. No person, no face, NO separate panels of clothing, NO separate ribbons, NO neck, NO body parts, NO jewelry, NO limbs, NO feet, NO boots, NO legs. No shadows on ground. No background at all, no labels, no frame. Each object 100 percent inside its own square with comfortable breathing space to the boundary on all sides. Transparent PNG.
```

</details>

### [Gait.png](../../Game/Assets/SideScroll/Porch/Art/Footfalls/Gait.png) · 鞋尖与小腿的切片

参考文件为 主角人设图.png。采用透明背景。

<details>
<summary>原始提示词</summary>

```text
A single production game asset PNG with real transparency, a SPRITE KIT of SEPARATE small costume components, hand-painted to fit the mysterious tiny hooded spirit keeper of the reference picture. The keeper has a leg made of very narrow soot-black fabric below its cloak and very small slim dark shoes. We need ONLY 4 ISOLATED DARK FABRIC AND SHOE ASSETS, arranged as a neat 2 x 2 grid with equal cells in a square. DO NOT draw the character, no heads, no torso, no skin or bare body parts. Never connect the pieces. No labels and no text, no floor shadows. Four sprites, centered in each cell with wide transparent gutters, real alpha background. Perfectly flat 2D side view for animation in a side scroller, absolutely no perspective or camera tilt, art in traditional refined watercolor, subtle gouache brushstrokes, antique bronze sunset edge glint on deep charcoal ink black with gentle cool gray graphite highlights. Elegantly minimal, perfectly readable in miniature, not complex armor.
TOP LEFT: A long thin nearly straight, matte dark graphite BLACK fabric upper-leg costume segment, vertical like a smooth narrow tapered sock gently rounded at BOTH ends. No shoe. No knee join visible. Closed rounded ends for overlap when rigged. Ratio about 3.2 times as tall as its width, soft shading.
TOP RIGHT: A thin slightly tapered vertical matte dark BLACK calf gaiter, rounded closed ends, narrow at bottom, the 2D lower-leg segment only, same length as first. A couple delicate fabric fold lines at the narrow ankle, otherwise sleek and simple. NO foot.
BOTTOM LEFT: ONE small charcoal BLACK soft low ankle shoe pointing RIGHT in exact profile, rounded heel at left, a very short boot shaft curving down into a slim tapering gently turned up toe pointing right. Almost flat paper-thin sole, HORIZONTAL, a very delicate ochre bronze rim along the top of the toe and a single tiny gold stitched tick near the ankle. Has important flat horizontal bottom edge for touching the ground. Dark silhouette.
BOTTOM RIGHT: The same SINGLE black low ankle shoe seen straight from the front, head-on towards the viewer, narrow with rounded toe and perfectly flat sole.
Boots fit the slim sock. Keep shoes PLAIN without buckles, laces or heels. Make all FOUR separate drawings large within their respective square cells, no overlapping or any extra elements, transparent space surrounding each.
```

</details>

### [Sunwood.png](../../Game/Assets/SideScroll/Porch/Art/Footfalls/Sunwood.png) · 银杏林远景

参考文件为 A_Painted.png、Valley.png。采用不透明背景。

<details>
<summary>原始提示词</summary>

```text
Make a new widescreen 16:9 full bleed background painting for the 2D side-view platform game Hourmorrow with the exact luminous hand-painted watercolor and fine warm ink on pressed paper technique from the art references. Reference 1 shows the finished style with a character and platforms. Reference 2 is the previous distant background layer. Produce ONLY a new distant background plate. It is an airy sun-dappled golden ginkgo forest of time, enchantingly beautiful, inviting and emotionally rich like an exquisite illustrated fairytale artbook. An ancient mossy forest carved into a majestic chasm. Giant pale jade and cream tree trunks rise from pastel mist, upper parts crowned with breathtaking golden yellow and yellow-green canopy, a few pale orange leaves. Sunbeams enter diagonally from upper middle left through translucent foliage. Far back about one third from left, a partly crumbled elegant pale stone arch with a single recognizable, incomplete crescent-shaped old clock with one slim gold hand and a few subtle ticks, overgrown and embraced by graceful tree roots. Very small and soft in the distance. Several delicate waterfalls of silver light, hanging wisps of moss and slender winding vines, layers of tree silhouettes dissolving into fog. Concentrate detail, canopy and imposing tree trunks in upper third and lateral margins. IMPORTANT gameplay negative space: keep the entire central horizontal band spacious, BRIGHT misty pale seafoam and ivory, LOW contrast, diffused brightness, especially middle and bottom half where our hero and platforms will be composited. Leave a deep airy blue-green abyss filled with fog and treetops fading far down below. Brushwork and textured translucent pigment washes visible, warm gold accents, restrained sage, turquoise mist, warm sunlight cream. A pure background illustration only, no foreground or ground, no playable surfaces, no big platforms, no chains, no people or characters, no UI, no text, no frame or border. No 3D, no heavy black outlines. Wide cinematic landscape, 16:9.
```

</details>

### [Moonworks.png](../../Game/Assets/SideScroll/Porch/Art/Footfalls/Moonworks.png) · 幽暗钟塔远景

参考文件为 A_Painted.png、Sunwood.png。采用不透明背景。

<details>
<summary>原始提示词</summary>

```text
Paint one new landscape, an in-game full bleed environmental BACKGROUND plate for the same 2D storybook platformer, wide landscape 16:9. The attached references guide fine watercolor style and technique only. Imagine stepping deep INSIDE the overgrown midnight clocktower opposite this forest. Exquisite ink drawn stonework, muted ultramarine and indigo washes on cold-pressed paper, flecks of tarnished brass and sparse fireflies. Deep, quiet, cool, wistful, glorious. Looking ACROSS a vast hollow shaft through receding blue Gothic bays and distant carved stone rib arches. Main focal point up high near 48 percent width at 22 percent height is a luminous, fully circular openwork old bronze astronomical clock window, pale moonlight through lace-thin antique hands and broken concentric radial bars, chipped gold, no numbers at all, partly broken away. Cool diffused shafts of pale blue light paint the atmosphere beneath. Massive unfinished iron gears, old hanging fine chains, a few dying vines and a hint of brass pendulums hug the extreme edges. The outer corners are dark navy. Make the middle and lower central TWO THIRDS spacious, atmospheric and low-contrast slate blue fog falling away into a bottomless abyss for perfect dark character silhouette readability. Strong lateral view. Keep it a background at a distance, NOT a level layout. Do NOT include any figure, playable platform, floor, bottom border, nearby branches, foreground clutter, words, text, letters, numbers, boxes or interface. No water, no daytime. Entirely hand-painted watercolor and drybrush illustration with ink and granulated pigment like the reference, not photorealistic, never 3D or pixel art.
```

</details>

### [Cloister.png](../../Game/Assets/SideScroll/Porch/Art/Footfalls/Cloister.png) · 钟塔台面和石拱

参考文件为 Viaduct.png、Moonworks.png。采用透明背景。

<details>
<summary>原始提示词</summary>

```text
A single isolated horizontal BRIDGE sprite for a hand-painted 2D platform game. TRANSPARENT PNG, landscape 3:2 ratio. Redesign the bridge in reference 1 for the midnight moon clocktower in reference 2, preserving the useful outer shape and truly transparent openings. Entirely orthographic architectural elevation, pure straight side view, no perspective or visible top surface. It should almost fill the canvas from x=0 to 99 percent width. A clean straight level horizontal TOP EDGE, at around 12 percent of the image height. Leave completely empty transparent air above. Elegant thin line of brightly moonlit champagne gold runs horizontally over the flat top stones and spans the entire width, sharp edged and distinct in the dark. Below that gold strip, the deep midnight-blue and indigo sandstone is inky and much darker. Chiselled squared masonry, a delicate band of fine antique gilt celestial filigree, four small brass sunburst keystones, subtle creeping vines of bronze and dull blue trailing DOWN, hairline fractures with flecks of pale mineral. Three huge elegant slender Gothic pointed ARCHES, with very dark blue inset mouldings edged in cold slate and thin golden arches; an airy cathedral design. All the spaces THROUGH arches are perfectly transparent, no background. Their tall slim and beautifully fluted stone columns continue straight down and are cut off by bottom of image just like reference 1. Outside right end is a flat vertical cliff edge like a drop-off. No protrusions above the top line, no plants growing on top, no railings, no walls above. No characters, no labels, no text or numbers, no floor or environment behind it, no clocks or floating particles. Exquisitely drawn by hand in pen and ink with soft granulating dark blue watercolour and tiny worn brush strokes of gold leaf, matching references. Fantasy book illustration. Detailed but very readable at small scale.
```

</details>

### [Escapement.png](../../Game/Assets/SideScroll/Porch/Art/Footfalls/Escapement.png) · 齿轮、灯与前景铁艺

参考文件为 Moonworks.png、Cloister.png。采用透明背景。

<details>
<summary>原始提示词</summary>

```text
Create a transparent sprite atlas, square image. FOUR meticulously hand-painted, individually isolated, fully contained fantasy clockwork illustrations, in a 2 x 2 invisible grid, a gap of clear transparent pixels between each ornament. References are style and palette. Blue-black iron, dull gold and touches of moonlit silver, hand-inked watercolor on textured paper. Same clockmaker's ruined cathedral. Each item centered with padding in one quadrant.
UPPER LEFT: one round complete large antique GEAR, roughly twenty square teeth, mysterious indigo-black iron with pale worn brass filigree, five curved wheel spokes, gold screw in center. Huge clear negative spaces through the spokes. Straight frontal, perfectly round on the page. No clock hands.
UPPER RIGHT: one hanging beautiful antique GOTHIC PENDANT LANTERN on a chain hanging straight down, a delicate golden flame encased in clear amber round glass inside a pierced deep indigo spire frame topped by tiny wings, a tiny dangling diamond at the bottom. No external glow. A long chain takes up the top third of the object.
LOWER LEFT: a solid dark blue-black silhouette of a decorative wrought iron corner bracket with intricate tiny gilt edge, like a quarter circle of lacy carved metalwork. Angular right angle at BOTTOM LEFT, two straight wide rails run up the left side and across the bottom, and between them a graceful concave diagonal of scrolling tendrils, crescents and tiny curling bronze leaves. An airy lace silhouette with transparent spaces between.
LOWER RIGHT: a small graceful cluster of luminous ivory bellflowers like white lilies of the valley drooping from tall arching golden stems with many clumps of deep navy leaves at their base, a few flecks of dew. No soil or pot, a ground plant in the garden.
Each quadrant should have generous empty margins on all sides. Ornate storybook thin ink lines, chipped gold leaf, cold dark indigo pigment and granulated watercolor highlights. Solid and readable. No ground shadows, no scenery behind them, no visible lines between quadrants, no text, numbers or border. No human or figure. Transparent background.
```

</details>

### [Cobalt.png](../../Game/Assets/SideScroll/Porch/Art/Studies/Cobalt.png) · 钴蓝残像

参考文件为 Reference-Blue.jpg。采用不透明背景。

<details>
<summary>原始提示词</summary>

```text
Make a totally new panoramic 16:9 scene for Hourmorrow. Draw on the ATTACHED COLLAGE'S VERY DISTINCT VISUAL LANGUAGE, textures, cobalt blue, air of disintegration, silver, torn xerox black, bone-white and tiny gold. Adapt the mood into a surreal true NIGHT side-scrolling landscape. Absolutely unconventional new dreamlike landscape, not fantasy concept art, not a photograph. A HORIZONTAL experimental cut-paper photomontage that could be hung in a graphic art gallery, with expressive textured empty space.
Across the abyss, two gigantic HALF BURIED AND BROKEN STONE HANDS in flowing carved draped cuffs, like the remnants of a vanished goddess of time. One hand in profile reaches slowly diagonally up from the left third, the other open palm floats on the right descending from the upper edge. Around the left hand a BROKEN GILDED OVAL HALO, like a moon ring seen at an angle, shedding tiny pieces of gold. Use black and white halftone antique marble engraving on one side, high-contrast exposed white photographic negative linework on the other, with angular cavities where the hands are crumbling into little vertical city blocks, cobalt rectangular glitch, a thin vertical register line. The TWO HANDS DO NOT TOUCH. A beautiful four-point lavender white diamond shaped distant star like the reference between their fingertips at about 40 percent height, surrounded by empty deep electric ultramarine. Ghost silhouettes of stark apartment towers IN BLACK AND WHITE screenprinted halftone in the far corners. Twisting white negative tree branches only on the far left. Dirty risograph blue clouds in the bottom corners. A fine arc of graphite curves from one hand over the void. Fragile, odd, suspended. Let the photocopy grain, tearing and cutout edges show! Tiny sporadic tarnished gold flashes like foil. Dominant field is deep rich KLEIN BLUE fading into INK BLACK at the bottom, violet patches. Very dark and graphic. Avoid any even scatter of noise.
Keep a huge calm horizontal belt of midnight cobalt grain in the lower middle 40 percent of the image to place the character later. Neither a bottom ground surface nor playable foreground. No full figure or face, just the fragments of monumental sculpture. No captions, type, symbols, numbers, cursor or visible mouse arrow, no screen border, no panels or interface. No gradients of sunset, no warm sky, no smooth painted style. Full bleed 16:9 wide picture.
```

</details>

### [Lattice.png](../../Game/Assets/SideScroll/Porch/Art/Studies/Lattice.png) · 折叠回廊

参考文件为 Signal.png。采用不透明背景。

<details>
<summary>原始提示词</summary>

```text
Invent a totally different graphic world. A 16:9 experimental abstract environment for a 2D game, 'A CITY BUILT FROM A SINGLE SYLLABLE.' NOT naturalistic buildings. Explore structuralism and visual composition by CHANGING RELATIONSHIPS BETWEEN REPEATED MODULAR FORMS. A masterwork of paper model photography translated to an exquisite flat cut paper screenprint with hairline edges. Strict modular isometric rhythm. Repeat JUST ONE SHAPE, an open hollow squared U-shape arch in exquisite pale mint, lilac, shell-pink and dark mulberry. Multiply it, link it, stack into dense huge architectural labyrinths hanging upside down from the dark purple sky in upper right, invert it, cut away negative cubes and receding voids. An enormous broken ring assembled out of these separate identical open mint modules around a tiny orange disc in the upper left at x31%, y30%, missing a few pieces which slowly float up. Irregular cascades of many individual parts connecting both clusters. Carefully control scale rhythm, heavy masses and negative spaces, very crisp instantly readable boundaries, tactile shadows, broken paper grain and slightly offset coral accents. One precise coral orange thread like the path of time weaves its way in and out of the repeating structure. Quiet night-dream logic. Huge graphic field of subtle dark plum purple in the center and lower two fifths, absolutely empty space for action, except tiny sparse golden points. The viewer is separated from all these floating structures by a chasm, they are NOT walkable. NO giant diagonal wedges, no clock hand, no gears, no tower skyline, no sculpture, no people, no ground, no player, no typography, numbers, border, labels or UI. Do not use the reference for palette, objects or style. Use only the idea of purposeful negative space and a broken circular focus above a dark, tranquil lower gap. Full bleed panoramic illustration, bold graphic design with an original strong silhouette.
```

</details>

### [Signal.png](../../Game/Assets/SideScroll/Porch/Art/Studies/Signal.png) · 红色刻度

参考文件为 Cobalt.png。采用不透明背景。

<details>
<summary>原始提示词</summary>

```text
An absolutely graphic CONSTRUCTIVIST play of composition. Reinvent the artwork into an entirely abstract flat geometric midnight field. A wide landscape 16:9 two-dimensional experimental poster for a clock fable, as a theatrical backdrop ONLY. Refer to the attached artwork ONLY for screen-printed, dislocated edges, texture and framing; replace ALL its subjects and palette. Strict screenprint of exactly four inks: DARK BLACK PAPER, punchy poppy-red, old parchment, a cool gunmetal grey. A stark bold night with a very small cream moon suspended in the upper right. In the upper left quadrant a huge incomplete finely segmented cream circle broken into nested disks and a slice of a clock made of precise mathematical sectors and eroded, torn paper. A powerful long narrow red directional wedge and a needle cut at 22 degrees diagonally up through its off-centre axis across the upper half of the composition. Friction between the circle, wedge, spare parallel stripes, fragments of rhythmically shifting scales, torn halftone scraps, staggered sequences of thin lines, a bent grid retreating into blackness. At extreme right an abstract black and white halftone silhouette of an impossible cantilevered radio scaffold grows. Think elegant mid-century experimental stage set collage, heavily graphic and designed by a master of printed modernism, spare and radical, not painterly at all. Legendary graphic design without letterforms. NO architecture in perspective, no pictorial landscape, NO face, hands or human being, no sculpture, no sun rays, no political material, no logo, and no city skyline. Absolutely NO text, letters, digits or writing, no borders. The bottom 45% is a nonreflective vast quiet coal black negative space, dark print grain, some tiny broken strips of red or paper in the very corners only. No playable platforms, no ground, no UI. Full bleed panorama.
```

</details>

### [Bastion.png](../../Game/Assets/SideScroll/Porch/Art/Studies/Bastion.png) · 月隙水坝

参考文件为 Nocturne.png。采用不透明背景。

<details>
<summary>原始提示词</summary>

```text
A vast SILENT BRUTALIST world at true midnight. New 16:9 hand painted environmental panorama for a dark 2D platformer, across a chasm. The reference ONLY gives the panoramic placement of a focal point on the upper left and empty mist filling the lower third. Invent an entirely different, abstract place. Pure international béton brut. Blackened brutalist concrete, huge interlocking massive rectilinear slabs, cantilevered impossible megastructures, chiseled geometric voids and narrow vertical seams. No historical or decorative features. A single colossal perfect circular opening punched through a towering monolithic slab near 34 percent width, 30 percent height, frames a crisp small white full MOON, minimal twelve subtle notches on the inner rim suggest a clock, one lone thin hand tilted down. An immense blade of pale lunar light cuts diagonally through this architectural aperture and picks out a rain curtain and cool stratified fog. A waterfall silently pours from a strong monolith at upper right into the gulf. A few tiny warm sodium orange square windows and a razor-thin orange slit of light across the right tower. Aerials and a few black cables sagging high across the overcast starless sky. Board formed concrete, granular surface, form tie holes, dark stains, erosion channels, moss and damp glints. Majestic, haunting, hypnotic, monastic sublime. Unexpected scale. Palette limited to ink charcoal, soft silver, desaturated midnight petroleum and one sodium orange accent. Screenprint grain combined with detailed analog architectural graphite and deep gouache painting. Like an art book illustration, not a CGI render. Distinct strong composition. The lower central third is EMPTY foggy blue-grey abyss continuing out the bottom, quiet for play; the architecture is all on the far side of the chasm. No foreground items or playable ground, no balconies or walkable platforms, no UI, no text or digits, no figure, no mosaics, no gearwheels, no rockets, no historical symbols or emblems, no decoration. Entire frame filled, no border.
```

</details>

### [Apogee.png](../../Game/Assets/SideScroll/Porch/Art/Studies/Apogee.png) · 星港夜航

参考文件为 Sputnik.png。采用不透明背景。

<details>
<summary>原始提示词</summary>

```text
Repaint this retrofuturist Venus spaceport as a full NIGHTTIME scene, like a 1959 zero-gravity lounge album painted in gouache. Preserve the composition, shapes, the shining chrome rocket and ringed clock in the sky, a full bleed landscape 16:9. Absolutely DARK ultramarine and inky purple interplanetary sky peppered with thousands of pinprick stars. The great muted violet Saturn behind the floating atomic clock on left is picked out by an electric turquoise curved lunar edge, delicate brass orbits and the tips of the hands twinkle like bright champagne stars. At right, glowing mint illuminated space-age saucer terminal, warm lemon lit oval windows with vermilion neon trim. A small streamlined silver monorail train trailing tiny pink lights, elegantly swooping shimmery rails; the fabulous cigar-shaped silver moon rocket reflects the cold light. Soft accents of saturated magenta and aqua. In the lower half, a deep and dark calm purple sea of night clouds softly edge-lit by cyan and indigo uplight from below, the suggestion of a distant city just peeking through it with strings of golden futuristic windows. Lower portion is deep violet and quiet for play, no sun or orange horizon, no beige sky or pink day. Fabulous mid-century analog print grain and lush brush detail, jewel like. Only the distant two-dimensional sky painting. NO foreground elements, no near buildings, no characters or people, no ground edge, no platforms or chains. No text, no numerals, no names or labels, borderless.
```

</details>

### [Cetacea.png](../../Game/Assets/SideScroll/Porch/Art/Studies/Cetacea.png) · 鲸落星潮

参考文件为 Sunwood.png。采用不透明背景。

<details>
<summary>原始提示词</summary>

```text
Create a beautiful new fantasy nocturne for the same side-scrolling watercolor game, 16:9 wide hand-painted panoramic sky. Preserve ONLY the reference's masterful painted textures and the negative space through the lower middle. No buildings whatsoever. A magical night at a shore where the tide flows upwards into a sky ocean. Deep velvet Prussian blue at the top, whisper of amethyst and peacock teal down below. The dark silhouette of a single graceful colossal humpback whale is swimming subtly up and to the left in the UPPER THIRD of the starlit sky, from near 82% to 44% horizontal width. Beautiful natural proportions, a single immense split tail clearly visible curling upward, its back like the Milky Way, scattered tiny constellation lights, trailing long filaments of bioluminescence like luminous plankton and a few very small fish twisting in the air. In the upper left third, a large fine silver crescent moon is nested in an incomplete, fragmented astronomical ring of floating mother-of-pearl flecks, a few angular thin golden markers like a broken celestial tide clock. A few fine vertical rain curtains like falling stars. Along the extreme left and right edges, organic silhouettes of weathered sea stacks and arching black pine trees, a few tiny warm fireflies. The ocean horizon is far down; sparse still glints of the moon reflected in deep indigo water below rippling bands of turquoise-blue luminous night sea mist. Mysterious, gentle, quiet, an intensely moving dream of freedom. Japanese ink washes, glowing delicate hand gouache marks, silver foil on navy pigment, rich cold-pressed paper, traditional fantasy book illustration with a strong silhouette. Keep the central portion from 45% height downward gentle deep blue with subtle moonlight in dark atmospheric mist to leave ample room for play. Truly night, not dusk or sunrise. Full frame horizontal game background only. No daylight, no large silver patches in lower center, no ground edge, no close-up objects, no platform, no people, no player hero, no architecture, no metal machinery, no graphic design layout, no text, letters, numbers, labels or border, never 3D or photographic.
```

</details>

### [Nocturne.png](../../Game/Assets/SideScroll/Porch/Art/Studies/Nocturne.png) · 黑日观测站

参考文件为 Meridian.png。采用不透明背景。

<details>
<summary>原始提示词</summary>

```text
Paint the EXACT SAME scene as the reference at the DEEPEST HOUR OF NIGHT, 2:17am. A new night illustration, preserve the framing, scale and all silhouettes. Wide 16:9. Real darkness, deep petrol-black star filled sky with atmospheric clusters of tiny ivory stars and a fine copper meteor trail. No sunlight. An immense ECLIPSED BLACK MOON now absorbs all light inside the broken astronomical ring. A razor-thin vermilion solar corona and small intense red-orange radial marker lights trace its edges. A length of the brass needle is gold-hot. Large calm silhouettes of very dark teal board-formed concrete arrayed in depth. Almost all lights are off except for a select constellation of delicately bright amber windows in the flying saucer observation deck and a few thin red antenna beacons. Narrow cyan searchlight cones grazing the facade at the far right illuminate the beautiful blue, dark jade and bronze ceramic mosaic of the female astronomer in angular profile and the single glowing gold star hovering above her hand. Carefully rendered blue black tiles in the night. The bottomless chasm and gameplay area in the lower half of frame are cool, completely midnight navy. A faint layer of silvery petrol-blue nocturnal haze drifts between the towers at the lower third, leaving that area atmospheric, fairly even and quiet for a dark silhouette with a rimlight. Almost no scenery detail in that zone. A very few tiny copper fireflies. Half lost, half illuminated. A majestic mood of solitude and awe, a painterly screen printed vintage nighttime poster made of gouache, ink and fine paper. Dramatic and readable low-key lighting. High craftsmanship. No writing, no numbers, no frames, no physically present people, no UI, no playable platforms, no foreground ground, no near objects. Compose as a panoramic video game background, full bleed.
```

</details>

### [Meridian.png](../../Game/Assets/SideScroll/Porch/Art/Studies/Meridian.png) · 日蚀总台

参考文件为 Sunwood.png、Moonworks.png。采用不透明背景。

<details>
<summary>原始提示词</summary>

```text
Design the lost solar observatory of Hourmorrow. A STUNNING new 16:9 landscape BACKGROUND PLATE ONLY for an original 2D side-scrolling fantasy platformer. Use the two references only to understand level scale and the atmospheric breathing space for play. Reinvent everything else boldly as a coherent fusion of Soviet-era monumental mosaics, brutalist architecture, 1960s retrofuturism and Constructivist composition. A lithographic gouache mural, NOT a photo. Glorious honey cream sunlit haze, dusty jade, vermilion, warm smoke-grey concrete, midnight Prussian blue shadows and tiny glints of copper.
A colossal rust-red incomplete astronomical CLOCK HALO holding a radiant eclipsed ivory sun is suspended at 39 percent width and 31 percent height. A few delicate brass star-orbit hoops and one long needle cutting diagonally across it like a sundial. Brutalist board-marked concrete towers support it with dizzying vertical drops, cantilevered circular control rooms like optimistic space-age saucers. Off to the far right: a broad monumental slab facade with a dazzling handmade many-colored tessera mosaic of a monumental stylized astronomer in profile raising her palm toward a star and mathematical orbits, in teal, ocher and orange. To the left: a sleek retrofuturist spire with a vermilion fin, long red diagonal painted stripe. Make only the architecture and mural express these motifs. Exquisite small windows, ceramic tiles, formwork seams, tiny aerials and birds establish overwhelming scale. The hour has frozen, distant terraces and mountains disappear into diffuse amber fog in a bottomless valley. A profound and inviting, melancholy utopian dream. Powerful original silhouette and artistic clarity. Mix bold graphic shapes with tactility of mid-century, slightly misregistered silk screen print, warm dry brushed cut paper, no plastic smooth 3D rendering.
IMPORTANT: the entire city is in the distance across a broad chasm. Keep the central and lower-middle gameplay area across the full width very LIGHT and low contrast, hazy atmospheric depth. No nearby buildings or plants in front, no ground, no horizontal playable platforms, no foreground railings, no obstacles. No physical person, hero or character. NO readable text, slogans, letters, numbers, symbols of political parties, flag, logos, watermarks, title, borders, UI, or layout panels. Full bleed environmental panorama extending all the way to every edge.
```

</details>

### [Sputnik.png](../../Game/Assets/SideScroll/Porch/Art/Studies/Sputnik.png) · 云端车站

参考文件为 Meridian.png。采用不透明背景。

<details>
<summary>原始提示词</summary>

```text
A new 16:9 panoramic environmental background, a scenic painting in the same video game series as the reference. Keep only the framing of the previous work: a great broken circular chronometer in the upper left third, one architectural focal point at upper right, a distant city far across a bottomless sky gulf, the lower-middle 45% a wide and open layer of softly glowing mist. REPLACE its entire visual language and palette. This image celebrates pure Space Age RETROFUTURISM as imagined by an optimistic illustrator of 1958. An alluring, genuinely weird space-port in the sky on Venus at dusk. Teal and turquoise atmosphere turning into coral pink, apricot and soft lemon cloud banks. Huge pale Saturn behind a hovering incomplete clock of thin polished elliptical orbit hoops and a needle with a tiny star at its tip, a delicate radial array of lights like minute marks, around x35%, y28%. One very large pearly streamlined rocket with ruby-red fins, a checker band of oval portholes and shining brushed aluminium points up at the RIGHT at 75% of width. A sinuous ribbon of suspended monorail winding elegantly back toward the horizon, just one tiny pearl train, an elevated saucer terminal with deep glazed aquamarine windows and sweeping white supports like a boomerang. Curvilinear chrome, atomic-age sparkle shapes, finely detailed honey lights, two tiny silver dancing satellites and an enormous sense of altitude. Luscious mid-century gouache travel-poster illustration with charming airbrush gradients, dry grainy brushwork, a trace of slightly faded printed paper, silhouette shapes highly legible and powerful. No harsh concrete or red diagonals or stone gears or arches or mosaics. No human figure or character anywhere, NO numerals, NO writing, logos, borders, frames or interface. Everything is beyond a deep space of air, nothing in front. No ground or water, no playable platforms, no nearby buildings, keep the lower half low in contrast and wonderfully atmospheric. Full bleed edge to edge, flat 2D illustration.
```

</details>

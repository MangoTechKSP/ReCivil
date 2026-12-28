# ReCity 1.2.3 · Sol 地球城市景观

[下载 Release](https://github.com/MangoTechKSP/ReCity/releases/latest) · [全部地标](https://github.com/MangoTechKSP/ReCity/blob/main/Checks/landmarks.csv) · [上海和迪拜的建模参考](docs/towers.md) · [报告问题](https://github.com/MangoTechKSP/ReCity/issues)

![迪拜哈利法塔 · Unity 编辑器日景](https://raw.githubusercontent.com/MangoTechKSP/ReCity/main/Checks/Burj-day.png)

## Installation

ReCity brings real-world cities to full-scale **Sol Earth** in KSP 1.12.5 on Windows x64 with Direct3D 11. The atlas includes **734 offline map tiles**, **172 custom landmarks**, nine waterfalls, moving road traffic and local vegetation. The historic Twin Towers are off by default. Collapsing floors emit smoke at fracture points, with a second dust cloud when debris first reaches the ground. Preview images use Unity editor lighting and simplified terrain. Actual KSP views will differ.

1. Start with a working [Sol Real installation](https://github.com/RSS-Reborn/Sol-Configs/wiki) including [Sol-Configs](https://github.com/RSS-Reborn/Sol-Configs), terrain, textures, Kopernicus, Parallax Continued 1.0.3+ and Harmony 2. Stock Kerbin, plain RSS and rescaled Sol are unsupported.
2. Install [ReAtmo](https://github.com/MangoTechKSP/ReAtmo/releases) and its prerequisites. **Do not run EVE or Scatterer with ReAtmo.** The default Sol-Core metapackage pulls them in through Sol-Visuals. Use a separate Sol profile with the correct terrain and without those two renderers. The submitted CKAN metadata requires Sol-Configs from the RSS-Reborn index. Its current dependency chain conflicts with ReAtmo. Use the ZIP with an existing compatible installation until that is resolved.
3. Close KSP. Extract the release ZIP into the game folder, merging `GameData`. Keep the optional Windows photo helper `ReCityPhoto` beside `GameData`. The GitHub source archives do not include compiled binaries.
4. In flight, use the right-hand skyline icon or **Alt+Y**. City streaming starts enabled. Requests to OpenFreeMap and the imagery providers listed below reveal approximate in-game coordinates. Disable streaming to work offline. After five consecutive failures, ReCity retries one download every 30 seconds. Successful recovery reopens streaming. Turning off **Allow streaming** cancels all retries. Photo search runs locally. The cache defaults to 8192 MiB. Set 0 for unlimited storage.
5. Under **City → Building range**, use the slider from 500 m to 25 km in 250 m steps, or type a distance such as `1201`, `8000m` or `12.5 km` and press Enter or **Apply**. Typed values are saved to the nearest metre. **Default range** restores the original 3×3 neighborhood. The selected distance is measured horizontally from the camera or ReCam target to the nearest tile edge. Nearby buildings stay loaded when you pan. At long ranges the visible skyline loads in batches. Detailed surfaces, traffic and planting load as you approach.
6. Disable overlapping scenery from OSMRoads or static packs. ReCam is optional. Read [ReAtmo compatibility notes](https://github.com/MangoTechKSP/ReAtmo#compatibility) before combining weather or visual mods.
7. Open **Alt+Y → Position** or use the pin on the ReCam 1.0.5 flight bar. Choosing one of the 2,025 offline destinations fills in the coordinates. Set height above terrain or water and confirm before moving. The transfer resets surface velocity. Leave clearance over tall buildings. Only the **Online search** button sends the search text to [Photon](https://github.com/komoot/photon#photon). This optional service needs no key and may rate-limit requests.

## 1.2.3 · 行人、交通碰撞和 BDArmory 建筑损伤

- 在 **Alt+Y → 城市** 打开道路和动态交通，靠近地面道路可看到行人。**行人** 可单独关闭。载具和飞散的部件能把行人、汽车、自行车撞倒。行人有步态和倒地动作，骑手随自行车一起翻倒。倒地对象会短暂停留，然后自动回收。行人只在视点附近活动，全场最多绘制 48 人，至多 8 个实例化批次。
- 安装 BDArmory Plus 后，打开 **建筑受撞破坏 → BDArmory 建筑伤害**。联动默认开启，面板显示最近命中的建筑剩余耐久。普通建筑和地标都能承受弹体、火箭、常规直射激光与爆炸伤害。按建筑面积和高度计算耐久，连射累积损伤，达到阈值后出现局部破损或坍塌。爆炸按 BDA 给出的范围和到建筑表面的距离衰减。彩弹模式、纯视觉爆炸、零建筑伤害倍率不会扣耐久。
- 耐久和残骸在本次飞行内保留。**修复全部** 可清除损伤并重置路面碰撞。为控制开销，同一飞行最多记录 512 栋受损建筑，密集命中合并刷新。ReCity 使用独立的建筑耐久，不创建 KSP 部件，不改变 BDA 弹道或原有部件受伤规则。弹体可以继续飞行，建筑不提供实体掩护。没有安装 BDA 仍可使用交通碰撞和载具撞楼损毁。
- **English** • Enable roads and **Traffic** under **Alt+Y → City**. Vessel parts can knock down pedestrians, bicycles and cars. The optional **BDArmory building damage** switch appears when a supported adapter connects and building destruction is enabled. It tracks building HP per flight. Standard direct beams, bullet and rocket paths and blast events are observed without altering BDA physics. Buildings do not stop shots. Use the repair button to clear damage.

## 1.2.2 · 北京地景

- 北京新增 19 个专属模型，共 24 处。天安门、端门、午门、故宫三大殿和内廷沿中轴线排布。国贸三期、银泰中心等补齐商务区天际线。水立方使用独立的气枕网格和夜间材质。
- 老城至奥林匹克公园新增 6 块离线地图，33 个北京地块可选用 CMAB 影像轮廓补楼。建筑高度为估算值。查看[地点、数据来源和精度说明](docs/beijing.md)。
- 在 **Alt+Y → 定位** 搜索“午门”“水立方”或“国贸三期”。定位按地面高度计算，在建筑中心测试时请预留高于屋顶的高度。
- Beijing now has 24 custom landmarks and a continuous offline approach from the old city to Olympic Green. Optional CMAB footprints fill gaps in the surrounding streets. Building heights and some courtyard details are approximate.

## 1.2.1 · 快速定位、ReCam 横条与 Mirage 夜光

- 打开快速定位后，ReCam 横条保持显示，图钉高亮。再点图钉收起面板，保留坐标和搜索内容。收起面板不会触发移动，也不会中止已确认的缓降。关闭后横条恢复自动隐藏。
- 快速定位改为在地球当前坐标系中一次放置原载具。远移时重新采样该机的地形碰撞位置，在多个物理帧核对实际位置，再显示“已到达”。搭配 Physics Range Extender 时，等待已有的地形对焦任务结束，移动期间暂缓新载具抢占焦点。
- Mirage 的[地表夜光遮罩](docs/mirage.md)从建筑外沿向外覆盖 500 米，500 至 530 米逐渐恢复。ReCity 的窗灯和路灯保持原样。

The ReCam strip stays visible while Position is open. Click the highlighted pin again to hide the panel without cancelling a confirmed descent. Quick Position now checks the original vessel against its Earth-relative destination after an origin shift. While settling, it prevents Physics Range Extender from switching to a newly loaded landed vessel. The optional Mirage night-light mask now reaches 500 m from each rendered building and fades out by 530 m.

移动异常时可查看 [KSP.log 定位记录说明](docs/places.md)。本版已通过模拟位移、公开版 ReCam 1.0.5 和 Unity 2019.4.18f1 的独立检查，仍需在 KSP 中实飞验证。建议移动前保存游戏。

## 1.2.0 · 快速定位和地标更新

![悉尼歌剧院 · Unity 编辑器预览](https://raw.githubusercontent.com/MangoTechKSP/ReCity/1.2.0/Checks/Opera-day.png)

**飞行中按 Alt+Y → 定位**，或在 ReCam 横条点击定位图钉。ReCity 负责搜索、输入与移动。只装 ReCity 也能直接定位。官方 ReCam 1.0.5 的横条在飞行中由 ReCity 临时替换原 AI 入口，退出场景恢复。支持定位接口的新版横条可直接调用同一面板。

1. 在地球外部飞行视角输入地名。试试“上海中心”“東京”或“NYC ESB”。城市右侧的数字可展开地标列表。离线库收录 854 个城市和聚居地、1,171 个地标，城市名称有 26 种语言。16 个重点都市圈各有 64 至 81 处地标目的地。独立建模的常规地标共 172 处。
2. 选择结果只填坐标。支持十进制度和度分秒互转。高度为离地或水面的米数，输入 1000 会出现在上方约一千米。展开“调整朝向”可改方位角与仰角。地标坐标可能落在建筑中心，建议先以高于屋顶的高度抵达。
3. 点击“移动到这里”，核对数值后再“确认移动”。移动使用 ReCity 的地球定位逻辑，抵达时会重置相对地表的速度。飞机需要重新取得空速。可选缓降，移动前建议存档。
4. 离线检索不联网。手动点击“在线搜索”才会把搜索词发给免密钥的 Photon 公共服务，可能限流。此操作独立于城市串流开关。见[地名数据、许可和检索说明](docs/places.md)。

[帝国大厦、五角大楼和悉尼歌剧院](docs/landmarks-120.md)更新了立面、屋顶、玻璃和远景模型。新增阿灵顿两个离线地块。减轻远处幕墙的摩尔纹，调整建筑底座与地标周边普通建筑的重叠。建筑范围可以精确输入 500 到 25,000 米。城市串流连续失败五次后每 30 秒试一次，取消“允许串流”会停止重试。

[坍塌烟尘](https://github.com/MangoTechKSP/ReCity/blob/1.2.0/Checks/Collapse-day.png)会跟随楼层失稳和碎片落地分阶段产生。[草地焦痕](https://github.com/MangoTechKSP/ReCity/blob/1.2.0/Checks/Scorch-day.png)在本次飞行中最多保留 64 处，随街区卸载释放网格。Mirage 地表夜光遮罩需要单独的[配套着色器](docs/mirage.md)。发布包不包含 ReCam 或 Mirage 文件。

## 1.1.1 · 纽约、上海与夜景

![金茂大厦 · 旧版、新版同机位和塔冠近景，Unity 编辑器预览](https://raw.githubusercontent.com/MangoTechKSP/ReCity/1.1.1/Checks/JinMao-review.jpg)

[帝国大厦](https://github.com/MangoTechKSP/ReCity/blob/1.1.1/Checks/ESB-east-day.png) · [克莱斯勒大厦塔冠](https://github.com/MangoTechKSP/ReCity/blob/1.1.1/Checks/Chrysler-crown-day.png) · [曼哈顿夜景](https://github.com/MangoTechKSP/ReCity/blob/1.1.1/Checks/WTC-night.png)

- **金茂大厦** 下段保持竖直，中高区两侧逐渐向内退让，观光层以上收进至外张金属翼板。新增折面玻璃、外挑护栏、检修架和尖顶球饰。见[立面与塔冠参考](docs/towers.md)。
- **纽约** 重建帝国大厦和克莱斯勒大厦，新增圣帕特里克大教堂、华盛顿广场拱门、纽约公共图书馆施瓦茨曼大楼、古根海姆博物馆、无线电城音乐厅、西 53 街 53 号、Vessel、谢德艺术中心、纽约时报大厦和布鲁克菲尔德广场冬季花园。见[帝国大厦](docs/empire-state.md)、[克莱斯勒大厦](docs/chrysler.md)、[历史与文化建筑](docs/ny-culture.md)和[当代建筑](docs/ny-modern.md)。
- **夜景** 普通楼宇以暖白与琥珀色为主，保留少量偏冷的办公照明和地标专属灯色。窗格、幕墙接缝和亮窗根据屏幕像素的覆盖范围合并，远处保留分区亮度，减少镜头平移时的摩尔纹。反射随灯光强度更新。
- **Mirage 联动** 搭配[兼容着色器](docs/mirage.md)时，楼体及外侧 500 米内关闭 Mirage 地表夜光，500 至 530 米平滑恢复。地图视图、停用城市、地块卸载和建筑完全损毁后，原有地表灯光恢复。远处未覆盖的片区仍由 Mirage 显示。

## 1.1.0 · 城市串流与场地编辑

Open **Alt+Y → Site editor** to pick a point, set a clearing radius and optionally add a level, collidable pad. Choose a built-in model or a local Y-up OBJ. Preview, save or undo the last change. Keep the original OBJ and MTL in place. Settings in `ReCityUser/sites.json` are shared by all saves in this KSP installation. This version also adds street lighting, regional wildlife, satellite roof detection, revised Shanghai and Dubai towers, and collision damage for regular buildings, landmarks and placed models. Building complexity and damage detail are separate settings and both start at the highest level. Destructible buildings register hits without applying collision forces to vessels. Turn off building destruction to opt into solid collisions. They affect nearby buildings around the active vessel up to 50 m/s.

1.1.0 新增 **19 处地标**，其中包括突尼斯杰姆斗兽场、杰内大清真寺、佩特拉卡兹尼神殿、吴哥窟、婆罗浮屠、马丘比丘、蒂卡尔美洲豹神庙和复活节岛的摩艾石像群。每处都有远近模型，可在地标页查询，也可在场地编辑器中选用。下列建模笔记列出了逐处参考照片和取舍。

[非洲、西亚与欧洲](docs/ancient.md) · [南亚、东南亚与东亚](docs/orient.md) · [美洲与大洋洲](docs/pacific.md)

| 杰姆斗兽场 | 吴哥窟 | 阿胡汤加里基 |
| --- | --- | --- |
| ![杰姆](https://raw.githubusercontent.com/MangoTechKSP/ReCity/main/Checks/ElJem-day.png) | ![吴哥](https://raw.githubusercontent.com/MangoTechKSP/ReCity/main/Checks/AngkorWat-day.png) | ![摩艾](https://raw.githubusercontent.com/MangoTechKSP/ReCity/main/Checks/Tongariki-day.png) |

罗马斗兽场依据[建筑尺寸与遗存说明](https://en.wikipedia.org/wiki/Colosseum#Physical_description)和[竞技场俯拍](https://sire-media-natgeo.techops.disn.io/ng_uk/movie-main/751666.640x640.jpg)更新椭圆轮廓、北侧残墙、拱券、放射状支撑和地下通道。看台缺损、色彩和局部高程为近似。

- **允许串流** 默认开启，在 **城市** 和 **离线缓存** 两页共用同一个开关。连续 5 次请求失败后，每隔 30 秒仅重试一次，成功后恢复正常加载。手动关闭会中止下载和重试，重新进入游戏仍保持关闭。读取本地缓存、主动取消请求都不会计为失败。
- **识图 → 卫星影像补楼** 在后台检测缺失屋顶，依赖上方的影像识别开关。美国、法国、西班牙和瑞士的部分地区使用正射影像，其他覆盖区使用 2021 年 Sentinel-2 合成影像。先显示已有街区，再按地图、水域和道路筛选候选。10 米影像通常只适合较大的屋顶。已有建筑密集的区域可能一栋也不补。轮廓与高度都是估计值。
- **路灯** 随道路生成，黄昏亮起。灯杆并入道路网格，照明写入路面顶点，每块最多 480 盏，无需为每盏灯增加实时光源。
- **城市 → 区域动物** 在奈良、伦敦里士满等地的适宜地表生成鹿，在东非、南非部分区域生成羚羊。动物会走动、停留，被高速撞击后会倒地死亡。默认近处最多绘制 24 只，性能优先模式最多 8 只。
- **地标修订** 调整上海中心的起始朝向与扭转，重做金茂大厦的菱形竖棱、塔冠和哈利法塔的三翼退台。[查看尺寸与参考](docs/towers.md)。

| 金茂大厦 | 上海中心 |
| --- | --- |
| ![金茂大厦](https://raw.githubusercontent.com/MangoTechKSP/ReCity/main/Checks/JinMao-day.png) | ![上海中心](https://raw.githubusercontent.com/MangoTechKSP/ReCity/main/Checks/Shanghai-day.png) |

## 在游戏中布置场地

1. 打开 **Alt+Y → 场地编辑**。新建场地，填写名称。可选载具位置、镜头目标、地标位置，或点击“点选地面”后在地表单击。按 Esc 取消选点。
2. 选择 0–800 米清场半径。0 保留周围景观。正半径会移除相交的 ReCity 楼体、道路和自动植被。勾选“整平地面”会按地形采样铺设带碰撞的水平平台和边坡。坡度过大时请缩小半径。原始 PQS 地形和其他模组的设施保持不变。
3. 可以仅清场，也可选内置地标、树木或导入 OBJ。建议按米建模，Y 轴向上，单个模型不超过 12 万顶点和 10 万三角面。同目录 MTL 支持基础颜色和透明度近似，不加载贴图或动画。保留模型源文件及其路径。
4. 调整旋转和缩放，点击“预览”，到场地附近检查。满意后保存。保存列表支持再次编辑、删除和单步撤销。`ReCityUser/sites.json` 位于游戏根目录，整套游戏实例共用，分享前注意其中包含本机文件路径。

## 1.0.0 · 建筑距离和地标

按 **Alt+Y → 城市 → 建筑渲染范围** 调整距离。默认沿用 3×3 图块，滑块范围 500 米至 25 公里，每档 250 米。也可以输入 `1201`、`8000m`、`12.5 km` 或 `25公里`，按回车或点“应用”，精确到米。超出范围时保留上次的数值。点击“默认范围”恢复 3×3 图块。

1.0.0 新增 **42 处地标**。迪拜哈利法塔按三翼截面与旋转退台重建，利雅得王国中心保留了顶部镂空和观景桥。还有北京央视总部、莲花寺、圣家堂、比萨斜塔、里约基督像、美国国会大厦、开罗塔等。近景和远景使用不同精度，坐标、朝向、立面与局部尺寸为飞行场景下的近似。

| 巴林世贸中心 | 利雅得王国中心 |
| --- | --- |
| ![巴林日景](https://raw.githubusercontent.com/MangoTechKSP/ReCity/main/Checks/Bahrain-day.png) | ![利雅得夜景](https://raw.githubusercontent.com/MangoTechKSP/ReCity/main/Checks/Kingdom-night.png) |
| ![圣家堂](https://raw.githubusercontent.com/MangoTechKSP/ReCity/main/Checks/Sagrada-day.png) | ![莲花寺](https://raw.githubusercontent.com/MangoTechKSP/ReCity/main/Checks/LotusTemple-day.png) |

以上图片为 Unity 编辑器预览。实际云层、反射、阴影和地形请在 KSP 中查看。

## 中文快速开始

面向 **KSP 1.12.5、Windows x64、Direct3D 11** 的飞行场景模组。进入 Sol 真实比例地球的低空外部视角，点击右侧原生应用工具栏的 **ReCity** 天际线图标，或按 **Alt+Y**。在窗口底部可以隐藏或重新显示工具栏按钮。地图、追踪站和航天中心总览不显示城市。仅打开地标列表不会移动载具。

## 语言

界面跟随 KSP 当前语言。点击面板右上角的语言名可切换简体中文、英语、繁体中文、日语、俄语、西班牙语、法语、德语、意大利语和巴西葡萄牙语。选择 KSP · Auto 可恢复自动识别。选项独立保存在 PlayerPrefs 中。语言表为 `PluginData/UI.tsv`、`Status.tsv` 和 `Names.tsv`。照片选择框使用本机系统控件，系统错误文字由操作系统提供。

## 安装和依赖模组

**先确认视觉模组兼容性。** [Sol-Core](https://github.com/RSS-Reborn/CKAN-meta/blob/main/configs/Sol/Sol-Core.toml) 要求 Parallax Continued ≥ 1.0.3，同时默认引入 [Sol-Visuals](https://github.com/RSS-Reborn/CKAN-meta/blob/main/configs/Sol/Sol-Visuals.toml)，其依赖的 EVE 与 Scatterer 均与 ReAtmo 冲突。请使用单独的游戏实例，手动准备可运行的 Real 地球地形和纹理，不要同时启用这两个渲染器。提交的 CKAN 清单将 [Sol-Configs](https://github.com/RSS-Reborn/CKAN-meta/blob/main/configs/Sol/Sol-Configs.toml) 和 ReAtmo 列为必需依赖。Sol-Configs 来自 RSS-Reborn 的第三方索引，当前会间接引入上述冲突。依赖关系解决前请在已有兼容环境上手动安装 ZIP。

退出 KSP，把压缩包内的 `GameData/ReCity` 放到游戏的 `GameData` 目录下。检查 `ReCity/Plugins/ReCity.dll` 和 `ReCity/PluginData/recity.bundle` 同时存在。如需离线照片搜索，同时将压缩包中的 `ReCityPhoto` 文件夹原样放在游戏根目录，与 `GameData` 同级。请勿将其运行库放入 `GameData`。

| 分类 | 模组或环境 | 用途及缺失时的表现 |
| --- | --- | --- |
| 必需 | Sol-Configs 与 [Sol](https://github.com/RSS-Reborn/Sol-Configs/wiki) 的可运行 **Real** 整套安装 | 需要 Sol-Configs 中的 Sol_Configuration、真实比例的 Earth 和工作的 PQS。没有这些条件时不生成城市。 |
| 必需 | [Harmony 2](https://github.com/KSPModdingLibs/HarmonyKSP/releases) | ReCity.dll 直接引用 `000_Harmony/0Harmony.dll`，本机为 2.2.1.0。只留一份，勿混装旧版。 |
| Sol 的运行环境 | [Sol-Core 依赖清单](https://github.com/RSS-Reborn/CKAN-meta/blob/main/configs/Sol/Sol-Core.toml)、[Parallax Continued 安装说明](https://github.com/Gameslinx/Parallax-Continued#installation-instructions---windows) | 已能正常运行 Sol 时沿用原有安装。新安装请按相应版本的上游说明配置 ModuleManager、Kopernicus、ModularFlightIntegrator、KSPBurst、BurstPQS、AdvancedPQSTools、KSPTextureLoader、KSPCommunityFixes、KSCSwitcher、TextureReplacer、Parallax Continued 和所选 Sol 纹理与其余地形依赖。不要因安装 ReCity 而重复安装。 |
| 散布联动 | Parallax Continued，需匹配本机的散布接口与 32 字节位置结构 | 通过运行时补丁筛选地球表面的散布。保留 Parallax 的地形、材质和细分。若接口不匹配或显卡不支持计算着色器，停用接管，建筑和道路可独立显示。可见原生植物穿楼。 |
| 可选 | [BDArmory Plus](https://github.com/BrettRyland/BDArmory/releases/tag/v1.13.1.0) | 按 1.13.1.0 核对接口。仅挂接兼容的伤害来源，缺少时隐藏联动选项。安装包不包含 BDA。 |
| 可选 | KSCSwitcher，本机核对 2.0.0 | 读取当前 KSC 的实际位置和设施半径。在场景尚未提供有效设施坐标时，尝试读取已选场址的 PQSCity。无需手工配置经纬度。 |
| 发行版必需 | [ReAtmo](https://github.com/MangoTechKSP/ReAtmo/releases) | 瀑布跟随 ReAtmo 总开关。屋顶、树冠积雪还需要开启环境天气与积雪。两项各自运行，关闭瀑布仍可积雪。关闭 ReAtmo 不影响城市加载。 |
| 可选 | Mirage 与匹配的 Windows 着色器补丁 | 仅在启用夜光的地形上生效。原版 Mirage 不读取建筑遮罩，仍会出现地表重复发光。[构建与回退](docs/mirage.md) |
| 可选 | ReCityPhoto | 仅在手动选择照片时运行的本机 CPU 工具。包含 CLIP 视觉模型和微软 ONNX Runtime。缺少它时仍可使用镜头分析与随包影像数据。 |
| 可选 | ReCam 1.0.5 横条或支持定位接口的版本，镜头联动兼容 CameraApi v1 与旧版接口 | 可从横条打开定位。镜头联动读取实际焦距、机位、朝向、视场角和每弧度像素数。关闭联动、未安装、仅启用滤镜或接口不匹配时回到载具周边。无需另装相机。 |

Unity、Blender、Python、.NET SDK 仅用于制作或构建。玩家运行时无需这些工具。草木和交通实例需要 GPU Instancing。

## 冲突模组与排查

本机已核对安装目录和接口。下表区分同一区域的渲染重叠风险和明确不支持的环境，尚未完成 KSP 实机组合测试。

| 模组或组合 | 风险 | 处理办法 |
| --- | --- | --- |
| EVE、EVE Redux、依赖它们的体积云和 Scatterer | 与必需组件 ReAtmo 的云层、大气和海洋渲染冲突。 | 参阅 [ReAtmo 兼容表](https://github.com/MangoTechKSP/ReAtmo#compatibility)。不要在同一实例中混装。 |
| **OSMRoads 0.22.0** 及其他城市、路网、森林生成器 | 同一区域可出现双层道路、重楼、树木重叠、闪烁及额外开销。ReCity 不读取其地图缓存。 | 本机有 OSMRoads。按 **Alt+O** 打开其道路建筑设置，关闭重复的景观，或在 ReCity 关闭普通建筑、道路及接管。关闭普通建筑仍保留地标。 |
| Kerbal Konstructs、发射场或城市静态模型包 | 只有在它们已放置相同地标、道路和基地模型时才可能重叠。尤其注意肯尼迪航天中心总装大楼周边。 | 先切换 ReCity 总开关对比。按场地选择一套景观。无需直接卸载 Kerbal Konstructs。 |
| 旧 Parallax、其他覆盖 Parallax 散布生成或改写相同 GPU 缓冲区的补丁 | 旧版不支持当前联动。并行替换数据可能导致植被异常。 | 遵循上游安装说明。出现异常先停用 ReCity，再检查 KSP.log 中的 `[ReCity]`、`Parallax` 和 Harmony 错误。建筑避让模式仍会过滤散布。 |
| RSS、KSRSS、原版 Kerbin，Sol 的 Quarter 或 Stock | 本版只支持真实比例 Sol 地球。其他比例下尺寸、经纬度对应关系和地形采样不适用。 | 保持 Sol-Configuration.cfg 中的 `SystemScale = Real`。不要为了加载城市把不同星系配置叠加。 |
| 同时接管投影、运镜的相机工具 | 当其他工具控制镜头或使用替代相机时，长焦选区可能偏移。 | 关掉“跟随 ReCam 镜头”可恢复默认选区。ReCity 不改写相机、裁剪面或其他模组的文件。 |

卸载前退出游戏，移走 `GameData/ReCity` 和可选的 `ReCityPhoto`。若自定义了树种或有离线缓存，请先保留 `PluginData/zones.csv` 和 `PluginData/Cache`。面板偏好保存在 Unity PlayerPrefs 中，不写入存档。

## 第一次试飞

1. 进入地球低空飞行，先用正常时间倍率。在 **Alt+Y → 地标** 复制经纬度，用自己的定位或飞行工具前往目标。坐标为十进制度，南纬及西经为负。起初等候面板中“加载中”回到零。
2. 看上海中心旋转的轮廓、金茂逐层收分、环球金融中心镂空和东方明珠。切换昼夜观察窗灯。若地形尚未稳定，点击“重新贴地”。
3. 在 Apple Park 低空侧看外层玻璃、内层楼板、遮阳带与屋顶光伏板。比较巴黎铁塔的四脚和格构以及白宫门廊、柱廊。白宫采用传统两翼布局。
4. 有 ReCam 时，在飞行外部视角开启仿真相机，对准远处地面或地标。逐步增加焦距，观察 ReCity 面板中的目标经纬度及草木批次。移向天空或关闭相机，再检查载具附近是否恢复。
5. 在地面道路附近以 1× 观察转向、跟车、车轮和踩踏。分别开关动态交通及性能优先，对比同一机位的游戏帧率。面板的批次是插件提交次数，三角面只计算 ReCity 草木与交通，不包含地形、房屋、阴影重复渲染或后处理。
6. 在 ReAtmo 开启环境天气和积雪，选择已经有地表积雪的地点。打开 **Alt+Y → 景观** 查看“屋顶与树木积雪”。在同一机位开关 ReAtmo 积雪，对比屋面、树冠和朝上的枝杈。保留原生植被时请用屋顶核对。
7. 出现悬空、漏载或穿插时，记录经纬度、镜头焦距、飞行高度、日夜、面板截图和 `KSP.log` 中带 `[ReCity]` 的行。排查时先在同一视角关闭其他重复景观。

| 地标 | 纬度 | 经度 |
| --- | ---: | ---: |
| 上海中心大厦 | 31.235570 | 121.501270 |
| 埃菲尔铁塔 | 48.858260 | 2.294490 |
| 白宫 | 38.897680 | -77.036530 |
| Apple Park 环形总部 | 37.334860 | -122.009010 |
| 伦敦碎片大厦 | 51.504500 | -0.086520 |
| 胡夫金字塔 | 29.979170 | 31.134200 |

完整的 172 个常规地标坐标、模型高度及近远三角面在 `PluginData/landmarks.csv`。源项目中还可查看 `Checks/landmarks.csv`。

## 纽约与地标

纽约默认使用现代世贸园区。一号楼采用八面渐变玻璃、玻璃鳍片基座和通讯环，另有三号、四号、七号楼、Oculus 和两座纪念水池。**城市 → 纽约旧世贸双塔** 默认关闭。手动切换后重新生成街区，历史模式替换上述现代建筑，显示双塔、三叉立柱、机电带、屋顶观景台、桁架天线和旧广场 3 至 6 号楼。旧城区周围沿用现代地图。识别照片不会开启彩蛋。

中城加入范德比尔特一号、中央车站、洛克菲勒中心、大都会人寿、中央公园大厦、熨斗楼、联合国秘书处等。东河及港区加入布鲁克林大桥、自由女神像和两岸高楼。桥面按单独高度曲线行车，两端路网靠插值衔接。另有鸟巢、温布利、安联、伯纳乌、马拉卡纳等 8 座体育场。详见 [中城](docs/midtown.md)、[纽约港](docs/harbor.md)、[布鲁克林大桥](docs/bridge.md)、[现代一号楼](docs/freedom.md)、[世贸配套建筑](docs/trade.md)、[历史广场](docs/classic.md)和[全球地标](docs/landmarks.md)。

## 离线缓存与识图

1. 打开 **Alt+Y → 离线缓存**。默认 **8192 MiB（8 GiB）**。可直接输入非负整数，无人为设置的最大值。点击“应用”立即保存，选择“不限”或填入 0 可取消容量限制。“默认”恢复 8192。容量只计算下载的地图块与识别后的屋顶轮廓，随包地图、影像掩膜和识图模型不计入。
2. 选载具、ReCam 指向处或地标，用“缓存 3×3”或“缓存 5×5”下载。可以中途停止。以面板统计的实际可用数为准。载入顺序为随包地图、本机缓存、联网服务。关闭联网会取消当前请求，缺图时仍可在附近布置自定义场地。访问过的缓存位于 `PluginData/Cache`。空间有限时优先淘汰久未访问的块，缩小容量也会触发清理。磁盘空间过低时不再写入新块。
3. **识图 → 按镜头画面优先加载地面** 周期性在本机分析 64×36 像素亮度、边缘和纹理，用相机射线和 PQS 确定地块。保留原中心的优先权，最多增加一个候选块。天空、模糊、转向和不支持异步回读时回退。此项不上传、保存或识别画面中的人物。
4. **从本地影像识别数据补充楼体和植被** 在 205 个图块上合并微软建筑轮廓，在北京 33 个图块上使用 CMAB 建筑轮廓，剔除重复和明显冲突后以测高或估高生成楼体。另有 [45 块美国正射影像分类](docs/ortho.md)用于树冠、硬地和草地。道路优先采用地图中心线，严格筛选后当前未添加不可靠的候选道路。此处使用预处理结果，游戏中无需运行大型分割模型。
5. **选择照片或截图** 在 163 个候选中搜索。核对前五项，再点击目标以复制坐标或缓存周边。候选分数是相对相似度，陌生地标也可能返回相似建筑。照片留在本机，结果写入 `PluginData/PhotoResult.txt`。详细说明及许可证见游戏根目录 `ReCityPhoto/README.txt` 和 `ReCityPhoto/Licenses`。

## 积雪、瀑布、破坏和光影

- **屋顶与树木积雪** 自动使用 ReAtmo 渲染的积雪量。近处读局部天气图，15 至 30 km 按距离渐变到全球雪图，越过局部图边缘时也会平滑过渡。只有全球雪图时直接读取它。两张图均未就绪时，在具备有效地表采样的情况下仅近处采用该值。画面可能比天气更新晚一帧。切换地图、关闭天气或积雪后会解除贴图绑定。
- **景观面板** 显示当前能读取哪些积雪数据。“局部与全球”说明两张图都已绑定，雪量仍取决于当地天气。晴天也可能有残雪。一直显示等待时，请检查地球低空是否有已加载地块、ReAtmo 的环境与积雪设置、云层是否加载完成。若版本不匹配会停用此联动并写入 `KSP.log`。
- **积雪范围** 覆盖 ReCity 普通楼屋面、地标朝上的不透明屋面与露台、ReCity 树叶和枝杈。坡面留雪较少，树冠下层保留更多叶色。透明幕墙、窗灯和道路未添加这层材质。地面与原生散布依旧由 ReAtmo、Parallax 等处理。ReAtmo 自身的深度后处理也可能改变画面亮度。材质借用已有纹理，在顶点阶段采样，不读回显存、不新增网格或碰撞体。厚度为视觉效果，没有模拟雪层重量和滑落。

- **景观 → 瀑布和水雾** 依赖 ReAtmo 开启。**地标 → 瀑布** 可检索 9 处坐标，另见 `PluginData/waterfalls.csv` 和[取景说明](docs/waterfalls.md)。落差、岩壁和冲击水雾在当地地形上拟合。阳光从背后照入水雾时，约在反太阳点外 40° 至 42° 能看到主虹。夜间和不合适的视角没有彩虹。水幕是局部视觉特效，不会改变河流水位和 PQS。
- **城市 → 建筑结构复杂度** 默认最高。简化档优先使用远景地标并省去普通楼的屋顶细节。标准档保留女儿墙，缩短近景地标切换距离。最高档还会生成屋顶设备。这个选项与建筑范围、损毁真实程度相互独立。
- **城市 → 低速实体碰撞** 默认关闭。开启建筑损毁时，建筑仅检测撞击，不向载具施加碰撞力，地形和其他载具的碰撞保持原样。关闭建筑损毁并开启实体碰撞后，活动载具离地不超过 1500 米且地速不超过 50 m/s 时，按距离逐批给周围 145 米内的完好建筑生成实体碰撞面。最多 48 栋，性能优先为 20 栋。离开、停用或建筑受损后移除碰撞面。碰撞面按楼体近似，极密街区、刚切换或加载时可能有空隙。开启后 KSP 的物理响应可能损坏载具。
- **城市 → 建筑受撞破坏** 检查已加载飞行器和碎片的质量、速度和扫掠轨迹。普通楼、地标、旧世贸双塔和自放建筑均可受损。局部破坏可露出推算的楼板和支撑，重复撞击能进一步破坏楼体。高度达到 55 米的建筑有更高的整体失稳门槛，整体倒塌时从顶部逐段下落。普通高层楼和部分封闭塔楼会在楼内空间足够时生成分段核心筒，比同高外墙稍晚倒下。
- **损毁真实程度** 提供简化、标准、最高三档，默认最高。影响破片、内部结构和烟火数量。楼体破坏使用简化的运动模型。散落的碎片不参与实体碰撞。暂停及高于 4× 加速时不触发新破坏。点击“修复全部”或退出飞行场景可恢复。
- **火焰与烟尘** 撞击点的短暂闪光与持续燃烧分开处理。后续火焰附着在残留楼板或地面。楼层断裂时，外墙向外喷出灰烟，厚重的粉尘沿外墙下沉。较大的碎块首次撞地时，沿地面卷起第二层烟尘，优先向当前图块内邻楼之间的空隙扩散。高层建筑会随着楼层失稳由上向下依次冒烟。两类烟尘使用现有烟火材质，随可用的 ReAtmo 风场偏移。重载街区只恢复废墟。KSP 零件自身引发的爆炸由已启用的 ReAtmo 爆炸效果处理。ReCity 不主动引爆零件。下图为 Unity 编辑器测试。

![局部撞击后的起火与烟尘](https://raw.githubusercontent.com/MangoTechKSP/ReCity/main/Checks/Breach.png)

- **景观 → 近景街区反射** 复用附近楼群渲染结果和夜灯，128 像素立方体贴图每帧更新一个面，完整后替换。飞行相机具备深度纹理时，每约 0.29 秒从合成后的天空更新视线方向缓存，包含可见的 ReAtmo 云层。镜头未覆盖、被遮挡或过时的方向使用环境贴图。仅共享局部近似反射，无法复原每块玻璃前方的全部动态物体。性能优先模式关闭这两项采集。
- **阴影** 不透明楼体和树木都参与投影和接收，玻璃不投实心阴影。实际阴影范围由 KSP、光源、画质与其他渲染模组决定，超出范围会淡出。会额外检查近景画面外的阴影，默认最多补 60 棵，性能模式最多 12 棵。远处的简化树不绘制独立投影。密林、低太阳高度、云层和阴影精度会影响表现。

## 渲染、性能和限制

- **普通视角**默认跟随飞行相机加载周边 3×3 个地图块，另可加载最多 4 个邻近地标块。进程同时处理最多两个加载任务。地形采样主线程每帧目标预算约 1.65 毫秒，网格上传、贴地刷新和渲染另计。常规视角在纬度绝对值 84.9° 以内、海拔 24 km 以下和离地 14 km 以下启用。
- **距离与保留**按相机或 ReCam 目标到图块最近边缘的水平距离加载。已加载的近处楼体不会因转头、缩放或性能模式而消失。手动范围外最多保留 500 米缓冲。整块加载时边缘楼体可能超出所选距离。远处优先分批加载镜头内的楼体，靠近后再补道路、植被、车辆和屋顶细节。加载近景时保留原楼体，直到可以直接替换。高纬度图块较小，增大范围会显著增加内存、串流和加载开销。不会更改 KSP 的远裁剪面。离线缺块、超出飞行场景高度限制或玩家主动关闭时仍可能看不到楼体。
- **跟随 ReCam 镜头**读取实际相机的中心射线和视场角，优先检测地表，再用球面和 PQS 高度估算焦点，并检查地标高处。采样上限 50 km，受原游戏本地空间的远裁剪面和地形加载范围限制。窄视场会跳过视野外的新地块请求和树群绘制，保留相机和目标附近已有的建筑。快速扫动时有加载延迟，地平线附近的目标可能偏移。地图、回放文件和轨道缩放空间不单独生成地景。
- **动态交通**有 10 种车身、24 种车漆以及自行车和骑手。沿路网行驶，参考单向标记和地区行驶方向。每块最多 48 辆汽车和 12 辆自行车。远车用 62 或 74 个三角面，近车按车型约 414 到 498 个，骑手和车共 822 个。超过 4× 时间倍率隐藏，暂停时冻结。道路尽头或地块边界回收车辆。行驶为视觉模拟，路口规则、驾驶侧和跟车有近似，不保证无碰撞。普通建筑支持上述受撞破坏，道路及交通没有实体碰撞。
- **性能优先**把草石作用半径从 55 m 缩至 32 m，缩短树木、屋顶细节和普通建筑阴影距离，超近景单叶树预算减为 1 棵，缩短画面外投影的检查范围。普通近景采用分枝和固定的叶簇，远景使用按枝条方向投影的纹理，轮廓由叶片透明度控制，阔叶树、松树、棕榈远景分别为 28、32、18 个三角面。超近景优先为最近的 3 棵树用带独立叶片和末端枝梢的模型，通常在 30 米以内，长焦按视场角调整。超近景阔叶树 25042 面、松树 17381 面，普通近景 618 和 542 面。树群按约 104 m 分区剔除，复用网格和实例变换。所有预算均为设计值或编辑器统计，实际游戏帧率取决于机位和整套模组。
- **地形与玻璃**使用 49×49 采样网格，近处辅以地形碰撞射线和曲率修正。桥面标高、坡面、细分位移及大跨度地基可能有偏差。Apple Park 和上海中心部分幕墙使用独立透明层。其他玻璃以材质模拟为主。街区反射和天空观察记录由视距与设置控制。窗灯根据太阳高度和楼层分布点亮。
- **街区数据**离线包含 734 个局部地块。其余低空地区默认按需联网获取 OpenFreeMap z14 矢量图块。启用影像补楼时还会向下列地区影像服务请求图块范围。服务可据此推知游戏内位置。只缓存提取的轮廓，不缓存原始影像。关闭“允许串流”后仍读取本地包及既有缓存。地图缺失时不保证有建筑。一般楼宇按地图轮廓生成，缺少高度时使用已知邻楼和面积估算。各地标精度不同，建筑贴图和树冠使用生成材质，无法逐窗或逐树复现现状。
- **KSC 禁树区** 在飞行与航天中心总览启用，依赖 ReCity 已开启并接入 Parallax Continued。按实际场址半径检查树干和树冠，缺少半径时按 1500 米处理。每半秒检查一次位置，换址时分批刷新新旧场址。保留原生植被模式也会过滤匹配到的树种。草、石头和地形不会被这条规则清除，其他插件或静态模型中的树不受控制。
- **近处树木折断** ReCity 接管的树木与载具或碎片的零件包围盒接触后即可折断，树干和树冠分别检查。没有速度门槛，采用近似接触检测，可能略早于可见叶片。沿碰撞方向倾倒并留下树桩，不会给载具施加反作用力。载具附近 85 米检查接触，超过镜头距离 85 米隐藏倒木及树桩。性能模式两项距离均为 45 米。没有给每棵树添加刚体或碰撞器。暂停和超过 4× 时不触发。地块卸载或使用“修复全部”会恢复树木。原生 Parallax 树木不参与折断。
- **植被**全部离线块包含 10 m 级土地覆盖。巴黎、纽约、华盛顿的部分区域额外使用市政树位。市政点优先，剔除与道路、建筑和水面冲突的点。树高缺失时估算。卫星树冠内部按确定性规则散布，未配套卫星数据的在线地块按地图林地和草地分布。年度差异、林下细节、草带及独立树木可能与现状不同。

## Parallax Continued 和局部树种

| 按钮 | 效果 |
| --- | --- |
| 建筑避让 | 过滤建筑、道路和禁区上的原生散布，其他位置沿用原生植被。 |
| 城区接管（默认） | 额外在标记的城区、林地及草地筛去已识别的草、树和小石头，以 ReCity 绘制。 |
| 全区接管 | 在当前已加载地块内移除已识别的原生草木和小石头，按地表数据补种。范围外不变，未标记的空地可能较稀疏。 |

编辑 `GameData/ReCity/PluginData/zones.csv`，以英文逗号分隔纬度、经度、半径（米）及类型。半径大于 0 且不超过 5000。以下示例指定阔叶树及净空区。

```csv
31.23970,121.50190,60,broadleaf
28.53207,-80.66051,120,clear
```

支持 `broadleaf`、`pine`、`palm`、`clear`。树种指定须开启接管。建筑、道路、水面和净空优先。修改后重新进入飞行场景。切换模式会分帧刷新原生散布。

## License · 许可

Copyright © MangoTechKSP. Original ReCity code and shaders are distributed under [GNU AGPL v3.0](LICENSE) (AGPL-3.0-only), without warranty. The [source repository](https://github.com/MangoTechKSP/ReCity) lists published versions under Tags. Third-party map data, models and libraries retain their own licenses. See the attributions below and the notices in `ReCityPhoto/Licenses` and `ReCityPhoto/CLIP-LICENSE.txt`. The NetKAN metadata alone is contributed under [CC0](https://creativecommons.org/publicdomain/zero/1.0/).

## 数据与署名

- 卫星合成影像使用 [ESA WorldCover annual composites](https://registry.opendata.aws/esa-worldcover-vito-composites/) 和 [Terrascope](https://terrascope.be/en/terms-use)。© ESA WorldCover project 2021, CC BY 4.0. Contains modified Copernicus Sentinel data (2021) processed by the ESA WorldCover consortium.
- 美国正射影像来自 [USGS](https://www.usgs.gov/faqs/what-are-terms-uselicensing-map-services-and-data-national-map). Map services and data available from U.S. Geological Survey, National Geospatial Program.
- 欧洲正射影像按地区使用 [IGN BD ORTHO](https://www.data.gouv.fr/datasets/bd-ortho-r) (Licence Ouverte Etalab 2.0)、[PNOA](https://www.ign.es/web/ign/portal/politica-datos) (Work derived from PNOA Máxima Actualidad, CC BY 4.0, scne.es) 和 © [swisstopo](https://www.swisstopo.admin.ch/en/terms-of-use-free-geodata-and-geoservices)。
- 北京影像补楼使用 Yecheng Zhang、Huimin Zhao、Ying Long 的 [CMAB v2](https://doi.org/10.6084/m9.figshare.27992417.v2)，通过 [CMAB 镜像](https://huggingface.co/datasets/DannHiroaki/China-Building-Footprints-CMAB-Mirror) 获取，按 [CC BY 4.0](https://creativecommons.org/licenses/by/4.0/) 署名。已调整坐标、筛选、简化、限制部分低层住宅估高并压缩。
- 微软影像补楼数据来自 [Microsoft Global ML Building Footprints](https://github.com/microsoft/GlobalMLBuildingFootprints)，2026-11-12 索引。裁剪、去重后以独立 `.vision` 层存放，附有 [CDLA Permissive 2.0](docs/CDLA-Permissive-2.0.txt)。美国正射影像为 [USDA NAIP](https://planetarycomputer.microsoft.com/dataset/naip) 的分类衍生数据。
- 影像轮廓生成三维模型的思路参考 [Blackshark.ai 团队访谈](https://techcrunch.com/2020/08/17/meet-the-startup-that-helped-microsoft-build-the-world-of-flight-simulator/)。未包含《微软模拟飞行》的代码、模型或贴图。检索采用 [CLIP](https://github.com/openai/CLIP)、[量化模型](https://huggingface.co/Xenova/clip-vit-base-patch32)及 [ONNX Runtime](https://github.com/microsoft/onnxruntime)。
- 树冠形态参考 [Krucku 的栎树照片](https://commons.wikimedia.org/wiki/File:Quercus_robur_-_alone_tree.jpg)，叶片及枝条由程序构建。水池尺寸参考 [9/11 Memorial](https://www.911memorial.org/sites/default/files/inline-files/2023%20Backgrounder.pdf)。

- 道路、建筑轮廓、水域和土地利用来自 [OpenFreeMap](https://openfreemap.org/)、[© OpenMapTiles](https://openmaptiles.org/docs/schema/) 和 [© OpenStreetMap contributors](https://www.openstreetmap.org/copyright)。Atlas 中提取、裁剪、重编码的 OSM 数据按 [ODbL 1.0](https://opendatacommons.org/licenses/odbl/1-0/) 提供，`.rcz` 是 gzip 压缩的 MVT。未使用 OSMRoads 的代码或数据。
- 纽约部分地块使用 NYC Open Data [Building Footprints](https://data.cityofnewyork.us/City-Government/BUILDING/5zhs-2jue) 和 [2015 Street Tree Census](https://data.cityofnewyork.us/Environment/2015-Street-Tree-Census-Tree-Data/uvpi-gqnh)，屋顶高度由英尺换算为米，树位按地块筛选。巴黎使用 Ville de Paris [Arbres](https://opendata.paris.fr/explore/assets/les-arbres/) 的 ODbL 树木数据。华盛顿使用 District of Columbia / DDOT [Urban Forestry Street Trees](https://catalog.data.gov/dataset/urban-forestry-street-trees)，按 [CC BY 4.0](https://creativecommons.org/licenses/by/4.0/) 提供。按树属归类、去重并量化点坐标，各自的树位归档独立储存。
- 树冠和草地来自 Zanaga et al., [ESA WorldCover 10 m 2021 v200](https://doi.org/10.5281/zenodo.7254221)，按 [CC BY 4.0](https://creativecommons.org/licenses/by/4.0/) 裁剪和重采样。© ESA WorldCover project 2021 / Contains modified Copernicus Sentinel data (2021) processed by ESA WorldCover consortium.
- 伦敦高程取自英国 Environment Agency [National LIDAR Programme](https://environment.data.gov.uk/survey) 的 2022 年 2 m [DTM](https://environment.data.gov.uk/tiles/collections/survey/lidar_composite_dtm/2022/2/TQ3080) 与 [Last Return DSM](https://environment.data.gov.uk/tiles/collections/survey/lidar_composite_last_return_dsm/2022/2/TQ3080)。取差值并重投影为局部离地高度图。Environment Agency copyright and/or database right 2022. All rights reserved. Contains public sector information licensed under the [Open Government Licence v3.0](https://www.nationalarchives.gov.uk/doc/open-government-licence/version/3/).
- 模型造型参考 [Apple Park](https://www.apple.com/newsroom/2017/02/apple-park-opens-to-employees-in-april/)、[埃菲尔铁塔](https://www.toureiffel.paris/en/the-monument/key-figures)、[白宫](https://www.whitehousehistory.org/press-room/press-backgrounders/white-house-dimensions)、[上海中心幕墙](https://www.gensler.com/uploads/document/242/file/Shanghai_Tower_Facade_Design_Process_11_10_2011.pdf)、[金茂大厦](https://www.som.com/projects/jin-mao-tower/)和[上海环球金融中心](https://www.swfc-shanghai.com/about_intro.php?l=en)。模型采用手写参数化几何。

## Build from source

Use Unity 2019.4.18f1 and the .NET Framework 4.7.2 developer pack. Unpack `ReCityPhoto` from the matching release into `PhotoTool` or rebuild the helper from `tools/photo.py` using `tools/photo_pack.py`, the quantized [CLIP model files](https://huggingface.co/Xenova/clip-vit-base-patch32/tree/main/onnx) and PyInstaller. Run `tools/unity.ps1 -Editor <path-to-Unity.exe>`, then `tools/build.ps1 -UseCheckedBundle -KspRoot <KSP-folder>`. The atlas is included. Never commit local KSP assemblies or runtime caches. Use `python tools/metadata.py path/to/CKAN.schema` with the [CKAN schema](https://github.com/KSP-CKAN/CKAN/blob/master/CKAN.schema) to validate the ZIP and generate the standalone descriptor.

## 源项目与构建

源码仓库保留离线图块和 Unity 工程。首次打包前，将对应 Release 的 `ReCityPhoto` 解压为源码根目录的 `PhotoTool`。如需从源码构建照片工具，安装 `tools/requirements.txt` 及 PyInstaller，将 [CLIP](https://huggingface.co/Xenova/clip-vit-base-patch32/tree/main) 的 `tokenizer.json`、`onnx/text_model_quantized.onnx`、`onnx/vision_model_quantized.onnx` 平铺放到 `.work`，并将 CLIP 许可保存为 `.work/clip-license.txt`。完成 Unity 检查后运行 `python tools/photo_pack.py`。新增地标时用 `tools/landmark_tiles.py` 与 `tools/cover.py` 补齐图块，再重新渲染并更新识别索引。

在源项目根目录执行。构建需要本机 KSP Managed、Harmony、.NET Framework 4.7.2 开发环境以及 Unity 2019.4.18f1。默认路径可在脚本参数中更改。项目已有离线数据，日常构建无需重新下载。

```powershell
dotnet run --project tools/PlaceTests/PlaceTests.csproj -c Release
.\tools\cache-test.ps1
.\tools\distant-check.ps1
.\tools\unity.ps1
.\tools\build.ps1 -UseCheckedBundle
.\tools\build.ps1 -UseCheckedBundle -Deploy
.\tools\fleet.ps1
python tools\tour.py
python tools\backup.py
```

可选联动的接口检查使用 PowerShell 7 和 Mono.Cecil。运行 `tools/ArmoryTests/Check-Api.ps1 -Assembly <BDArmory.dll 路径> -Cecil <Mono.Cecil.dll 路径>` 可核对发行文件，不启动模组。用 `dotnet build tools/ArmoryTests -c Release` 构建独立测试，再用 Unity 自带的 Mono 运行 `tools/ArmoryTests/bin/Release/net472/BDArmory.exe`。这个同名测试程序只模拟接口，便于验证 Harmony 的挂接和卸载，切勿复制到游戏目录。实际模组联动仍需在装有 BDA 的 KSP 中验证。

完整验证会用人工构造的局部图和旋转后的全球图，检查无雪、薄雪、厚雪和消融。对照 `Checks/White-day.png` 与 `White-snow-day.png` 查看屋顶，对照 `White-oak-day.png` 与 `White-frost-day.png` 查看枝叶。预览地面的积雪由编辑器模拟。部署后，`tools/fleet.ps1` 从 KSP 安装目录直接载入资源包，在倾斜的坐标系下测试同批实例的雪量差异和竖墙遮罩，输出 `Checks/SnowBoundary.png`，并检查车辆批量绘制和车漆。

仅修改树模型或叶片材质时，先有一份完整通过的检查记录，再用 `tools/canopy.ps1` 重打资源包，复测植被、天空、阴影、动态交通与特效。地图、地标、加载逻辑变化后须执行完整的 Unity 检查。

`tools/pack.py`、`london.py`、`cover.py`、`trees.py` 分别处理地图、雷达高度、卫星覆盖和市政树位。Python 依赖见 `tools/requirements.txt`。树位文件 `.pts` 为 gzip 压缩的 6 字节定长记录，包含小端无符号 16 位的东、北坐标，各自按 65536 量化，再跟 1 字节树种和 1 字节高度（每单位 0.2 m，0 表示未知）。`.wc` 为压缩的 256×256 类别栅格，从西南角开始向东、向北排列。

运行完整的 Unity 检查后，用 python tools/tour.py 生成本机的 Checks/Tour.html，可用方向键和 N 键切换机位与日夜。仓库收录精选预览和检查表，完整运行构建与演示脚本后可在本机查看其余输出。`Checks` 中的截图和交通试验来自 Unity 编辑器，使用简化的预览地面和光照。交通片段采用单行测试路。`Checks/Breach.mp4` 和 `Checks/Impact.mp4` 分别展示局部破坏与全楼坍塌，`Checks/TreeBreak.mp4` 演示折断动作。实际 KSP 地形、镜头和帧率需要另行试飞。备份脚本将有变更的项目打包到 D 盘的 ReCity-Backups，校验压缩包内容并写出 SHA-256。

# ReCity 瀑布

瀑布通过 ReAtmo 的公开属性 `ReAtmoLoader.Ready` 和 `ReAtmoScene.Active` 读取状态。只有两者均为真，且处于 Sol 地球飞行画面、ReCity 和瀑布选项均开启时才加载。关闭 ReAtmo 总开关会清除当前瀑布。无需访问地图网络服务。

| 预设 | 纬度 | 经度 | 模型依据 |
| --- | ---: | ---: | --- |
| 马蹄瀑布 | 43.077305 | −79.075620 | [加拿大地名库](https://geonames.nrcan.gc.ca/search-place-names/unique?id=FBOXL)及 [Niagara Parks，第 5 页](https://www.niagaraparks.com/wp-content/uploads/2026/11/2026-27_NP_Study-Guide_EN_Digital.pdf#page=5) 的 57 m 落差、约 670 m 弧形水缘 |
| 维多利亚瀑布 | −17.924440 | 25.856670 | [UNESCO](https://whc.unesco.org/en/list/509) 和 [地理资料](https://en.wikipedia.org/wiki/Victoria_Falls)，约 1,708 m 宽、最高 108 m |
| 伊瓜苏·魔鬼咽喉 | −25.695590 | −54.436340 | [位置](https://mapcarta.com/19275164)及 [峡谷尺度](https://en.wikipedia.org/wiki/Devil%27s_Throat%2C_Iguazu_Falls)，以 150 m 宽 U 形主峡谷、82 m 最大落差为参考 |
| 安赫尔瀑布 | 5.967500 | −62.535560 | [坐标](https://en.wikipedia.org/wiki/Angel_Falls)、[主落差](https://geology.com/records/highest-waterfall.shtml)及[底部宽度](https://www.worldatlas.com/falls/angel-falls-venezuela.html)，只建模 807 m 主落差段，底部约 150 m |
| 凯厄图尔瀑布 | 5.175000 | −59.480500 | [Potaro 河主落差](https://en.wikipedia.org/wiki/Kaieteur_Falls)，约 226 m 高、113 m 宽 |
| 黄果树瀑布 | 25.992000 | 105.666000 | [主瀑布地理资料](https://en.wikipedia.org/wiki/Huangguoshu_Waterfall)，约 77.8 m 高、101 m 宽 |
| 斯科加瀑布 | 63.532111 | −19.511139 | [冰岛南部的 Skógafoss](https://en.wikipedia.org/wiki/Sk%C3%B3gafoss)，约 60 m 高、25 m 宽 |
| 黛提瀑布 | 65.814667 | −16.384472 | [位置](https://en.wikipedia.org/wiki/Dettifoss)及 [Visit North Iceland](https://www.northiceland.is/en/destinations/nature/waterfalls/dettifoss-waterfall)，约 45 m 高、100 m 宽 |
| 莱茵瀑布 | 47.677220 | 8.615830 | [瑞士莱茵瀑布地理资料](https://en.wikipedia.org/wiki/Rhine_Falls)，约 23 m 高、150 m 宽 |

部分水缘折线和估算的流向参考 [© OpenStreetMap contributors](https://www.openstreetmap.org/copyright) 的 [ODbL](https://opendatacommons.org/licenses/odbl/1-0/) 数据。经纬度为观景和定位锚点。曲线平滑、岛屿断流、喷雾、流速和颜色采用美术近似，没有模拟实时水文或季节流量。

水流与雾的形态参考了[尼亚加拉马蹄瀑布航拍](https://commons.wikimedia.org/wiki/File:Niagara_Falls_Horseshoe_aerial_view.jpg)和[岸边实拍的水雾与彩虹](https://commons.wikimedia.org/wiki/File:Rainbow_Horseshoe_Falls_view_from_Niagara_River_Parkway_Niagara_Falls_Ontario_Canada.jpg)。按崖口不同位置变化水流抛出距离，依据下落时间控制水丝加速。马蹄湾内侧额外叠加上升水雾和向下游扩散的泡沫。照片仅作目视参考。

只构造最近一处瀑布。插件会根据 Sol 地形高度生成局部岩壁、上游水面、抛物线水幕、溅水、瀑底泡沫和透明雾。用全局时钟驱动着色器，暂停游戏会冻结流动。每个视角至多提交水体与雾两组网格。高度快照在主线程分帧采样，网格在后台计算，随镜头切换细节层级。未改写原版地形、碰撞数据或河流水位。Sol 高程较粗的地方，水缘与上下游地形可能存在接缝。

## 在水雾里找彩虹

保持 ReAtmo 开启，白天让太阳位于镜头后方，朝飞沫密集的瀑底看。移动视角或调整飞行高度，直到水雾与反太阳点相隔约 40° 至 42°。虹带外缘偏红，内缘偏紫。太阳较高时，从上方向下俯视更有机会看见。阴影中的局部水雾、天气和季节水量没有做实测校正。

运行时同时检查 ReAtmo 的 `Ready` 和 `Active`，从 KSP 天体位置计算当地的太阳高度和世界空间入射方向。太阳落到地平线以下、夜晚或关闭 ReAtmo 时不显示虹带。着色器只为喷雾中的水滴计算主虹，在同一透明绘制中按雾滴密度和像素覆盖率混色。角度参考[英国气象局关于彩虹的说明](https://weather.metoffice.gov.uk/learn-about/weather/optical-effects/rainbows)和[加州大学圣迭戈分校光学课程](https://courses.ucsd.edu/2011/Fall/physics1c/Lectures/F11Physics1CLec25B.pdf#page=18)。使用连续重叠的光谱近似，不包含次虹、云层遮日或逐滴光线追踪。

编辑器测试保持相机、照明、水流时刻一致，对照 `Checks/Niagara.png` 和 `Checks/Rainbow.png`。前一张仅在测试时禁用水滴色散，后一张启用。水流动画使用启用色散的版本。

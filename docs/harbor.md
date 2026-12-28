# 纽约港、下曼哈顿与布鲁克林

八个模型均为手工编写的参数化网格。经纬度采用 WGS84，中心与街道方向按 [OpenFreeMap](https://openfreemap.org/) 的 [OpenStreetMap 建筑轮廓](https://www.openstreetmap.org/copyright) 校正。塔楼优先对齐主塔轴心，基座可偏心。高度是地面以上模型目标值，不是海拔。

| 地标 ID | 纬度、经度 | 高度（米） | 外观依据 |
|---|---|---:|---|
| Liberty | 40.689251, −74.044531 | 93 | [美国国家公园管理局](https://www.nps.gov/stli/learn/historyculture/statue-statistics.htm) 的基座、头部、手掌比例。单独绘制十一角堡、铜衣褶、冠冕、火炬及石板 |
| Oculus | 40.711545, −74.011413 | 47 | [卡拉特拉瓦事务所](https://calatrava.com/projects/world-trade-center-transportation-hub-new-york.html?view_mode=overview) 的双拱与约 107 米长中厅。外翼高度参照地图估算 |
| Woolworth | 40.712388, −74.008190 | 241.4 | [伍尔沃斯大厦](https://www.skyscrapercenter.com/new-york-city/woolworth-building/969/) 的退台、釉陶立面和新哥特式尖塔 |
| Wall40 | 40.706965, −74.009692 | 283 | [纽约市设计委员会的图像档案](https://www.nyc.gov/assets/designcommission/downloads/pdf/06-21-2021-pres-DOT-p%2Bf-ADNY-Signage.pdf#page=20) 和[塔楼高度](https://en.wikipedia.org/wiki/40_Wall_Street) |
| Spruce8 | 40.710909, −74.005664 | 265.2 | [高度](https://www.skyscrapercenter.com/new-york-city/eight-spruce-street/699/) 与[盖里大厦的折叠金属外墙](https://www.cityrealty.com/nyc/financial-district/new-york-by-gehry-8-spruce-street/review/35081) |
| BrooklynTower | 40.690553, −73.982249 | 315.3 | [竣工高度](https://www.skyscrapercenter.com/building/building/20684) 和[六边形深色塔身](https://thebrooklyntower.com/)，以镂空金属肋收顶 |
| Williamsburgh | 40.685493, −73.977743 | 156 | [纽约市地标保护委员会](https://s-media.nyc.gov/agencies/lpc/lp/0971.pdf) 对银行拱窗、钟面、铜穹顶的记录 |
| Hudson30 | 40.713014, −74.033788 | 238 | [泽西市高盛大厦](https://www.skyscrapercenter.com/building/30-hudson-street/1025) 的体量及向内收分的弧面玻璃 |

近景增加金属肋、分窗、衣褶与拱饰。远景减少截面数量，Oculus 天窗在远景切换为不透明反射材质。火炬、钟面和部分线灯独立启用夜间发光。雕像面部、翼肋数量、塔楼细部与灯光是建模近似，钟针固定，没有接入游戏时间。

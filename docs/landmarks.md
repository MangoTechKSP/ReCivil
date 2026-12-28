# ReCity 新增场馆与地标

本批 24 个模型覆盖 20 座城市，包括 8 座体育场。模型使用手写几何、局部夜灯和独立远景网格。表内为游戏放置坐标和模型目标高度，包含天线或所选屋面高点。建筑装饰、部分屋顶标高、灯光和内场按低空飞行视角简化。体育场使用开放的比赛场景，开合屋面、电子屏和看台无需逐帧更新。

坐标以 [OpenFreeMap](https://openfreemap.org/) 的 z14 建筑、场地及球场轮廓为依据，在本地东、北平面拟合中心和长轴。对场馆优先采用球场标线的长轴。塔楼优先采用主体，避免大型裙楼造成的中心偏移。地图数据来自 [© OpenStreetMap contributors](https://www.openstreetmap.org/copyright) 和 [© OpenMapTiles](https://openmaptiles.org/)，建筑与球场轮廓遵循 ODbL。

表中高度允许有外露桁架、栏杆和灯具造成的小幅差异。实际靠地高度由游戏地形决定。球场坐标指球场中心，照明及构件不代表逐项测量结果。

| 地标 | 纬度 | 经度 | 模型高度（米） | 造型与参考资料 |
| --- | ---: | ---: | ---: | --- |
| [北京国家体育场 · 鸟巢](https://en.wikipedia.org/wiki/Beijing_National_Stadium) | 39.991416 | 116.390440 | 69 | 交错钢带、红色内碗和马鞍形屋面（[VINCI](https://www.vinci-construction-projets.com/en/realisations/beijing-olympic-stadium/)） |
| [伦敦温布利球场](https://en.wikipedia.org/wiki/Wembley_Stadium) | 51.555963 | -0.279566 | 133 | 向北倾斜的 315 米跨拱、悬索、分段顶棚（[场馆资料](https://help.wembleystadium.com/support/solutions/articles/7000028145-stats-and-facts)） |
| [慕尼黑安联球场](https://en.wikipedia.org/wiki/Allianz_Arena) | 48.218793 | 11.624702 | 52 | 圆角场碗、菱形气枕与红色灯带（[球场资料](https://allianz-arena.com/en/arena/facts/general-information)） |
| [马德里伯纳乌球场](https://en.wikipedia.org/wiki/Santiago_Bernab%C3%A9u_Stadium) | 40.453053 | -3.688354 | 57 | 翻新后的扭转金属百叶和敞开式中庭（[结构设计](https://www.sbp.de/en/project/santiago-bernabeu-stadium/)） |
| [里约热内卢马拉卡纳球场](https://en.wikipedia.org/wiki/Maracan%C3%A3_Stadium) | -22.912146 | -43.230187 | 39 | 悬浮感膜屋面、辐条、外侧柱廊与斜坡（[结构设计](https://www.sbp.de/en/project/stadium-maracana-estadio-jornalista-mario-filho/)） |
| [约翰内斯堡足球城球场](https://en.wikipedia.org/wiki/FNB_Stadium) | -26.234738 | 27.982639 | 40 | 葫芦碗造型、陶土色块和间歇光点（[结构设计](https://www.sbp.de/en/project/soccer-city-stadium/)） |
| [开普敦体育场](https://en.wikipedia.org/wiki/Cape_Town_Stadium) | -33.903443 | 18.411152 | 50 | 起伏膜结构和向内收束的腰线（[结构设计](https://www.sbp.de/en/project/cape-town-stadium/)） |
| [东京国立竞技场](https://en.wikipedia.org/wiki/Japan_National_Stadium) | 35.677825 | 139.714546 | 47 | 层叠木色檐口、绿植带和斜柱支架（[日本体育振兴中心](https://www.jpnsport.go.jp/nationalstadium/about/facility/index.html)） |
| [迪拜帆船酒店](https://en.wikipedia.org/wiki/Burj_Al_Arab) | 25.141434 | 55.185370 | 321 | 弧形侧翼、张拉膜、悬挑餐厅和直升机坪 |
| [迪拜相框](https://en.wikipedia.org/wiki/Dubai_Frame) | 25.235473 | 55.300374 | 150.24 | 镂空金框、跨顶通廊与格纹饰面 |
| [东京晴空塔](https://en.wikipedia.org/wiki/Tokyo_Skytree) | 35.710046 | 139.810711 | 634 | 由三角截面过渡为圆形的钢格构、双观景台（[东京晴空塔](https://www.tokyo-skytree.jp/about/spec/structure/)） |
| [芝加哥威利斯大厦](https://en.wikipedia.org/wiki/Willis_Tower) | 41.878884 | -87.635901 | 527 | 九个方筒分段退台及双天线（[芝加哥建筑中心](https://www.architecture.org/online-resources/buildings-of-chicago/willis-tower)） |
| [芝加哥约翰·汉考克中心](https://en.wikipedia.org/wiki/875_North_Michigan_Avenue) | 41.898817 | -87.623093 | 457 | 黑色梯形体、外露 X 形结构和双桅杆 |
| [首尔乐天世界塔](https://en.wikipedia.org/wiki/Lotte_World_Tower) | 37.512542 | 127.102657 | 555 | 由方渐圆的收分塔身、银色竖梃和分叉塔冠 |
| [旧金山泛美金字塔](https://en.wikipedia.org/wiki/Transamerica_Pyramid) | 37.795167 | -122.402785 | 260 | 斜向基座支架、白色尖顶与外突侧翼 |
| [大阪梅田蓝天大厦](https://en.wikipedia.org/wiki/Umeda_Sky_Building) | 34.705291 | 135.490138 | 190 | 两座塔楼、交错空中扶梯和中央圆孔观景平台 |
| [吉隆坡默迪卡 118](https://en.wikipedia.org/wiki/Merdeka_118) | 3.141660 | 101.700704 | 678.9 | 斜网幕墙、偏心长尖塔与折角塔冠 |
| [墨尔本尤里卡大厦](https://en.wikipedia.org/wiki/Eureka_Tower) | -37.821582 | 144.964530 | 297.3 | 蓝色玻璃双翼、金色上层和红色竖带 |
| [圣路易斯大拱门](https://en.wikipedia.org/wiki/Gateway_Arch) | 38.624745 | -90.184912 | 192 | 沿悬链线扫掠的变截面三棱拱（[美国国家公园管理局](https://www.nps.gov/jeff/planyourvisit/gateway-arch-fact-sheet.htm)） |
| [伦敦眼](https://en.wikipedia.org/wiki/London_Eye) | 51.503318 | -0.119538 | 135 | 轮缘桁架、辐条与 32 个保持水平的静态座舱（[伦敦眼](https://www.londoneye.com/about-us/history/)） |
| [奥克兰天空塔](https://en.wikipedia.org/wiki/Sky_Tower_%28Auckland%29) | -36.848470 | 174.762187 | 328 | 底部斜撑、多层环形观景舱和独立桅杆 |
| [巴黎卢浮宫玻璃金字塔](https://en.wikipedia.org/wiki/Louvre_Pyramid) | 48.861012 | 2.335853 | 21.6 | 近景透明玻璃、菱形支架和内部照明 |
| [布鲁塞尔原子球塔](https://en.wikipedia.org/wiki/Atomium) | 50.894927 | 4.341521 | 102 | 九球、空间对角线连杆和支架（[原子球塔](https://atomium.be/the_atomium_in_figures?lang=en)） |
| [柏林电视塔](https://en.wikipedia.org/wiki/Fernsehturm_Berlin) | 52.520820 | 13.409421 | 368.03 | 带状观景窗、球形塔舱和红白天线 |

可在飞行面板的地标列表中按名称查找，复制经纬度后自行定位。调试时比较球场草皮中线与道路的相对朝向、塔身收分和玻璃面排序，再切换日夜与远近视距。

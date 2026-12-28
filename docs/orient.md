# 亚洲历史地标

模型以当地地面为零点，尺寸单位为米。每座都对照下方链接的实景照片确定主要结构和比例，使用程序构建低面数几何，未把照片或外部模型打包进游戏。经纬度和高度用于场景定位和缩放，个别寺院的台基范围、屋顶和附属建筑按航拍视角近似。近、远两档均保留识别轮廓。

| 地标与位置参考 | 照片对照与简化 | 模型高度 | 近 / 远三角形 |
| --- | --- | ---: | ---: |
| [吴哥窟](https://en.wikipedia.org/wiki/Angkor_Wat) | [西面中轴航拍](https://www.topworldimages.com/photos/Angkor_Wat_aerial_view.jpg)可见前院比后院更深，通廊连到上层五座莲花塔。模型保留西向入口、三重院落、转角塔和层叠收分，省略远景外廊柱列及外围护城河。 | 65 | 12074 / 3134 |
| [婆罗浮屠](https://en.wikipedia.org/wiki/Borobudur) | [印尼寺庙俯拍](https://www.bookmundi.com/ng/10-indonesian-temples-you-must-visit)可辨方形折角台基、四向阶梯和三圈钟形窣堵坡。两档均有 32、24、16 座小塔，近景以深色菱形面表现镂孔。 | 35.4 | 15372 / 4044 |
| [仰光大金塔](https://en.wikipedia.org/wiki/Shwedagon_Pagoda) | [缅甸寺庙航拍](https://www.behance.net/gallery/64068621/MYANMAR-Temples-from-Above)可见多级八角底座上转为圆形金钟。重现钟肩、环纹、伞盖与外圈附塔，远景把附塔简化至 32 座。 | 112 | 9000 / 3444 |
| [姬路城](https://en.wikipedia.org/wiki/Himeji_Castle) | [天守群航拍](https://artlist.io/stock-footage/story/himeji-castle-japan-aerial/14884)可见石垣上的主天守、三座小天守、渡橹和白墙灰瓦。近景在各层加屋脊和窗棂，保留交替的单、双三角破风，未复刻外围城郭。 | 46.52 / 46.4 | 4884 / 1684 |
| [西安大雁塔](https://en.wikipedia.org/wiki/Giant_Wild_Goose_Pagoda) | [斜俯视实景](https://www.sohu.com/a/939721353_121106869)显示每层中央拱门、竖向砖柱和向上收窄的挑檐。采用七层方砖塔身、宽台基与短塔刹，远景保留四侧拱门。 | 64.1 | 3124 / 820 |
| [博达哈大佛塔](https://en.wikipedia.org/wiki/Boudhanath) | [加德满都正俯拍](https://english.nepalviews.com/2025/06/10/boudhanath-stupa/)显示多折角台基、圆形白色覆钵和沿四条对角线铺开的经幡。加入佛眼、十三层金色塔尖和下垂幡带，远景减少并排幡带。 | 36 | 4956 / 1936 |

测量方式为直接调用 `BuildOrient()`，汇总两类网格三角形并读取顶点最大高度。姬路城近景屋脊端部比远景高约 12 厘米。几何检查不涵盖 KSP 地形贴合、光影与游戏画面。

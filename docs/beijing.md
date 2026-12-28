# 北京低空地景

在定位面板输入“北京”后展开城市名单，或直接搜索“午门”“水立方”“国贸三期”。离线库收录 79 个北京目的地，其中 24 处有专属模型。定位高度从地面或水面起算。测试天际线时可先用 750 米，避开中国尊等高楼。

| 区域 | 观察位置与细节 |
| --- | --- |
| [前门至天安门](beijing-axis.md) | 从箭楼朝北看正阳门城楼、纪念堂、纪念碑、天安门和端门。大会堂和国博分列广场两侧，大剧院在大会堂西侧。广场石面分块采样地高，北端按约 30 米的[旗杆高度](https://jtt.hunan.gov.cn/jtt/jjzdgz/wqzl/xxds/dszs/202105/t20210520_19335272.html)建模，位置为近似值，旗面为静态造型。 |
| [故宫](beijing-palace.md) | 午门、外朝三大殿、内廷独立切换细节。主轴院落共用基准高程，东西两侧保留原有的院落轮廓。御花园按可见的空地配置近景树木。 |
| 钟鼓楼和老城 | 鼓楼三道檐口，钟楼用灰色砖石和深色屋面。对适合的低矮四边形房屋，沿长边构造灰瓦坡面和屋脊。异形、不规则或较大的院落保留原平面。 |
| [国贸和东三环](beijing-cbd.md) | 校正央视总部与中国尊，加入国贸三期 A、B 座、银泰、京广、财富金融中心。 |
| 奥林匹克公园 | 水立方的半透明膜使用简化反射和夜间蓝光。近远景分别使用两套预计算气枕形状。鸟巢保留独立的红色内碗和钢带。 |
| 天坛 | 保留原有的祈年殿模型。 |

## 数据与限度

- 位置和道路依据本包的 OpenFreeMap 矢量图块，© OpenMapTiles © OpenStreetMap contributors，见 [OSM 版权及许可](https://www.openstreetmap.org/copyright)。新增 6 个 z14 地块及对应的 [ESA WorldCover](https://doi.org/10.5281/zenodo.7254221) 地表分类，填补奥林匹克公园至老城之间的离线空白。
- 北京补楼来源为 Zhang, Yecheng, Huimin Zhao and Ying Long (2024), [CMAB, Figshare v2](https://doi.org/10.6084/m9.figshare.27992417.v2)，使用标注为 [CC BY 4.0](https://creativecommons.org/licenses/by/4.0/) 的 [北京分区镜像](https://huggingface.co/datasets/DannHiroaki/China-Building-Footprints-CMAB-Mirror/tree/main/beijing)。采用 2023 年 7 月 1 日批次的轮廓和估算高度。与现有矢量地图匹配后，按控制点中位数平移，匹配不足时沿用原坐标。经过简化、去重和道路、水体、绿地避让，33 块地图保存 11,555 个候选轮廓，合计 206,205 字节。部分老城小型住宅的估高按面积限制。游戏仍按用户清场、专属模型和覆盖掩码二次过滤。
- 在设置中关闭影像补楼可保留原有地图和手工地标。地块使用压缩轮廓，游戏不下载原始测绘文件。坐标、檐口、幕墙、瓦色及建筑估高都有近似。气枕采用裁切后的 Voronoi 单元，日间用反射近似膜表面，不模拟馆内折射。编辑器使用简化地面，实际坡度取决于 Sol 地形。
- 建模参考了[北京市中轴线介绍](https://www.beijing.gov.cn/renwen/zt/pwzz/)、[北京市文物局对钟鼓楼的说明](https://wwj.beijing.gov.cn/bjww/362760/362770/1757494/index.html)、[北京四合院传统营造技艺](https://www.ihchina.cn/Article/Index/detail?id=14729)、[水立方工程资料](https://www.arup.com/en-us/projects/national-aquatics-center-water-cube/)和[北京市住房城乡建设委的奥运场馆记录](https://zjw.beijing.gov.cn/bjjs/gcjs/sznj/zjcg/sz/10934391/2021020215501747435.pdf#page=45)。

## 重建与验证

在源码根目录安装 `tools/requirements.txt` 的依赖。用 `python tools/pack.py --center 39.9518 116.393 --radius 1 --missing` 补缺失的地图，运行 `python tools/cover.py` 和 `python tools/beijing.py` 生成地表分类及补楼层。最后一个脚本会校验三个输入文件的 SHA-256。使用 `-ReleaseChecks` 运行 `tools/unity.ps1` 会检查侧院保留、清场、影像开关、远近景、模型高度和倒塌网格。用 Unity 编辑器批处理入口 `CityBuild.Beijing` 可在 `Checks` 导出固定机位的日夜对照图。

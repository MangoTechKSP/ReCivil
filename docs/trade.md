# 现代纽约世贸中心楼群

现代场景在世贸一号楼与 Oculus 旁加入三座已建成的办公塔楼。三座楼的位置取自 [纽约市建筑轮廓数据](https://data.cityofnewyork.us/d/5zhs-2jue)，使用项目 Atlas 地块 `4823-6160` 内相应建筑的平面质心和外墙方向。旋转角以局部正东为零，向北为正，负数表示顺时针。建筑高度采用开发商公开的英尺数换算。

| 地标 | 纬度 | 经度 | 旋转角 | 建筑高度 |
| --- | ---: | ---: | ---: | ---: |
| [世贸三号楼](https://wtc.com/work-place/3wtc/) | 40.7109781 | −74.0116604 | −27° | 328.88 米 |
| [世贸四号楼](https://wtc.com/work-place/4wtc/) | 40.7103162 | −74.0119941 | −29.7° | 297.79 米 |
| [世贸七号楼](https://wtc.com/work-place/7wtc/) | 40.7134134 | −74.0120753 | −30.4° | 225.86 米 |

三号楼按 [RSHP 建筑方案](https://rshp.com/projects/office/3-world-trade-center/)及[完工报道](https://www.enr.com/articles/46471-best-officeretailmixed-use-3-world-trade-center)表现南北立面的菱形斜撑、设备层、低层露台和塔顶逐级收窄的轮廓。四号楼参照 [LERA 结构说明](https://www.lera.com/world-trade-center-tower-4-more-descrip)处理从平行四边形到梯形的变截面，在第 57 层附近留出三角露台。七号楼保留斜向边界和实体设备层，以密集横带和竖向金属肋表现裙楼外屏。

模型代码位于 `Unity/Assets/City/TradePlaza.cs`。近景绘制金属肋、露台、入口雨棚及楼顶格栅，远景保留主体轮廓、三号楼的外露支撑和主要发光带。窗户使用城市材质的反射与夜间分区亮灯。局部退台、设备屏、杆件截面及照明按外观估算，未逐项测绘。

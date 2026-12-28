# 从正射影像补充植被与硬地

内置 45 个 z14 地块，共约 3.7 MiB。玩家启用影像数据后即可离线读取。每个区域覆盖一个 3×3 方格，范围以地块边缘为准。

| 区域 | 地块 X | 地块 Y | 航拍日期 |
| --- | --- | --- | --- |
| 库比蒂诺 Apple Park | 2638–2640 | 6357–6359 | 2024-05-29 |
| 旧金山市中心与海湾 | 2620–2622 | 6330–6332 | 2024-05-20 |
| 华盛顿白宫和国家广场 | 4684–4686 | 6266–6268 | 2025-08-09、08-26 |
| 纽约曼哈顿中城 | 4823–4825 | 6156–6158 | 2024-09-13 |
| 曼哈顿下城、自由岛、布鲁克林大桥 | 4822–4824 | 6159–6161 | 2024-07-02、09-13 |

数据来自美国农业部 [NAIP 多光谱航拍](https://planetarycomputer.microsoft.com/api/stac/v1/collections/naip)。构建工具通过 [Microsoft Planetary Computer](https://planetarycomputer.microsoft.com/dataset/naip) 的临时签名按需读取局部影像。发布包中仅包含分类结果。美国之外可自行导入有使用权限的正射影像。

## 重建或添加区域

以下命令在项目根目录的 Python 环境中运行。前两项只需安装一次。建议先备份已有同名地块，工具会覆盖本次生成的同名结果。

```powershell
python -m pip install -r tools/requirements.txt
python -m pip install opencv-python-headless numpy certifi
python tools/ortho.py --naip --year 2024 --center 37.33486 -122.00901
python tools/ortho.py --naip --year 2024 --center 37.7952 -122.4028
python tools/ortho.py --naip --year 2025 --center 38.895 -77.0365
python tools/ortho.py --naip --year 2024 --center 40.74844 -73.98566
python tools/ortho.py --naip --year 2024 --center 40.71274 -74.01337
```

使用本地文件时全程无需联网。输入必须带坐标系、仿射变换和 8 位红绿蓝三个波段。可提供第四个近红外波段，注意将颜色解释标记为未定义或近红外。标为透明度的第四波段不会参与植被指数计算。多个输入按参数顺序填补没有数据的像素。

```powershell
python tools/ortho.py --source "D:/ortho/west.tif" "D:/ortho/east.tif" --center 31.236 121.50 --radius 1
```

- `--center` 依次接受纬度、经度。半径 0、1、2、3 分别生成 1、9、25、49 个地块。无影像覆盖的整块跳过。
- `--stage` 仅准备 NAIP 数据。构建时的中间文件在 `.work/ortho`，可在构建结束后清理，与游戏内可调地图缓存分开。
- 需要补画短路段时加 `--lanes`。工具结合本地 Atlas 道路与已知建筑、水域和 Vision 轮廓，只考虑两端已存在、方向吻合、硬地连续且宽度受限的断口。请复核新增道路后再发布。内置 45 块没有通过全部检查的断口，因此当前包未加入推测的道路中心线。

构建完成后将 `GameData/ReCity/PluginData/Ortho` 中的结果复制到游戏同名目录，重新进入飞行场景。建筑轮廓由独立的 Vision 数据提供。

## 数据格式与局限

`X-Y.ort` 是 gzip 压缩的 1024×1024 单字节数组，从西南角开始，每行由西向东，逐行向北。0 表示沿用基础数据，1 表示较可能有树冠，2 表示疑似硬地并排除植被，3 表示较可能是草坪。可选 `X-Y.lanes` 使用 gzip 压缩的 MVT transportation 图层，沿用 MVT 的西北原点。

工具先将航拍影像重投影至 Web Mercator，再结合近红外植被指数、可见光颜色、局部明暗变化和连通区域分类。每像素覆盖地面约 1.8–1.9 米，窄人行道、单株小树、阴影、灰色屋面及枯黄草地容易误分。树冠仅用于调整植被分布，无法据此确定每一株树的树种、树高或位置。硬地可能是道路、露台或停车场，不会单凭颜色给车辆增加路线。

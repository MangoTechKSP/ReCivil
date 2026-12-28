# 快速定位与地名数据

ReCity 在 `ReCity.dll` 中内嵌 2,025 个离线地点，包括 854 个城市和聚居地、1,171 个地标。城市表覆盖 202 个国家和地区代码，提供 26 种语言的名称。16 个都市圈收录 1,094 处地标，另有 77 处独立地标。所有地标都有英文、简体中文和繁体中文名称，其他语种的覆盖因地点而异。

## 搜索与移动

输入地名即可离线查找。可以混用不同语言，也可以用缩写。例如，`纽约 帝国大厦`、`Empire State Building` 和 `NYC ESB` 指向同一个地点。`五角大楼`、`五角大廈`、`Pentagon` 和 `ペンタゴン` 也能找到同一条记录。部分城市可展开查看周边地标。

北京收录 79 个离线地点，其中 24 处采用游戏内专属模型的坐标。搜索 `故宫` 会优先定位到三大殿，输入 `午门` 或 `内廷` 可分别定位到南、北两侧。鼓楼与钟楼、正阳门城楼与箭楼、国贸三期 A 座与 B 座也可以分别查找。支持用地标面板显示的译名检索，例如 `Beijing Bell Tower`、`Qianmen Archery Tower`、`China World Trade Center Tower 3B`。旧的 `北京鼓楼和钟楼` 和 `China World Trade Center Tower III` 仍可用，分别指向鼓楼和 A 座。

选择地点只会填入坐标。经纬度支持十进制度和度分秒。移动仅适用于地球，确认前请留意离地高度、附近载具和障碍物。目标点可能在建筑中心、水面或山坡上。地标表中的模型高度可用于提醒玩家留出空间，无法涵盖所有障碍物。移动将重置载具相对地表的速度，飞行中的飞机需要重新取得空速。

移动期间请保持正常时间倍率。插件用发起移动的载具和目标经纬度核对实际质心，连续约半秒误差在 2 米内才确认抵达。发生明显偏移时最多重新定位两次。切换载具会中止操作，同名飞机不会接管移动。启用 Physics Range Extender 时如果它正在处理已落地载具，请等其完成后再试。排查时可在 KSP.log 查找 `Earth transfer requested` 和 `Earth transfer verified`，后者包含实际海拔、位置误差和纠正次数。

离线查询在本机完成。只有手动选择在线搜索时，插件才会将搜索词发送至 [Photon 公共服务](https://github.com/komoot/photon#photon)。服务免密钥，适合偶尔使用，可能限流或暂时不可用。两次网络请求至少间隔 5 秒，单次最多返回 12 个地点，当前搜索会话在内存中缓存最多 32 组结果。在线查询独立于城市地图串流。

## 来源与许可

| 内容 | 数据来源与使用方式 |
|---|---|
| 城市名称和坐标 | [Natural Earth 1:10m Populated Places v5.1.2](https://github.com/nvkelso/natural-earth-vector/blob/v5.1.2/geojson/ne_10m_populated_places.geojson)，按其[公共领域说明](https://www.naturalearthdata.com/about/terms-of-use/)使用。生成脚本核验源文件的 SHA-256。 |
| 重点城市、补充城市、地标与译名 | [Wikidata 结构化数据](https://www.wikidata.org/wiki/Wikidata:Licensing)，按 [CC0](https://creativecommons.org/publicdomain/zero/1.0/) 使用。坐标取自 [P625](https://www.wikidata.org/wiki/Property:P625)。城市脚本记录条目编号和修订版本，地标清单保存条目编号。 |
| 专属模型坐标 | 172 条记录与 ReCity 常规地标对应。优先采用模型清单中的坐标，历史双塔不计入。比如[帝国大厦](https://www.wikidata.org/wiki/Q9188)对应 `ESB`，[五角大楼](https://www.wikidata.org/wiki/Q11208)对应 `Pentagon`。北京另补 8 个本地定位点，以 `GameData/ReCity/PluginData/Names.tsv` 扩充译名，国贸片区的轮廓数据见[北京国贸片区](beijing-cbd.md)。 |
| 在线结果 | © [OpenStreetMap 贡献者](https://www.openstreetmap.org/copyright)，按 [ODbL](https://opendatacommons.org/licenses/odbl/1-0/) 提供。在线结果不写入随插件发布的离线目录。 |

ReCity 的目录生成和检索代码按项目的 GNU AGPL v3 许可发布。原始数据沿用各自的许可。中文简繁转换在生成阶段使用 [OpenCC](https://github.com/yichen0831/opencc-python)，游戏内无需安装。

## 从源码重新生成

普通构建直接使用 `src/Places/Places.tsv` 和 `src/Places/Sights.tsv`，由 `src/Places/Places.targets` 压缩成程序集资源 `ReCity.Places.gz`。只在更新数据时需要 Python 和网络。以下命令在源码仓库根目录运行，建议使用 Python 3.10 或更新版本。

```powershell
python -m pip install requests opencc-python-reimplemented==0.1.7
python tools/Places/build.py --check
python tools/Places/build.py
python tools/Places/Sights/catalog.py build Checks/landmarks.csv
```

城市脚本加 `--check` 可只验证，附加 `--source 文件路径` 可使用本地的 Natural Earth GeoJSON。地标脚本按 `tools/Places/Sights/selection.txt`、`models.txt`、`other.txt` 和 `chinese.txt` 生成条目。它会复用 `tools/Places/Sights/cache/` 中的 Wikidata 响应。重新联网获取的数据可能随条目修订发生变化，提交前请核对差异。

重新生成后运行离线测试。测试面向 .NET Framework 4.7.2，涵盖坐标解析、度分秒往返、跨语言检索、城市关联和地点总数。

```powershell
dotnet build tools/PlaceTests/PlaceTests.csproj -c Release
./tools/PlaceTests/bin/Release/net472/PlaceTests.exe
```

# Beijing from the air

Search Beijing, Meridian Gate, Water Cube or China World Tower 3. Of 79 destinations, 24 use custom models. Start 750 m above ground or water to clear the skyline.

| Area | Highlights |
| --- | --- |
| [Qianmen to Tiananmen](beijing-axis.md) | Look north toward the memorial, monument and Duanmen. The square samples terrain beneath paving and a static flag on a roughly 30 m pole. [jtt.hunan.gov.cn](https://jtt.hunan.gov.cn/jtt/jjzdgz/wqzl/xxds/dszs/202105/t20210520_19335272.html) |
| [Forbidden City](beijing-palace.md) | Independent detail levels, shared elevations, mapped side courts and garden trees |
| Old city | Triple eaves on Drum Tower, grey brick Bell Tower and pitched roofs along long walls of small rectangular homes |
| [CBD](beijing-cbd.md) | CCTV, China Zun, 3A, 3B, Yintai, Jing Guang and Fortune |
| Olympic Park | Two cushion meshes, reflections and blue night glow opposite the stadium’s red bowl and steel ribbons |
| Temple of Heaven | Hall of Prayer for Good Harvests |

## Data and limitations

Six z14 tiles link Olympic Park and the old city. OpenFreeMap, © OpenMapTiles, © OpenStreetMap contributors. [© OpenStreetMap contributors](https://www.openstreetmap.org/copyright) · [ESA WorldCover](https://doi.org/10.5281/zenodo.7254221)
Zhang, Yecheng, Huimin Zhao and Ying Long (2024). July 1, 2023 footprints and estimated heights use median control offsets where matched. Simplification, deduplication and road, water and green-space exclusions leave 11,555 candidates across 33 tiles (206,205 bytes). Small home heights are area-limited. User clearances, landmarks and coverage masks still apply. [CMAB, Figshare v2](https://doi.org/10.6084/m9.figshare.27992417.v2) · [CC BY 4.0](https://creativecommons.org/licenses/by/4.0/) · [huggingface.co](https://huggingface.co/datasets/DannHiroaki/China-Building-Footprints-CMAB-Mirror/tree/main/beijing)
Disable imagery buildings to retain baseline maps and landmarks. Compressed footprints need no raw downloads. Positions, materials and heights are approximate. Clipped Voronoi cushions approximate reflection without interior refraction. Sol slopes differ from editor terrain.
Sources for the axis, towers, courtyards and Olympic venues [beijing.gov.cn](https://www.beijing.gov.cn/renwen/zt/pwzz/) · [wwj.beijing.gov.cn](https://wwj.beijing.gov.cn/bjww/362760/362770/1757494/index.html) · [ihchina.cn](https://www.ihchina.cn/Article/Index/detail?id=14729) · [arup.com](https://www.arup.com/en-us/projects/national-aquatics-center-water-cube/) · [zjw.beijing.gov.cn](https://zjw.beijing.gov.cn/bjjs/gcjs/sznj/zjcg/sz/10934391/2021020215501747435.pdf#page=45)

## Rebuild and verify

Install `tools/requirements.txt`. Run `python tools/pack.py --center 39.9518 116.393 --radius 1 --missing`, `python tools/cover.py` and `python tools/beijing.py`. The last verifies three SHA-256 digests. Run `tools/unity.ps1 -ReleaseChecks` for courtyards, exclusions, imagery, detail levels, heights and collapse geometry. Unity method `CityBuild.Beijing` exports day and night views to Checks.

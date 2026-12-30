# The Great Wall north of Beijing

This terrain-following scenery covers selected mapped stretches across Beijing and the adjoining parts of Hebei and Tianjin. It depicts an idealized Ming-style wall on the modern terrain. Preserved ramparts, foundations and unrepaired ruins all use the same masonry reconstruction. The routes span about **411 km in aggregate**, including branches and separate chains. They cover part of the [UNESCO Great Wall property](https://whc.unesco.org/en/list/438/).

| Landmark area | Latitude | Longitude |
| --- | ---: | ---: |
| Badaling | 40.3547801 | 116.0068569 |
| Huanghuacheng | 40.4141335 | 116.3320894 |
| Jiankou | 40.4543704 | 116.5002106 |
| Mutianyu | 40.4388505 | 116.5611249 |
| Jinshanling | 40.6784087 | 117.2351215 |
| Simatai | 40.6594399 | 117.2797299 |

These coordinates indicate watchtowers. Approach from above, since the markers are unsuitable for spawning a craft at ground level.

## Data and license

The distributed route database in [great-wall.tsv](https://github.com/MangoTechKSP/ReCivil/blob/v1.4.0-beta.16/GameData/ReCivil/PluginData/great-wall.tsv) is © [OpenStreetMap contributors](https://www.openstreetmap.org/copyright), available under the [Open Database License 1.0](https://opendatacommons.org/licenses/odbl/1-0/). This is a separate data license from the original code and procedural models. The editable derivative database is distributed in full as UTF-8 tab-separated text. Each row records WGS84 latitude, longitude and a tower flag of zero or one. Blank lines separate continuous chains.

The 28 December 2026 Overpass extract covers 40.22–40.78° N and 115.80–117.58° E. The selection uses named city-wall ways associated with the Great Wall, Badaling or Huangyaguan. It excludes several uncertain alignments, splits long gaps and stitches ways at unambiguous shared endpoints. Vertices closer than 1.35 m were consolidated. Chains shorter than 14 m were omitted. Defensive tower nodes and mapped structure centers were associated with wall vertices within 10 m, with a 16 m exclusion to reduce duplicates. The result has 410 chains, 27,117 route vertices and 1,214 tower markers. Short gaps, mapping errors, branches and incomplete sections remain possible.

## Construction and terrain

The [Beijing municipal guide to the Great Wall](https://english.beijing.gov.cn/travellinginbeijing/citytours/202012/t20201216_2166509.html), its [Mutianyu coverage](https://english.beijing.gov.cn/travellinginbeijing/citytours/202510/t20251013_4221332.html) and the [Mutianyu scenic area](https://en.mutianyugreatwall.com/article/4R42tDIMY9w) informed the geometry. The original models use battered stone footings, warm gray brick courses, a 5.3 m wide deck, two rows of crenellations, stair flights on inclines, arched tower recesses and occasional tiled rooftop shelters. Dimensions and tower variants are visual interpretations. Individual towers have no surveyed floor plans or interiors.

The route stream works independently of the city atlas. Each section uses a local tangent frame. Adjacent sections share join directions and terrain heights. The controller samples the centerline and both edges at intervals up to 12 m, raises the foundation to the highest of those samples and extends the footings below it. This adapts the model to installed terrain without writing to terrain data. Extremely steep slopes and coarse terrain can still expose seams or bury masonry. Mapped tile clearances help keep generated scenery out of the wall corridor. The wall is visual scenery with no walkable collider.

Normal mode retains at most 72 sections within 5.5 km and lite mode retains at most 38 within 3.2 km. At most one section is uploaded per frame. Samples are shared across detail changes. Distant sections lose the individual merlons, stair risers and fine stonework. The editor validation checks route spacing, tower and chain totals, cumulative length and representative near and distant mesh budgets.

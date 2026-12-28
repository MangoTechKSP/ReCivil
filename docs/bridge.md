# Brooklyn Bridge

`Unity/Assets/City/NYBridge.cs` generates BrooklynBridge. The road system handles approaches.

## Placement

Averaged trunk centerlines on z14 tile 4824-6160 give 1,053.77 m at 136.26° on WGS84. Towers are symmetric about the midpoint. Allow metre-scale error. [© OpenStreetMap contributors](https://www.openstreetmap.org/copyright)

| Point | Latitude | Longitude | Local X (m) |
| --- | ---: | ---: | ---: |
| Manhattan anchorage | 40.7091253 | −74.0006561 | −526.6182 |
| Manhattan tower | 40.7072811 | −73.9983369 | −243.1542 |
| Midspan | 40.7056991 | −73.9963476 | 0 |
| Brooklyn tower | 40.7041171 | −73.9943583 | +243.1542 |
| Brooklyn anchorage | 40.7022727 | −73.9920395 | +526.6182 |

The 1,595.5 ft main span has 135 ft clearance. `Landmark.BrooklynRoad(x)` uses a parabola with tangent approaches, 41.148 m underside and 43.948 m roadway at center, falling to 18.63 m. [nyc.gov](https://www.nyc.gov/html/dot/html/infrastructure/brooklyn-bridge.shtml)

Side spans measure about 930 ft. Towers rise 84.3 m and span 42.7 m at water level. Four 10.28 m openings use intersecting 46 ft arcs with detailed masonry and buttresses. [historicbridges.org](https://historicbridges.org/bridges/browser/?bridgebrowser=newyork%2Fbrooklyn%2F) · [structuremag.org](https://www.structuremag.org/article/the-brooklyn-bridge-masonry-1860-2019/)

## Deck

+X points to Brooklyn, +Z upstream. Arches span absolute Z of 2.60–12.88 m. Three lanes south, two and a two-way cycle track north. A raised 3.2 m promenade splits at towers. Four cables carry hangers and stays.

Flagpoles reach 96.1 m ASL. Distant geometry reduces 104 segments to 32 with crossed cable cards and sparse lights. Emissive materials replace individual lamps. No load, tide or vibration simulation.

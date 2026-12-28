# Frankfurt Main Airport • EDDF

The airport model in `TerminalEDDF.cs` uses a local origin at **50.0410000° N, 8.5730000° E** in metres east and north of the origin, with Y zero at the finished apron. The detailed model covers the north and south terminals and the station.

## Integration and masks

The repository terminal archive has 20 rows for EDDF and the boarding path archive has none. The model replaces 19 of the 20 records. The separate general aviation building w158375621 remains in the archive layer. Several north-wing row centroids lie outside their concave silhouettes, so the replacement uses stable identifiers. The site mask tests 36 building and upper-level outlines including the T3 check-in roof, both towers, the transfer bridge and the station. It preserves the voids of the two terminal relations. The nearest intersection of each mapped gate approach with a passenger wing was used to infer 44 short gate arms only in the detailed tier. These paths are visual approximations. No airport route is modified.

| Feature | Local location or extent | Interpretation |
| --- | --- | --- |
| Main tower | −1066.95, 483.35 | 70 m high, rectangular shaft with exterior stair, technical floor, diagonal props, watch deck and flared sixteen-panel cab |
| South apron tower | 557.17, −1101.47 | 69 m, rectangular projecting control room. The 69 m tag on w942640217 belongs to its tower, not the length of Pier H |
| Check-in canopy | 606.85, −1320.38 | 203.97 × 116.19 m. A 6.72 m platform carries the entrance. A separate dark overhanging roof tops out at 25.78 m before equipment |
| Station | −316.58, 1297.30 | Tapered rail building with open lower structure, stepped cylindrical ends, deep girders and two vaults divided by the transfer crossing |
| Outer model | east −1099.68 to 1332.48 m, north −1498.39 to 1413.51 m | Includes bridge feet and projecting gates. Use the component masks instead of blocking this whole rectangle |

The closed shell contact diagnostic produces four independent ground-contacting assemblies. They are the south terminal, the connected north terminals and rail station, the first-class terminal and the DFS control building. Airport grading, pavement geometry, airport lights, trains, vehicles, runtime flight operations and collisions remain outside this model. The two rail and road spans represent the immediate terminal approaches. There is no simulation of remote traffic or internal concourses.

## Evidence for the shapes

* The [Fraport Terminal 3 press kit](https://www.fraport.com/en/newsroom/press-kit/press-kits/terminal-3.html), [architect's design account](https://kleihues.com/airport-frankfurt-am-main/?lang=en) and [Fraport construction photograph](https://www.fraport.com/content/dam/fraport-company/images/geschaeftsfelder/bau/bildergalerie/AM_07_2023__M__1877%20c.jpg/_jcr_content/renditions/original.image_file.1800.1013.0%2C94%2C1800%2C1107.file/AM_07_2023__M__1877%20c.jpg) establish the deep dark canopy, inclined glazing, recessed entry, independent columns, raised V-frame traffic deck and massing of G, H and J. [Fraport's tower photographs and description](https://terminal3.frankfurt-airport.com/en/piers-h-and-j/under-control-at-all-times) distinguish the locally tall apron tower. Panel banks, support sections, parapets, air-handling units and the exact rooflight rhythm are inferred. The 18 m roof tag is interpreted as a relative scale above departures.
* The [T1 architects](https://netzwerkarchitekten.de/en/projekte/terminal-1/) document the covered approach. The [A+ engineering photograph](https://www.schuessler-plan.de/abbildungen/v4/col_12/Frankfurt_Flughafen_Schuessler-Plan_Flugsteig_A_plus__21__1601971212_4121.jpg) shows the extending gate rooms, dark screen and station behind. The [station facade contractor](https://www.yuanda-europe.com/en/projects/the-squaire/) describes the rounded exterior over the railway. The model uses the broad profiles and grouped floors. Interior structure, windows, equipment and atria are simplified.
* The [Terminal 2 project reference](https://plo.fr/wp-content/uploads/2014/03/FRANKFURT-FLUGHAFEN.pdf) and visible roof pattern informed the five glazed crests. [Fraport closed T2 to passengers on 9 June 2026 for refurbishment](https://www.fraport.com/en/newsroom/press-releases/2026/q2/terminal-2-closed-for-refurbishment-starting-today.html). The existing exterior remains modeled on w34852292 and w34852314, with reconstructed end wings, even though the current repository does not classify those as terminal rows. No passenger operations are implied.
* [DFS](https://www.dfs.de/homepage/en/company/dfs-the-company/history-and-vision/2011/) and [PUL engineers](https://www.pul-ingenieure.de/flughafen-tower-frankfurt/) informed the main controller silhouette and height. Exact stair flights, glass inclination and technical floor sections are visual estimates.
* Horizontal plans and metadata derive from the repository archives and additional © [OpenStreetMap contributors](https://www.openstreetmap.org/copyright), ODbL. Supplementary footprints include w1574201552, w1574201565, w1574201566, w1339147186, w1569535300, w1569570505, w942640215, w129836215, w643536706, w158528588, w1307457494, w34852292, w34852314, w4742746 and w1571764456. [Esri World Imagery](https://server.arcgisonline.com/ArcGIS/rest/services/World_Imagery/MapServer) informed roof proportions and road-facing orientation. No reference photographs or tiles are embedded in the model.

## Hand-placed planting

Three low beds sit inside mapped grass polygons. Each uses a circular planting area and excludes tall trees. Distances below are in metres from each centre.

| OSM grass | East | North | Radius | Boundary | Nearest road, path or rail centre | Closest detailed mesh projection |
| --- | ---: | ---: | ---: | ---: | ---: | ---: |
| w1111048082 | −646.83 | 1079.85 | 3.6 | 8.19 | 10.29 | 62.13 |
| w315374579 | 1012.88 | 1311.52 | 3.8 | 8.61 | 9.90 | 26.14 |
| w1503345247 | 748.24 | −1538.35 | 3.1 | 6.94 | 9.00 | 118.12 |

## Verification of the terminal model

| Mesh | Triangles | Vertices | Estimated buffers | Median of seven warm CPU builds |
| --- | ---: | ---: | ---: | ---: |
| Detailed | 164,250 | 345,578 | 16.38 MiB | 135.20 ms |
| Flight | 18,718 | 39,466 | 1.76 MiB | 15.04 ms |

These are local, CPU-only batch builds during concurrent work. Buffer estimates assume 44 bytes of vertex streams and 16- or 32-bit indices. They exclude temporary allocations. Build times do not measure in-game frame time. The geometry audit checks deterministic vertices, normals, winding, nonzero area, orientation after rotation and translation, and landmark coverage. Maximum placement error was 0.00037 m. The contact audit found no duplicated triangles at millimetre precision, and no detached component when testing closed primitive bottoms with a 7 cm tolerance. It does not prove all internal interfaces are watertight or test renderer culling.

The projected triangle audit compares both levels with four mapped runway centre lines minus their half widths, and with 611 taxiway ways. Minimum runway-edge distance is 342.92 m at 07R/25L. Minimum taxiway centre-line distance is 31.72 m at w207308533. This is a scenery overlap test with map-derived data and no operational assurance.

With the retained general aviation building included, the two terminal batches contain 164,372 and 18,728 triangles. The combined airport geometry and terrain integration are checked separately. See [airport coverage](airports.md).

# Forest density at close range

## Colour at the draw limit

Tree yaw used to influence both colour variation and how long a tree remained visible. The last trees in view tended to have warm leaves. Where a bundled forest or mangrove cover cell supplies the trees, the palette now uses a permutation of the yaw sample. The draw distances, coordinates and number of trees are unchanged by this colour adjustment. Placed trees, inventory points and ortho-based planting keep their original colours.

For the farthest tenth of two procedural layers, the difference from the full layer mean fell from about 34–35 signed palette units to less than one in both Pudong and the Cape area. The Pudong fixture used level terrain. These are model palette values before lighting. They do not measure colour temperature or final screen colour.

## Mountain ridges

A six-metre slope probe can cross a ridge onto a flatter terrain cell. In mapped mountain forest, the generator checks the local bilinear slope at each eligible root inside a potential cliff cell. It rejects slopes above 45° in this pass. This affects placement at generation time only.

Of 856,200 roots in 34 mountain samples, 17 in Yosemite and five on the Olympic Peninsula failed the new check. All other poses stayed fixed. Two repeated CPU comparisons measured 0.83% and 1.60% additional work for tree scattering. This is a placement rule for the simulated terrain. Real trees can grow in rock fissures.

## Close stands

Full detail uses extra short-range trees where the offline canopy measurement exceeds 65% in an existing forest interior. The probability increase reaches its full strength at 90% cover and retains at least 40% of the previous chance of a gap. Candidate points, random seeds and the distant layer are unchanged. Each additional accepted tree consumes memory and rendering work.

The local `climate.rcc` and `canopy.rct` supplied the actual map samples. Eight z14 tiles were deliberately selected for high coverage within 24 tiles of each seed coordinate. The tests used a flat synthetic 42 m elevation and a 100 m wide clearance through the tile centre. These results characterize the dense end of the distribution. They are not worldwide averages.

| Metric | Before | After | Change |
|---|---:|---:|---:|
| Stems, eight dense tiles | 322,065 | 349,144 | +8.408% |
| Mean projected crown-envelope estimate | 67.089% | 70.214% | +3.125 percentage points |
| Stems in horizontal range of tile centre, summed | 218,152 | 226,321 | +3.745% |
| Estimated triangles within those ranges | 6,684,454 | 6,969,164 | +4.259% |
| Stems on 73.35% transition tile | 36,928 | 38,187 | +3.41% |
| Stems on 37.95% low-cover tile | 12,708 | 12,708 | 0% |

Every original record stayed in its original order, including position, scale, yaw, near and distant mesh IDs and layer. Every new record was short-range infill on class-10 land above 65% measured cover. The number of canopy groups did not change in the eight sampled tiles. Nearest new stem to a neighbour was 3.478 m, to a tile edge 7.843 m and to the runway centre 55.420 m. All tested roots passed the existing 47 m runway-centre exclusion. Tests also exercised a municipal tree and an ortho-masked quarter of the tile. Low-cover, missing RCT, explicit cover, mangrove, sparse mode, lower complexity, distant, underwater, high-altitude and steep fixtures were byte-identical. Repeating the Amazon tile reproduced the same output.

The cover estimate uses equal-area discs for the convex hull of each emitted near-model crown above 3 m. The 1 m raster samples two 320 × 640 m plots avoiding the runway and its immediate margin. It is a geometric proxy for closure. It does not resolve leaf transparency, perspective, occlusion or gaps inside each crown. Range estimates use all directions and horizontal distance at the tile centre with a simplified 109 m LOD split. They do not model view-cone culling, draw submissions, FPS or memory allocator overhead.

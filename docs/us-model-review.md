# Chicago and New York model review

Seven towers now use the same principal setbacks, support profiles and roof heights in the near and distant meshes. The four survey specialists keep their OpenStreetMap IDs, site coordinates and survey reservations. All dimensions below are in metres unless marked otherwise.

## Chicago

* **Willis Tower** uses nine 22.86 m square tubes. Reading west to east, the roof elevations are 267 / 355 / 203 in the south row, 442 / 442 / 355 in the middle row and 203 / 355 / 267 in the north row. This preserves the five-tube cross above level 66 and the two top tubes supporting the antennas. The [Skydeck teacher guide, page 8](https://theskydeck.com/wp-content/uploads/2023/10/The-Hows-Whats-and-Wows-of-Willis-Tower-A-Guide-For-Teachers.pdf.pdf#page=8) gives the cutoff sequence. The 527 m mesh height includes the taller antenna.
* **150 North Riverside** (`OSM330879260`) retains the surveyed upper plate, about 75 m north to south and 38 m across. The ground plate contracts across the rail corridor to 30% of the upper area. Inclined steel members connect the narrow spine to the transfer belt near the eighth floor, following [MKA's description of the structure](https://www.mka.com/projects/150-north-riverside/). The 7.2 m and 34.4 m junction heights are modeling estimates.
* **Chase Tower** (`OSM230613007`) has projecting service cores at the east and west ends. The north and south elevations sweep inward between the [published floor areas of approximately 55,000 and 29,000 square feet](https://fraser.stlouisfed.org/files/docs/publications/nfr/commercialwest/commercialwest_19650109.pdf#page=19). A fourth-degree curve interpolates between the two areas. The core dimensions and curve are approximations.
* **Aon Center** (`OSM64388609`) follows its surveyed corner returns. Fourteen V-shaped piers per broad face stand in front of dark glass, with a flat stone coping at 346 m. The [Chicago Architecture Center](https://www.architecture.org/online-resources/buildings-of-chicago/aon-center/) describes the white granite cladding and perimeter tube. The [CTBUH façade study, page 10](https://global.ctbuh.org/resources/papers/download/3632-dynamic-interrelationship-between-the-evolution-of-structural-systems-and-facade-design-in-tall-buildings.pdf#page=10) documents the V section and approximate spacing.

## New York

* **3 World Trade Center** has a trading-floor terrace at 62.48 m, a south shoulder at 218.85 m and a north shoulder at 284.99 m. The central volume continues to the existing 328.88 m crown. Separate K braces flank the glazed central bays and turn around the four corners. [RSHP](https://rshp.com/projects/office/3-world-trade-center/) documents the three terrace elevations, shoulder orientation and external frame. The brace spacing and landscaping are illustrative.
* **40 Wall Street** uses the six-corner simplification of polygon 77845 from [NYC Building Footprints](https://data.cityofnewyork.us/Housing-Development/Building-Footprints/5zhs-2jue) in the existing local frame. The rear wing continues along Pine Street, then steps back above the limestone base. Four triangles close each concave roof without covering the missing southwest corner. The upper wing setbacks are estimates.
* **The Spiral** (`OSM1021580375`) follows the four surveyed street edges. Successive strips are cut from the occupied floor plates to form 60 planted decks above the podium. Each completed side moves the glass line inward for all higher floors. [BIG's design description and photographs](https://big.dk/projects/the-spiral-4456) and [WSP's structural account](https://www.wsp.com/en-us/projects/the-spiral-how-to-enjoy-the-great-outdoors-at-1000-feet) informed the design. The three circuits, deck widths, planting and floor spacing approximate the built arrangement.

## Offline verification

An isolated .NET build produced these counts from CPU mesh buffers. The final test loaded all seven entries from `Landmark.All` and used `Landmark.Build` with the catalog heights. Each pair reached the listed height. All 14 meshes stayed below 16,000 near and 5,000 distant triangles, with finite coordinates and zero degenerate triangles.

| Landmark | Height (m) | Near triangles | Distant triangles |
| --- | ---: | ---: | ---: |
| Willis Tower | 527.00 | 1,470 | 520 |
| 150 North Riverside | 229.00 | 1,591 | 655 |
| Chase Tower | 260.00 | 9,872 | 1,160 |
| Aon Center | 346.00 | 1,010 | 346 |
| 3 World Trade Center | 328.88 | 5,039 | 947 |
| 40 Wall Street | 283.00 | 5,226 | 374 |
| The Spiral | 314.40 | 11,276 | 2,372 |

Independent checks on each mesh confirmed all nine Willis roof centres, the three WTC terrace planes, the 30% Riverside plate ratio, the two Chase plate areas, 56 Aon piers and 60 Spiral deck levels. At 40 Wall Street the 28 m roof cap measured 3,055.5 m². Its intersection divided by union with the supplied six-point outline exceeded 99.999% in both meshes. That comparison excludes ornamental projections and applies to the simplified outline.

CPU projections were inspected from two near angles and one distant angle. This check covers geometry and vertex colours. It does not verify in-game shaders, terrain placement or transitions between detail levels.

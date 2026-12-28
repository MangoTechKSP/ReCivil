# Amsterdam Airport Schiphol (EHAM / AMS)

The three departure halls, station, piers, elevated kerb and towers form a single exterior model. It replaces 26 mapped rows. The three open paths at G stay in the survey layer and meet the model at their original endpoints. Other buildings outside this set retain their surveyed footprints.

## What informed the geometry

- [Schiphol's gate guide](https://www.schiphol.nl/en/services/schiphol-lounges/) and the repository survey establish the shared three-hall campus, split D, branching F and the low-cost H/M arm. The model preserves the plan outlines, raised corridors, spaces below the piers, end profiles, rooftop galleries, lifted departure deck and road-facing shelters. Rooflight runs and service galleries were traced visually against [Esri World Imagery](https://server.arcgisonline.com/ArcGIS/rest/services/World_Imagery/MapServer). The distant tier keeps the split piers, primary folds, planted roof, elevated kerb, tower silhouettes and all seven fixed A boarding rooms.
- Benthem Crouwel's [Plaza and Station](https://www.benthemcrouwel.com/projects/schiphol-plaza-station) and [Departure Hall 1](https://www.benthemcrouwel.com/projects/redevelopment-departure-hall-1-schiphol) informed the gently arched triangular planted roof, raised triangular skylights, diagonal steel-and-glass eave, green branching supports and glazed transfer halls. Seven mapped shelters and eight glazed kerb canopies stand separately.
- [Schiphol's project update](https://www.schiphol.nl/en/projects/all-schiphol-projects/project-new-pier/) and [handover announcement](https://nieuws.schiphol.nl/bouw-nieuwe-a-pier-afgerond-schiphol-bereidt-pier-voor-op-eerste-reizigers/) distinguish December 2026 building delivery from the planned April 2027 passenger opening. The model represents the completed shell. The [airport's exterior photograph](https://images.ctfassets.net/biom0eqyyi6b/1O3y58DgJJzgtu3H7ibyLm/4fe9eff1463469298eda469b9e513167/Voortgang_nieuwe_pier_01.jpg), [second construction view](https://images.ctfassets.net/biom0eqyyi6b/01zdHoAPrrxIgm7n1DLOL8/ba850a865118455b5e2c47a35a97d670/Voortgang_nieuwe_pier_03.jpg), [structural engineering account](https://www.watermangroup.com/project/schipol-airport-pier-a/) and [mapped pier footprint](https://www.openstreetmap.org/way/688456458) guided the stepped glazed north head, open supports, seven pairs of sloped and level gate passages, recessed ground-floor service rooms and photovoltaic array. The simulated panels occupy about 4,000 m² in fourteen grouped banks.
- The [airport's tower history](https://www.schiphol.nl/en/blog/take-a-peek-inside-the-schiphol-tower/), [airport photo](https://images.ctfassets.net/biom0eqyyi6b/rd3hQLgD1YbeUfQoQ8tpz/f8cb2aa87f4fb3a9077c66a55ef1f78f/Toren_blog.png) and [1991 engineering description](https://www.cementonline.nl/artikelen/verkeerstoren-schiphol) identify Centre tower. The concrete shaft carries a double taper with returns, recessed ring glazing, radial ribs, service arm, splayed octagonal cab and radome. The old rooftop cab is a separate 35 m landmark. The historic 93.5 m walkway in the engineering account could not be verified in the modern aerial image, so it is absent. The remote Polderbaan tower is outside this model.
- Plans and supplemental outlines are © [OpenStreetMap contributors](https://www.openstreetmap.org/copyright), under the ODbL. Source rows come from tools/airport-data/terminals.tsv.gz and bridges.tsv.gz. Additional OSM geometry includes w688456458, [Centre base](https://www.openstreetmap.org/way/516989638), w515330419–421, w515354374, w241077084, w515330414–418 and shelters w1172528203–206, w1172528210–211, w1450228304. The model and renders contain no external photo textures.

## Accuracy and scope

The two tower heights and main plan outlines follow the mapped parts. Upper frusta, camber, service equipment, facade subdivisions, mullions, office cores, truss spacing and heights without reliable source values are visual estimates. The 76 near-only boarding arms on B, C, D, E and G are inferred from mapped parking-position ends. They show the structural rhythm of the apron and stop short of the stands. They are static scenery. Their angle, exact reach, parking positions and servicing equipment can differ from a particular operating day. No animated gate operation, traffic simulation, new collision meshes, underground platforms or changes to runways are included. The access deck stops at the airport model boundary. Generic roads and adjoining parking structures remain independent.

## Land-side planting

The following are conservative circular planting areas inside surveyed grass polygons. All distances are metres. Keep the traffic island low. Shade trees belong only in the park-side patch where the surrounding scenery permits.

| OSM way | East | North | Use radius | Grass edge | Nearest mapped road or path axis | Nearest projected custom mesh |
|---|---:|---:|---:|---:|---:|---:|
| [1068355414](https://www.openstreetmap.org/way/1068355414) | 42.37 | −131.60 | 6.3 | 8.94 | 15.36 | 23.02 |
| [100450879](https://www.openstreetmap.org/way/100450879) | −286.07 | −67.29 | 5.3 | 8.11 | 20.56 | 187.73 |
| [205752625](https://www.openstreetmap.org/way/205752625) | −330.19 | 43.50 | 3.1 | 5.49 | 6.61 | 95.26 |

## Checks and review

The isolated .NET CPU test uses the repository Geometry.cs and Unity value types without launching Unity or KSP. The audit used seven warmed builds on a shared machine. Packed payload estimates assume 44 bytes per vertex and the appropriate 16- or 32-bit indices. They exclude managed list capacity, terrain, survey scenery, collision and GPU driver overhead.

| Tier | Triangles | Vertices | Packed buffers | Median CPU build |
|---|---:|---:|---:|---:|
| Near | 114,686 | 242,930 | 11.51 MiB | 108.01 ms |
| Distant | 12,986 | 27,630 | 1.23 MiB | 11.43 ms |

Both tiers passed determinism, transformed placement, finite unit normals, positive winding, nonzero area, tower height and coverage checks. Maximum observed placement error was 0.14 mm. Clearance checks found no repeated triangles at millimetre precision. The three G path joins are within 3.3 cm and the additional stand centrelines stay at least 17.61 m apart. All twelve longitudinal rooflights lie inside their pier plans. A separate triangle contact test closes the omitted undersides of standard solid primitives in test memory, then checks separating axes using 7 cm tolerance. Both models have nine groups touching the ground, comprising the main campus, the Centre tower and each of seven shelters. This is a contact check, without live terrain or dynamic physics.

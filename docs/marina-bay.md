# Marina Bay Sands, Singapore

The waterfront is made up of eight separately streamed landmarks. The original `Sands` and `ArtScience` destinations keep their positions. Six additional destinations identify the event halls, shops and floating pavilions. Each has its own perimeter and distance model.

## Hotel and SkyPark

The three 55-storey towers turn successively along Bayfront Avenue. On the bay side, glass fins project from flat curtain walls. On the garden side, planted balcony bands follow the curved tower legs. A transfer zone at level 23 ties each pair of legs together. The inter-tower atria have vertical west walls, folded east glazing and roof trusses that descend toward the north. The two sets of trusses range from 47 m to 27 m in the engineering sections. The model interpolates their intermediate heights and includes the south entrance canopy. See [Arup's hotel and atrium sections, pp. 17–23](https://www.arup.com/globalassets/downloads/arup-journal/the-arup-journal-2012-issue-1.pdf#page=17) and [Safdie Architects' exterior views](https://www.safdiearchitects.com/projects/marina-bay-sands-hotel-and-skypark).

The roughly 340 m SkyPark was sectioned along its curved plan. Its underside gets shallower toward the observation deck beyond the third tower. The cantilever dimension of 67.7 m on the [steelwork drawings](https://www.jisf.or.jp/en/activity/sctt/documents/SCTT34.pdf#page=5) is measured from the support line. The projection past the visible cladding is shorter. The infinity pool follows a separate outline. The hotel keeps its 207 m catalogue height. Roof gardens, loungers, restaurant visors, lift overruns and bearing positions are visual estimates.

## Museum and waterfront

The [ArtScience Museum drawings and photographs](https://www.safdiearchitects.com/projects/marina-bay-sands-artscience-museum) show ten unequal gallery shells, dark openings at their tips and an open rain collector. Separate curved faces form each upper and lower surface. Ten inclined perimeter columns surround the crossed inner supports. A shallow pool, footbridge, stepped edge and glass entrance sit below them. The model uses the [museum's 60 m published height](https://static.prnasia.com/pro/media/201603/mbs/Fact%20Sheet%20-%20ArtScience%20Museum.pdf#page=1). [Arup's account, pp. 48–50](https://www.arup.com/globalassets/downloads/arup-journal/the-arup-journal-2012-issue-1.pdf#page=48) gives approximately 62 m. The petal sections are fitted to the mapped tips and the published views. Individual tip elevations and the dimensions of the entry pavilion are estimates.

The convention centre, casino and theatre have three separate fan roofs. The mapped roof parts supply 17, 14 and 13 individual bays. Their taper and height vary along each fan. The [retail galleria](https://www.safdiearchitects.com/projects/marina-bay-sands-public-realm-and-retail-galleria) has a curving glazed spine and two crossing vaults. A cut in the waterfront elevation leaves the 70 ft (21.34 m) [Rain Oculus](https://nedkahn.com/portfolio/rain-oculus/) open to the sky. Its basin appears in the detailed model.

The north [Crystal Pavilion](https://www.safdiearchitects.com/projects/marina-bay-sands-crystal-pavilions) has inclined panes, a folded roof and a recessed entrance. The south island reflects its later conversion to [Apple Marina Bay Sands](https://www.eocengineers.com/projects/apple-marina-bay-sands-421/), with a 30 m spherical glass dome, horizontal shading rings and a crown opening. Each pavilion has a separate promenade connection. Foundation depths, pier slopes, glass subdivisions, rail spacing and finish colours are estimates. The underwater galleries and changing water displays are omitted.

## Apple Marina Bay Sands

The dome uses ten narrow meridians, eleven circular transoms and a separate array of twenty internal sunshades. A glazed oculus opens through the ring array. [Apple's store photographs](https://www.apple.com/newsroom/2020/09/apple-marina-bay-sands-opens-thursday-in-singapore/) document the shaded sales floor, perimeter trees, timber tables and Forum wall. [Eckersley O’Callaghan](https://www.eocengineers.com/projects/apple-marina-bay-sands-421/) shows the steel connections and baffle sections. The [Institution of Structural Engineers](https://www.istructe.org/structural-awards/projects/2021/apple-marina-bay-sands/) gives a 30 m diameter and a 17 m tall glazed shell. The published structure uses 114 shaped glass panels. The mesh subdivides the surfaces to follow the curve and treats the entry lights separately.

The model retains the existing 19 m catalogue apex. The glass starts 2 m above the water datum. The 2.18 m sales floor and individual furniture locations are estimated. The mitred bridge rises from 1.23 m to the floor at a maximum tested grade of 2.33%. The platform, pier spacing, entrance arrangement and sunshade pitches are visual approximations. The underwater retail tunnel is omitted. At near range the separate transparent glass pass reveals the room and baffles. At long range an opaque glass substitute retains the silhouette and a reduced sequence of illuminated rings.

The isolated WARP proofs use actual exported geometry and material code with fixed environment lighting. They omit the game sea surface, so the exterior shots expose the underwater foundation and piles. The near and distance meshes have 19,713 and 3,194 triangles respectively. A model save and reload, crown and side sweeps, both damage simulations, a raised-terrain water datum test and per-vertex blackout comparisons passed.

## Placement and overlap

The plan uses local metres at 1.28340° N, 103.86065° E. Its longitudinal axis runs 67° counterclockwise from east and its transverse axis points toward the bay. The hotel and museum use local terrain samples. The three halls share the galleria's datum. Both water pavilions use mean sea level. Pier pile lengths extend below water to hide local variations. Ground-level entrances are inset around mapped streets.

Plan data © [OpenStreetMap contributors](https://www.openstreetmap.org/copyright), available under the Open Database License. The table identifies the main features used to draw the buildings and reserve their local footprints. A prefix of `w` identifies a way and `r` a relation.

| Landmark | Source features | Nominal height | Streaming radius |
| --- | --- | ---: | ---: |
| Sands | w116801004, w172307472, w172307471, w116800998, w251802411, w827847308–309, w116801005, w175957736 | 207 m | 206 m |
| ArtScience | w261191086, w827855854 | 60 m | 61 m |
| SandsExpo | w172014440, w827847264–280 | 36 m | 142 m |
| SandsCasino | w172014442, w827847281–294 | 35 m | 109 m |
| SandsTheatre | w172014438, w827847295–307 | 34 m | 101 m |
| SandsShoppes | r2298319, w172307481 | 26 m | 304 m |
| BayCrystal | w172013197, w1173004261 | 22 m | 50 m |
| AppleBay | w821764692, w1173004262, w821764693 | 19 m | 47 m |

The radii bound the geometry for loading. Building overlap tests use east/north polygon edges and containment, preserving the concave turns in the galleria and the open courtyard. The survey shapes are private to those tests. The eight named buildings are the only catalogue entries for this model. The mapped bridge segments end at the site boundary. Their continuations through the gardens belong to the surrounding city.

## Geometry checks

| Model | Detailed triangles | Distant triangles |
| --- | ---: | ---: |
| Hotel and SkyPark | 63,908 | 4,776 |
| ArtScience Museum | 32,367 | 3,675 |
| Expo | 9,444 | 1,196 |
| Casino | 7,176 | 896 |
| Theatre | 6,988 | 956 |
| Galleria | 25,770 | 2,240 |
| North pavilion | 5,390 | 324 |
| South dome | 7,964 | 1,336 |
| **Total** | **159,007** | **15,399** |

The meshes contain 332,709 detailed and 34,431 distant vertices across the eight sites. The isolated CPU test built each site five times after warm-up. The sum of the individual median construction times on the test machine was about 165 ms for all detailed models and 17 ms for all distant models. These figures measure mesh construction only. They exclude terrain sampling, upload and drawing.

The isolated checks covered repeatability, placement after translation, radius, height, zero-area triangles, unit normals and agreement between normals and winding. The two atrium sections measured 43.8 m and 30.1 m under the open spans to the SkyPark. The Garden Bay Bridge soffit was 11.31 m above the model datum at the street crossing. Vertical probes checked the museum opening, the open Rain Oculus, the pool, the two pavilions and each fan roof.

Both detail levels cleared 198 mapped surface-road segments in the local model at a common base elevation. The test used 4.20 m wide service corridors and 6.28 m wide through-road corridors from 0.32 to 4.60 m above grade. It excluded underground, indoor and tunnel segments. The measurements describe the generated geometry on a test plane. Actual terrain and water levels can change clearances. CPU elevations show the foundation skirts and piles that normally sit below ground or water.

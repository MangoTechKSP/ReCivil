# Beijing Capital T3

The model uses the centre of T3D at 40.0657317° N, 116.6074789° E as its local origin. A seven-degree rotation aligns the concourses. The three halls replace the mapped components of relation 8476282. Their passenger walkways replace 128 paths, leaving 14 other terminal records and 11 separate paths. The station dome follows way 121364869. The long C20 route also restores a connection at C19.

The eight apron surfaces, 25 service lanes, elevated roads and passenger bridges are visual. They do not add spawn points, colliders or vehicle routes.

## Evidence and interpretation

- [Foster + Partners drawings, project notes and original photographs](https://www.gooood.cn/beijing-international-airport-by-foster-partners.htm) informed the master plan, roof plan, long section, cross sections and entrance sequence. Ma Wenxiao's aerial provided the comparison for the paired Y halls, green parking roof, rail dome, loop and approach. Nigel Young's exterior, roof, facade and entry photographs informed the gold fold, tapered red columns, double-height curtain wall, ridged scale lights, bridge trusses and projecting soffit.
- [The design team's published description](https://www.archdaily.com/1339/beijing-airport-foster-partners) documents the continuous undulating profile, the rise above the principal spaces, the tapered edges and the southeast-facing daylight system. The raised glass planes fall toward the south along the rotated site axis. Their precise azimuth, ridge height and framing are visual estimates.
- [Beijing's construction acceptance record](https://zjw.beijing.gov.cn/bjjs/kjcxytg/jzyxjsyysfgc/ysgs/743807692/index.shtml) gives the southern hall's approximate 953 × 765 m building plan, 45 m maximum roof height, 180,000 m² roof projection, 26 boarding corridors and 155 skylights. The pre-opening name of the southern building was T3A. [CAAC's 2007 construction account](https://www.caac.gov.cn/XWZX/HYDT/200706/t20070608_19384.html) describes the three original names and the relative positions. [The handover account](https://news.sohu.com/20080524/n257057054.shtml) records the change to C, D and E and the middle building's 385 × 108 × 26 m dimensions.
- The outer roof edges follow the mapped aerial outlines. They include projecting eaves beyond the nominal building dimensions. The southern footprint and north V are different measured curves. The three buildings have independent paired gallery slots and angled ends. The 28 m central wells contain a lowered service spine. The full-size taxi gaps between buildings stay clear.
- The 155 pierced southern skylights and 26 fixed southern bridge roots match the acceptance record. The corresponding 16 and 159 lights on D and E follow the roof plan and photographs and are estimated. The mapped gate graph gives 26, 10 and 33 fixed corridor groups for C, D and E. The classification of 123 fixed pieces, 118 final moving pieces, their heights, supports, cabin diameters and junction fittings is inferred from that graph and exterior images. All pathways are static.
- Station and roadway elevations, approach tapers, finishes, entry doors, interior-looking glass, landscaping and illumination details are visual reconstructions. The covered link passes below the departures deck and above the lower road. The two arrival ramps and rail viaduct terminate at the south edge of this standalone approach study. There is no simulated interior or functioning baggage system.

## Data and licence

Map geometry © [OpenStreetMap contributors](https://www.openstreetmap.org/copyright), available under [ODbL 1.0](https://opendatacommons.org/licenses/odbl/1-0/). Preserve attribution and the project's ODbL data distribution terms for the derived coordinate tables. Use the existing OSM attribution in the host distribution. The linked architectural photographs and drawings are study references only. None is embedded in the production source.

The [three terminal outlines](https://www.openstreetmap.org/relation/8476282), [rail station](https://www.openstreetmap.org/way/121364869), [C20](https://www.openstreetmap.org/way/1351979456), other passenger bridges and service lines were resolved from the shared OSM survey cache and local Overpass snapshots. The apron and station snapshot is dated 2026-12-28 12:22:36 UTC. The service-road snapshot is dated 2026-12-28 12:33:48 UTC. The eight apron ways are 324113002 through 324113008 inclusive and 370823446. Each retains every surveyed boundary vertex. Units in the class are metres, quantized to 1 mm for apron vertices, 1 cm for service paths and 10 cm for gate endpoints.

## CPU verification

| Test | Near | Far |
| --- | ---: | ---: |
| Triangles | 90,721 | 5,591 |
| Vertices | 188,907 | 12,409 |
| Peak height | 44.9 m | 44.7 m |
| Roof overlap with OSM, C | 97.14% | 96.79% |
| Roof overlap with OSM, D | 97.08% | 97.08% |
| Roof overlap with OSM, E | 95.32% | 95.28% |

Overlap is the area of intersection divided by area of union of the projected structural roof and its surveyed polygon. Exposed southern roof extent is 780 × 975 m, middle 122 × 412 m and north 782 × 975 m. Southern roof plan area is 176,101 m². The two outermost tips are 2,950 m apart on the survey axis. All 69 fixed centreline extensions intersect the emitted glass at both levels. The largest gate point quantization displacement is 0.0655 m. Both levels pass finite normals, nonzero area, consistent quad winding and transformed-frame checks. Maximum rotation and translation error was 0.00051 m.

The eight non-overlapping apron polygons use 185 input vertices and 169 constrained triangles at Y = −0.014 m. The compiled apron area is 1,665,277.75 m². Maximum plane-boundary drift is under 0.0006 m. Lane edges are at least 2.28 m inside the surface. There are no continuous filler plates between the aprons.

The conservative convex hull of the entire emitted mesh stays at least 140.26 m from the 01/19 runway edge, 144.29 m from 18L/36R and 2,253 m from 18R/36L. The repository selects primary side +1. It leaves 200.27 m at the taxi rectangle, 454.83 m at spawn and 415.63 m at the broader visual apron paint. On a forced side reversal the taxi and spawn clearances remain 53.27 m and 182.22 m, respectively. The opposite-side painted area intersects the hull, so recheck that paint if airport side selection changes.

The checks use the CPU mesh. Game shaders, distant shimmer, collider behaviour and frame times remain untested.

## Planting

Six beds of low shrubs frame the two approach islands south of the ring. The elevated parking roof and the apron remain clear of automatic trees.

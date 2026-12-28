# Asian landmark geometry review

This set gives twelve existing survey records individual near and distant meshes. Tokyo contributes five buildings, Singapore four, and Taipei three. All geometry is authored in C# using the project's own mesh primitives. The ground ring and constrained roof cap come from the existing centimetre-quantized survey. Upper volumes, roof and facade details are visual interpretations. No third-party meshes, pictures or textures are included.

## Sources and modelling decisions

The input IDs link to the corresponding OpenStreetMap ways. Survey coordinates, outlines and heights are derived from the project's OpenStreetMap snapshot dated 28 December 2026, © [OpenStreetMap contributors](https://www.openstreetmap.org/copyright), ODbL 1.0. The architectural sources below informed the designs. Dimensions not stated by those sources were estimated from the mapped footprints and published exterior views.

### Tokyo

- **Shiodome City Center** [151481757](https://www.openstreetmap.org/way/151481757). [Mitsui Fudosan America](https://www.mfamerica.com/projects/shiodome-city-center) describes the angled tower and its curved elevations. Two bowed glass fronts surround a recessed slot. A pair of glazed supports holds the broad roof cap. The survey's 43 floors differ from the owner's 44-storey description. The geometry retains the 215.75 m mapped height.
- **Dentsu Building** [151481755](https://www.openstreetmap.org/way/151481755). [Ateliers Jean Nouvel](https://www.jeannouvel.com/en/projects/dentsu-tower/) documents the headquarters. One edge terminates in a point and the opposite end rounds back into the bowed wall. A lifted screen follows the roofline. The projecting lower block is separate from the main shaft.
- **Toranomon Hills Station Tower** [1158726591](https://www.openstreetmap.org/way/1158726591). [OMA](https://www.oma.com/projects/toranomon-hills-station-tower), [Mori Building](https://www.mori.co.jp/en/projects/toranomonhills/station-tower/) and the [architect's project description](https://www.archdaily.com/1008855/toranomon-hills-station-tower-oma-shohei-shigematsu) establish the opposing slab tapers, public activity band and 20 m deck. The ruled surface is subdivided so its ends meet the changing widths of both slabs. The deck stops within the site.
- **JP Tower** [145394391](https://www.openstreetmap.org/way/145394391). [JAHN](https://jahn.studio/work/japan-post/) and [Mitsubishi Jisho Design](https://www.mjd.co.jp/en/projects/28214/) show a five-storey former post-office frontage beneath a glass tower. Stone piers follow the curved plaza corner, and the gently concave veil changes section toward the crown. Roof planting marks the accessible KITTE terrace.
- **Bunkyo Civic Center** [322358860](https://www.openstreetmap.org/way/322358860). The [Bunkyo ward office](https://www.city.bunkyo.lg.jp/b040/p006605.html) places the public lounge about 105 m up, on the north, east and west sides. [Shimizu](https://www.shimz.co.jp/en/works/jp_edu_199911_bunkyocivic.html) shows the stepped half-round overhang, pale service fins and communication mast. Both meshes retain the two slanted glazing ribbons.

### Singapore

- **Centennial Tower** [155988210](https://www.openstreetmap.org/way/155988210). [Morphosis](https://www.morphosis.com/architecture/397/) describes a replacement aluminium shade system on an elliptical existing tower. A folded sunshade changes depth around the wall. The modeled arrangement is an approximation of the pattern. Morphosis describes 34 storeys for the retrofit, while the survey lists 37. The mapped 158 m overall height is preserved.
- **Court Tower** [699163979](https://www.openstreetmap.org/way/699163979) and **Office Tower** [699163978](https://www.openstreetmap.org/way/699163978). [CPG's programme](https://cpgconsultants.com.sg/statecourtstowers/project-conception/) and [design notes](https://cpgconsultants.com.sg/statecourtstowers/design-integration/) distinguish the open garden trays and terracotta rooms from the slim, glazed office slab. The near model has 12 planted terraces. Both levels of detail include 39 links, grouped into three lanes at 13 heights for this interpretation. The precise bridge schedule is schematic. The court mesh owns every bridge once.
- **National Library** [44414539](https://www.openstreetmap.org/way/44414539). The [National Library Board](https://biblioasia.nlb.gov.sg/all-sections/inaugural-issue-knowledge-hub/) identifies two contrasting wings. [T. R. Hamzah & Yeang](https://trhamzahyeang.com/wp-content/uploads/2024/10/TRHY_Project-Sheets_Ken-Yeang-Oct-2024.pdf#page=4) documents the deep sunshades, sky gardens and elevated observation pod. The model leaves a central open plaza between the collection and event wings and adds planted galleries to the close mesh.

### Taipei

- **Tao Zhu Yin Yuan** [383731055](https://www.openstreetmap.org/way/383731055). [Vincent Callebaut Architectures](https://vincent.callebaut.org/object/210128_taozhuyinyuan/taozhuyinyuan/projects) explains the clockwise 4.5° turn per level around a fixed core. Twenty increments span a quarter turn. Separate paired terraces, inclined perimeter supports, the circular landing area and photovoltaic roof wings follow the [completed project](https://vincent.callebaut.org/object/240916_taoleedplatinum/taoleedplatinum/projects). Planting is represented by small low-polygon clusters.
- **Fubon Xinyi A25 Headquarters** [1010525370](https://www.openstreetmap.org/way/1010525370). [Renzo Piano Building Workshop](https://www.rpbw.com/project/fubon-tower-and-fubon-art-museum) identifies a square plan with recessed corners and perimeter bracing. The full twelve-vertex plan continues up to the roof garden, with crosses across each cutback and four open crown screens. The architect reports 265 m and 54 storeys. The survey lists 266 m and 52 floors, which remain the catalogue values.
- **Nan Shan Plaza** [383731054](https://www.openstreetmap.org/way/383731054). [Mitsubishi Jisho Design](https://www.mjd.co.jp/en/projects/27998/) describes a tower, shopping facility and cultural building. The west end carries the tower, whose faceted elevations terminate in two tall screens around the recessed restaurant level. The lower east arm becomes a folded hall. The architect gives 272 m against the survey's 273 m. The survey's 71 floors are estimated, so the facade rhythm is interpreted separately.

## CPU validation

The isolated .NET Framework 4.7.2 test adapts the existing Channel mesh audit. It compiles the scratch source with the project's production `Batch`, `Form` and `Mark` implementations. The scratch `Landmark` harness and its catalogue intentionally shadow the names in the referenced assembly, which produces CS0436 warnings during this particular test. The harness uses CPU math and the project's software depth-buffer viewer. Neither the Unity editor nor the game is launched. The review sheets show vertex colours without terrain, the city shader, material textures or game lighting.

Both meshes for every ID were checked for a nonzero triangle count, finite bounded positions, unit-length normals, nondegenerate indexed triangles, retention of every surveyed plan vertex at ground level or below, and maximum horizontal radius within the mark's catalogue radius. Maximum height must be within 0.005 m of the mark. The distant mesh must be smaller than the near one. Triangle counts are retained for comparisons between builds.

The audit passed all 24 meshes. The distant set uses 18.8% of the near set’s triangle count. No mesh exceeded its radius, omitted a ground vertex, or produced a degenerate triangle, invalid vertex or malformed normal. Both versions of every mark reached the listed height to the nearest centimetre.

| Building | Height (m) | Near triangles | Distant triangles |
|---|---:|---:|---:|
| Centennial Tower | 158.00 | 7,696 | 938 |
| National Library | 90.00 | 4,831 | 2,087 |
| Court Tower | 178.00 | 12,626 | 2,290 |
| Office Tower | 178.00 | 1,916 | 524 |
| Shiodome City Center | 215.75 | 7,857 | 485 |
| Dentsu Building | 210.09 | 6,585 | 270 |
| Toranomon Hills Station Tower | 265.75 | 4,388 | 526 |
| Bunkyo Civic Center | 141.70 | 4,338 | 810 |
| JP Tower | 200.00 | 6,255 | 1,492 |
| Tao Zhu Yin Yuan | 93.20 | 13,479 | 3,186 |
| Fubon Xinyi A25 Headquarters | 266.00 | 4,850 | 1,488 |
| Nan Shan Plaza | 273.00 | 4,857 | 897 |
| **Total** | | **79,678** | **14,993** |

The paired scene converts both Singapore court centroids to a common WGS84 east/north plane. Its office offset is +33.162 m east and −15.395 m north. The test checks the far ends of each bridge box against the office plan. Both LODs have 39 spans, with zero tested landing vertices outside the office ring. In the single-building sheet the links extend beyond the court wall. The combined view shows their office-side attachment. Live terrain elevation differences, destruction physics and in-game material appearance were outside this CPU check.

## Singapore catalogue correction

The existing handcrafted `Sands` model represents all three hotel towers. The initial beta survey also included [way 172307471](https://www.openstreetmap.org/way/172307471), Marina Bay Sands Tower 3. The new record is [way 171999293](https://www.openstreetmap.org/way/171999293), the **One Raffles Place retail podium** at 1.28446590° N, 103.85095257° E. The [owner's description](https://www.onerafflesplace.com.sg/about-us.html) distinguishes the six-storey mall including its basement from the two office towers. The OSM way has a mapped height of 26 m and six mapped levels. These values apply to the low podium. They should never be used as either skyscraper's height.

The offline Singapore replay found 243 eligible candidates under the original rules. Omitting only the duplicate produces the same 23 unaffected records and selects this podium next at a score of 59.16. The simplified clockwise polygon has 17 vertices, 15 cap triangles and an area change of −0.041%. The nearest retained Singapore footprint is Ocean Financial Centre, approximately 47.74 m away.

The generator reserves the full 177 m exclusion radius for the three hotel towers together. The previous height-based minimum of 63 m missed Tower 3.

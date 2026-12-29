# San Francisco International Airport

The model covers the international ticket hall and the complete G and A boarding piers. It also models the flared shaft and offset cab of SFO's air traffic control tower above the retained domestic terminal. The airport's other buildings, passenger bridges and landscaping come from the shared scenery layer.

## Architectural basis

[SOM’s project page](https://www.som.com/projects/san-francisco-international-airport-international-terminal/) identifies a five-storey structure with a nominal height of 144 ft (43.89 m). The [west elevation photo](https://www.som.com/wp-content/uploads/fly-images/69032/sfia01_large-crop-1634069532-scaled-800x345-c.jpg) informed the recessed entrance, glass façade with narrow mullions, dark lettering, curved decks and three-part roof profile. The [design sketch](https://www.som.com/wp-content/uploads/fly-images/38108/NFN_001074_N322_large-scaled-1024x512-c.jpg) and [transverse section](https://www.som.com/wp-content/uploads/fly-images/19990/sfia_1575x900_som_03-800x457-c.png) locate the five parallel structural rows and their supports. [SOM’s account of the design](https://www.som.com/story/can-architecture-calm-the-turbulence-of-air-travel/) explains the wider central skylights, open end trellises and double cantilevers.

The [American Institute of Steel Construction, 2001 IDEAS Awards, pages 3–5](https://www.aisc.org/media/kfilnc2t/2001-ideas.pdf#page=3) records an 860 ft overall roof, 380 ft central span, 160 ft side spans and 700 ft departure hall. In the model the roof is 262.2 m long by 79.2 m deep. The west curtain wall extends 213.44 m. The rows have a total of twenty column seats. Straight tube segments join two upper chords to a lower chord. The central span measures 115.82 m. Each end cantilevers about 48.8 m beyond the outer support. The adjacent columns of each support pair are 24.39 m apart. The three arch profiles, skylight taper, panel divisions, road heights and detailed steel joints are fits to the drawings and photographs. The model does not reproduce the building's structural calculations.

The [SFO passenger map](https://www.flysfo.com/sites/default/files/2023-08/230831_SFO_Tabloid_Face%20A_INTL_Web.pdf#page=1) and [later map](https://www.flysfo.com/sites/default/files/2025-11/251027_SFO_Tabloid_Face%20A_INTL_Web.pdf#page=1) show the order of boarding areas, six main entrance groups and elevated links toward domestic terminals. Individual gate projections follow the measured plan. The pier skylights, service equipment, checkpoint roofs and gate-side glazing are representative. Gate labels, interior rooms and vehicles are omitted.

[HNTB](https://www.hntb.com/projects/san-francisco-international/) gives the 221 ft tower height and explains the offset cab. The [façade consultant’s photographs](https://front.global/project/sfo-control-tower/), including the [view towards the recessed slot](https://front.global/wp-content/uploads/2016/07/SFO-tower_MartinRiese_12005_00_N8_CC_WEB.jpg), informed the paired cheeks, waist, pale metal cladding, dark vents and canted cab glazing. The underlying survey places the shaft at east 458.95 m and north 26.32 m. Its rim reaches 60 m, the cab is offset 3.04 m towards the runway and the roof reaches 67.36 m. The upper service enclosure and decorative aerials bring the model's highest point to 70.70 m. The shaft flare, slot width and panel spacing are visual estimates.

Map data © [OpenStreetMap contributors](https://www.openstreetmap.org/copyright), available under the [ODbL](https://opendatacommons.org/licenses/odbl/1-0/). The three terminal plans come from the project snapshot in `tools/airport-data/terminals.tsv.gz`. Plan vertices are transformed into the hall frame and stored as integer centimetres. Bridge roots and paths come from `tools/airport-data/bridges.tsv.gz`. Supplementary OSM ways supply the tower, approach paths and landscaped islands. The lower return ramp is simplified and shifted away from mapped planting beds. Preserve OSM attribution in the mod's data and credits. Reference photographs and drawings were used for visual study only.

## Approach roads and terrace

The ramps follow separate vertical curves. Portal frames straddle the lower carriageway at the shared bend. Two marked crossings open onto the shuttle islands and the curb drops to 8 cm at the stops. The [outdoor terrace](https://www.flysfo.com/passengers/shop-dine-relax/outdoor-terrace) on the G side has a raised deck and screening. West-facing shade panels, roof glazing bars, clerestory framing and the gate hoods use separate geometry.

The near and distant exports contain 50,818 and 5,978 triangles. Projecting each overhead obstacle onto the underlying asphalt triangles gives at least 4.87 m of clearance at the portals and 5.18 m below the deck. All 44 direct bridge roots and four branches meet in plan. The grades, terrace elevation and furnishings are visual estimates. This check excludes terrain, through roads from the shared layer and the vertical fit of the passenger bridges.

## Verified planting clearances

The following positions use the same reference and coordinate axes as `Covers`. The mapped radius comes from the largest circle inscribed in the grass polygon after subtracting buffered roads and building footprints. Model clearance is the smallest horizontal distance to any above-grade model triangle in either level of detail. The plantings themselves are implemented separately.

| OSM grass way | East (m) | North (m) | Mapped radius (m) | Model clearance (m) | Suggested treatment |
| --- | ---: | ---: | ---: | ---: | --- |
| [732424775](https://www.openstreetmap.org/way/732424775) | -185.25 | -61.79 | 7.66 | 66.21 | 5 m radius of low flowers |
| [732424776](https://www.openstreetmap.org/way/732424776) | -176.72 | 23.30 | 7.92 | 11.53 | 5 m radius of shrubs and a small tree |
| [732424777](https://www.openstreetmap.org/way/732424777) | -131.84 | -124.76 | 8.85 | 11.52 | 6 m radius of shrubs and a small tree |

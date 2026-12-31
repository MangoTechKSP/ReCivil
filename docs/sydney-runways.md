# Sydney Kingsford Smith runways

## Primary publications

Airservices Australia published the [aerodrome chart](https://www.airservicesaustralia.com/aip/current/dap/SSYAD01-187_26NOV2026.pdf) and [second sheet](https://www.airservicesaustralia.com/aip/current/dap/SSYAD02-187_26NOV2026.pdf) in the 26 November 2026 DAP issue. The drawings show the parallel runways, the crossing, all three grooved surfaces and elevations in feet. The airport elevation is 21 ft AMSL. The chart is a location and equipment reference. It does not locate each light fitting.

The [ERSA FAC for Sydney](https://www.airservicesaustralia.com/aip/current/ersa/FAC_YSSY_26NOV2026.pdf), pp. 2–3, is the primary equipment source. The [Runway Distance Supplement](https://www.airservicesaustralia.com/aip/current/ersa/RDS_YSSY_26NOV2026.pdf) provides declared distances and threshold displacements. The operator also describes the [two north–south high-intensity approaches](https://www.sydneyairport.com/corporate/sustainability/supporting-our-people-and-communities/aviation-enthusiasts). The references below concern scenery in this build only. They should not be used for flight operations.

| End | TORA / LDA, m | Published displacement, m | Stored displacement, m | PAPI station from stored landing threshold, m | Approach equipment | Touchdown lights |
| --- | --- | ---: | ---: | ---: | --- | --- |
| 07 | 2530 / 2530 | 0 | 0 | 436 | RTIL pair | No |
| 25 | 2530 / 2429 | 101 | 98.76 | 464 | No HIAL or RTIL listed | No |
| 16R | 3962 / 3877 | 85 | 85.04 | 415 | CAT II LED ALSF II, 816 m | Yes |
| 34L | 3962 / 3962 | 0 | 0 | 412 | CAT II reduced ALSF II, 415 m | Yes |
| 16L | 2438 / 2207 | 231 | 231.04 | 350 | CAT I distance coded, 951 m | No |
| 34R | 2438 / 2400 | 38 | 38.10 | 352 | Special authorisation CAT II, 347 m | Yes |

ERSA gives paired 3° PAPI on all six ends and quotes 64 ft on the main and cross runways and 53 ft on the eastern parallel. The quoted heights are not longitudinal stations. ReCivil uses image measurements in the stored frame. Both 07 and 25 have about 10 m of apparent longitudinal stagger between their opposite banks. Their common stations use the midpoint since the renderer represents a pair with a single value. Each row uses four units per side and the existing lateral convention. PAPI photometry and individual adjustment angles remain approximations. The runway centreline light pitch is 15 m on the north–south pairs. The cross runway lacks a published centreline lighting entry. The published edge-light pitches are 59 m and 57 m respectively. Green thresholds and red ends have distinct faces at the appropriate displaced and physical locations. Starter sections use red toward arrivals and caution yellow toward departures.

The main 16R/34L pair has 15 m sealed shoulders, as does 07/25. The 16L/34R shoulders are 7.5 m. The supplied three strip lengths are 3972.207 m, 2533.041 m and 2447.268 m. All stored widths are 45.1 m against a published 45 m. Keep these stored lengths and offsets unchanged so that the visible thresholds remain consistent with the existing physical and launch reference. The 30 m ASDA differences for departures on 07 and 16R do not authorize adding drivable length. Visual paved tails are separate from all such distances.

## Derived lighting

ERSA describes the nominal layouts and the actual overall lengths. For 34R the first through twelfth centre stations use the specified 28.9 m pitch, reaching 346.8 m. The first nine have red lateral barrettes ending at 260.1 m. The 144.5 m crossbar infills the gaps to the sides. The 289 m crossbar extends to ±15 m. The other station counts are scenery approximations, with spacing fitted to the published total lengths.

The [CASA Part 139 Manual of Standards, figures 9.41 and 9.42](https://www.legislation.gov.au/F2019L01146/2024-03-13/2024-03-13/text/1/pdf#page=283) illustrates distance coding and the pair of inner CAT II crossbars. The model uses 32 evenly spaced stations on 16L with increasing groups of one, two and three lamps plus five expanding crossbars, 27 stations on 16R, and 14 stations on 34L. The CAT II rows use simplified three-point barrettes near the runway, reducing to one aperture at distance. The permanent published equipment is represented without real-time operating states. [Australian Aviation’s account of the main runway upgrade](https://australianaviation.com.au/2014/06/down-to-the-minima/) describes planned sequencing at both main ends. The candidate approximates this outer sequence using the existing optical modes. There is no independent confirmation of flash timing or the present switch state. The much shorter 34R uses just the explicitly described steady geometry. The 07 identification pair flashes together. Red stop bars across the active 07/25 course are deliberately omitted because their operational state changes with clearances.

## Image interpretation

Reference-only [Esri World Imagery](https://server.arcgisonline.com/ArcGIS/rest/services/World_Imagery/MapServer) tiles were viewed in a runway-aligned frame using the supplied coordinates. The review covers all six ends at zoom levels 16 to 19. The operator’s imagery service aggregates different vintages. Local capture dates and survey-grade control are unavailable. No source graphic, third-party photo or derived texture is in the download.

At zoom 19 the 156 m long by 148 m wide review windows have about 4.04 pixels/m. To reproduce a bank measurement take the window centre station plus (315 minus image row) divided by the local pixel scale, then subtract the stored displacement. Use only metre-scale precision, allowing several metres for registration. For example 34L gives about 403 + (315 − 278) / 4.04 = 412 m. The image-aligned horizontal offsets are not used to change the surveyed runway frame.

| End | Zoom 19 window centre from stored physical end, m | Approximate PAPI image rows |
| --- | ---: | --- |
| 07 | 430 | 270 and 311 |
| 25 | 530 | 160 and 204 |
| 16R | 500 | 312–315 |
| 34L | 403 | 278 |
| 16L | 565 | 250 |
| 34R | 390 | 314 |

The images inform the single touchdown stripes, compact designators, wide aiming blocks, pale inserts on 16R and 07, dark 34R starter, longer 16L starter and distinct chevron fields. Exact joints, rubber density, wear and colour are artistic estimates. The 16R/34L paint takes visual priority at the crossing. ERSA identifies Pattern A holds on 07/25, which appear about 110 m either side of the intersection in the imagery. No speculative taxi centreline, illuminated clearance, taxi sign, road portal, instrument obstacle, windsock or active-airfield simulation is added.

## Terrain and limits

The independent [Terrarium elevation service](https://s3.amazonaws.com/elevation-tiles-prod/terrarium/13/7536/4917.png) supplies the same terrain proxy used by the previous offline studies. These data can include structures, water and interpolation artefacts. The tests use the existing runway fitting and height correction methods. They cannot certify the installed terrain. The 16R and 16L approaches cross access routes and developed land in imagery. Existing protective masks take priority over procedural roads and buildings there. The model does not assume that a low generic lighting rack has sufficient road clearance. Shoreline supports and paved overruns are artistic elements. The flight model, collision surfaces and stored starts are unchanged.

With physical runway contact enabled, registration checks eight additional points on a 4 m radius around each eligible start on 07/25. A missing terrain sample or terrain higher than the local deck prevents that registration. A test surface at the 25 end passed the centre check by 2.52 m but intersected the wheel area by 1.99 m. The additional check caught this case. No extra wheel-area survey runs for terrain-only starts.

A fit using the runway's spherical coordinates on the zoom-13 test tiles places 07/25 at 92.81 m and 16R/34L at 12.48 m. That would leave roughly 80 m between crossing surfaces. The chart gives a field elevation of 21 ft. The independent tiles do not establish the level of an installed Sol or Mirage runway. Check both directions of the intersection against the installed ground before relying on a crossing. The flat plan preview checks paint priority only.

The six ends at two levels of detail passed 24 guard variations. Of 1,792 sampled off-deck approach lamp instances in both orientations and both detail levels, none was buried on the reference terrain. This is an optical check only.

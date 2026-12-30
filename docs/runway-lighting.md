# Runway lighting and pavement

Use **Destinations → Airports** and search for LHR, PKX or SFO. Airport scenery does not require an editor launch start. To expose runway starts, enable the airport in **Launch sites**. Switching direction changes the visible lights. Changing the camera changes the PAPI indication.

## London Heathrow

Both grooved asphalt strips have five Calvert crossbars, approach-facing threshold and wing lights, reciprocal red stop lights, touchdown groups and centreline lighting. The western ends have displaced thresholds. The first 300 m of edge lights appear red for full-length departures on 09. Look for the transition from a narrow shoulder to a wider paved shoulder. The shape is estimated from the access distances.

| Approach | PAPI station from threshold | Approach span |
| --- | ---: | ---: |
| 09L | 417 m | 860 m |
| 27R | 469 m | 905 m |
| 09R | 420 m | 939 m |
| 27L | 420 m | 922 m |

The four left-hand banks use a 3° guide. [NATS EGLL AD 2.9 and 2.12–14](https://www.aurora.nats.co.uk/htmlAIP/Publications/2026-12-24-AIRAC/html/eAIP/EG-AD-2.EGLL-en-GB.html), the [aerodrome chart](https://www.aurora.nats.co.uk/htmlAIP/Publications/2026-12-24-AIRAC/graphics/529836.pdf) and the [Heathrow Aerodrome Manual, section 6](https://www.heathrow.com/content/dam/heathrow/web/common/documents/company/team-heathrow/airside/useful-publications/Airside_Aerodrome_Manual_V10_1.pdf#page=27) informed the model. The engine uses its existing endpoints, approximately 3,893 and 3,655 m apart. The published lengths are 3,901 and 3,658 m. Lamp positions are relative to the simulated thresholds.

## Beijing Daxing

The concrete strips show individual threshold banks, aiming blocks, panel joints, shoulders, end pavement, wheel wear and runway identifiers. Look for twelve white stripes on 17R/35L and sixteen at the other ends. The seven landing directions have four left-hand PAPI units at 3°.

| Strip | Approximate width | PAPI stations in the same order |
| --- | ---: | --- |
| 01L/19R | 60 m | 452 / 463 m |
| 17L/35R | 60 m | 450 / 449 m |
| 17R/35L | 45 m | 450 / 448 m |
| 11L/29R | 60 m | None / 455 m |

The [archived China AIP chapter, AD 2.12–14](https://yinlei.org/x-plane10/web/doc/ZBAD.pdf#page=14) and [lighting diagram](https://yinlei.org/x-plane10/web/doc/ZBAD.pdf#page=93) distinguish the two directions of the crosswind strip. The 2025 reference gives a departure distance only for 11L and a landing distance only for 29R. Imagery shows threshold paint at 11L. The model keeps it, omits landing guidance at that end and faces the red end lights towards aircraft arriving from 29R. The simulator intentionally retains both start choices. Full approach arrays and surveyed taxiway junctions are outside this revision.

## San Francisco

The [10/28 paint and displaced thresholds](san-francisco-runways.md) now have individual lighting. The 28R ALSF-2 installation has sequenced flashers, red side rows and 180 touchdown-zone lights. The 28L MALSR uses five sequenced flashers and a narrower line of steady lights. Their different over-water access frames are visible on approach. The 10L identification lights flash together. The crossing 01/19 strips retain their earlier model.

The [FAA Chart Supplement Southwest, 24 December 2026, page 275](https://aeronav.faa.gov/afd/24dec2026/sw_275_24DEC2026.pdf) identifies the systems. [FAA Order 6850.2C](https://www.faa.gov/documentLibrary/media/Order/FAA_Order_6850.2C.pdf#page=15) informed the bar arrangements. The supports follow the outlines in [USDA NAIP imagery](https://planetarycomputer.microsoft.com/dataset/naip) from May 2022 and May 2024. Individual support dimensions and the exact flash model are estimates.

## Viewing distance and limits

The runway mesh carries signed optical directions. A fitting can present different colours in opposite directions without two overlapping luminous surfaces. The shader adjusts visible aperture size and sequencer timing. The lamps share the airport power state and add no individual light objects or per-frame scripts.

The deck uses two scales of the existing filtered grain texture. Grooved asphalt uses a nominal 6.35 mm cut on a 38.1 mm pitch, following [FAA AC 150/5370-10G, item P-621](https://www.faa.gov/documentlibrary/media/advisory_circular/ac-150-5370-10g-updated-201605.pdf#page=446) as a visual reference. These dimensions have not been measured at either airport. The shader integrates each groove across the projected pixel and rolls the contrast off before the repetition becomes too fine to resolve. Concrete slab tint fades with distance.

Vegetation masks protect the shoulders, modelled blast pads and approach corridors. No new terrain flattening or collision deck extends past the runway. A rise beyond the deck can hide part of a light array. Check the outer crossbars on the actual terrain. The CPU previews omit terrain and use simplified light sizes. This scenery is for simulation only.

# Shanghai Pudong runways

## Scope and references

The model uses the four concrete runway pairs present in the project airport catalogue. The runway model adds paint, surface wear, blast pads and directional optical faces. Runway coordinates, start positions, wheel colliders and terminal geometry are unchanged. The visual pads outside the threshold never count as takeoff pavement.

| Runway | Declared length | Stored length | PAPI from first / second end | Centre pitch | Approach and touchdown lights | Visual pad, both ends |
| --- | ---: | ---: | ---: | ---: | --- | ---: |
| 17R/35L | 3,400 m | 3,408.06 m | 452 / 452 m | 30 m | CAT I, no TDZL | 120 m |
| 17L/35R | 4,000 m | 4,009.64 m | 464 / 464 m | 15 m | CAT II/III, 900 m TDZL | 60 m |
| 16R/34L | 3,800 m | 3,800.67 m | 452 / 452 m | 15 m | CAT II/III, 900 m TDZL | 120 m |
| 16L/34R | 3,800 m | 3,809.28 m | 454 / 455 m | 15 m | CAT I, no TDZL | 120 m |

* [CAAC AIP China, ZSPD AD 2.12–2.15, pages 16–20](https://www.piaviation.com/api/file/airport/1895440164642656258/6a9a8687af1cf229286aa517.pdf#page=16). This is a public copy of the published advance AIRAC 01/27 amendment effective 20 January 2027 at 16:00 UTC. The table describes the target installation. It does not guarantee today's operating category, switch positions or temporary closures. The source gives no usable threshold coordinates. The project positions and bearings stay fixed. All eight ends have left 3° PAPI, 900 m precision approaches with SFL, green thresholds with wings, red end lights and 60 m edge lighting with the final 600 m yellow. The centreline alternates white and red in the 900–300 m remaining sector and becomes red in the final 300 m. There are no declared stopways or stopway lights.
* [CAAC aerodrome chart, effective 9 October 2019 at 16:00 UTC](https://airportcodes.aero/charts/ZSPD.pdf). The chart independently identifies all four dimensions and repeats the inner and outer category split, TDZL split, PAPI, colour-coded centre rows and sequenced approaches. The [earlier AIP search index](https://yinlei.org/x-plane10/doc/ZSPD.pdf#page=17) included a 2025 table with 454 / 455 m on 16L/34R and 452 m on 16R/34L. The original endpoint now redirects to a catalogue, so the advance copy above is the reproducible source of individual PAPI stations.
* [CAAC third-runway flight check](https://www.caac.gov.cn/PHONE/XWZX/DFDT/200802/t20080220_19909.html) documents the 3,400 by 60 m west runway, 460 m west of the first. [CAAC fourth-runway acceptance](https://www.caac.gov.cn/XWZX/DFDT/201412/t20141230_19671.html) confirms the other 3,800 by 60 m runway. The [Shanghai municipal report and Shanghai Observer aerial](https://english.shanghai.gov.cn/en-Latest-WhatsNew/20251223/a99e5216b017439cb22e7943b6f40112.html) show ongoing Phase IV works. No temporary taxi geometry, fifth runway or substitute T3 is inferred from it.
* [World Imagery](https://server.arcgisonline.com/ArcGIS/rest/services/World_Imagery/MapServer/tile/18/107170/219752) informed the surface tones, tyre tracks and chevrons. Survey dates vary by tile. No imagery is included.

## Comparing the four approaches

Approach from the south. 34L and 35R show short red rows, a crossbar at 150 m and white touchdown bars inside the threshold. The outer 34R and 35L approaches omit those elements. All four have the 300 m crossbar and a 900 m approach array. Look for the wider 30 m spacing on the 35L centreline. Each end has its own left PAPI bank. The catalogue uses station distances from the table above. Sequenced flashers occupy the outer 600 m in twenty steps.

Pavement joints, rubber deposits, inset fixtures, shoulder widths and the apparent lamp brightness are visual interpretations. The specialised layout requires a concrete surface, the matching pair in either direction, matching length and width and no threshold displacement. Other runway shapes retain their existing fallback. The model does not represent temporary closures or independently switched light circuits.

## Terrain checks

The z13 terrain replay fits the unchanged deck from thirteen samples using the project profile. It evaluates every approach aperture under the same spherical tangent-frame transform as the model and tests the reduced mesh in both orientations.

| Pair | Near apertures beyond threshold | Initially buried | Raised in final pass | Minimum before | Minimum after | Probes |
| --- | ---: | ---: | ---: | ---: | ---: | ---: |
| 17L/35R | 384 | 0 | 0 | 6.110 m | 6.110 m | 100 |
| 16L/34R | 256 | 41 | 46 | −5.204 m | 0.120 m | 80 |
| 16R/34L | 384 | 16 | 20 | −2.559 m | 0.375 m | 100 |
| 17R/35L | 256 | 12 | 16 | −2.513 m | 0.594 m | 80 |

With the unmodified metric approach survey, the 16R/34L rack at an outward station of 750 m had 15 mm of remaining height at one lateral aperture. The 16L/34R 600 m rack had 63 mm. Both have a single centre probe. The Pudong branch retains one centre probe for each short raised rack and adds a 0.36 m allowance for cross-slope. This changes the effective centre clearance from 0.36 to 0.72 m where a rack needs raising. The spread of a three-light unit is ±1.4 m. It adds two lateral probes on each of the four inset rows at either CAT I threshold, for sixteen additional samples there. CAT II/III side-row probes already span those positions. Probe counts remain identical for near and reduced detail, with the existing eight-sample slice and 128-sample cap.

The test covers aperture centres and the sampled terrain. It does not prove clearance against every finer terrain mesh, road, mod or sudden height discontinuity. The existing upper spike rejection remains unchanged. The visual tail, threshold and runway surfaces stay level. Lamp adjustments do not change wheel support, launch datum or PAPI station.

The two detail levels and both orientations were tested on each strip. Across the full catalogue, 51 studied strips exercise 147,842 directional fixtures in these four configurations. This is a count of test cases across meshes. The game does not display them all simultaneously.

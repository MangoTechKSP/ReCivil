# Toronto Pearson

Select CYYZ or YYZ in Airports. Enabling the airport requests all five runway pairs. Watch for the staggered thresholds of 05 and 23, the full-width aiming marks near 400 m and the breaks in the paint on 15L and 15R where they meet 05/23. The asphalt and tyre deposits use the same aggregate coordinates to keep the grain continuous. Aggregate size and tyre intensity are visual estimates. The markings and lights have no effect on braking.

## Approaches

| End | Approach | TDZ lights | Centreline | PAPI side and image station from stored landing threshold |
| --- | --- | --- | --- | --- |
| 05 | AL, ALSF-2 | Yes | Yes | Left 492 m |
| 23 | No array listed | No | Yes | Left 393 m |
| 06L | AL, ALSF-2 | Yes | Yes | Left 435 m |
| 24R | AW and AS, SSALS and a flashing threshold pair | No | Yes | Left 483 m |
| 06R | AN, SSALR | No | Yes | Left 462 m |
| 24L | AN, SSALR | No | Yes | Left 461 m |
| 15L | AN, SSALR | No | Yes | Left 453 m |
| 33R | AN, SSALR | No | Yes | Left 396 m |
| 15R | AN, SSALR | No | No | Right 493 m |
| 33L | AN, SSALR | No | No | Left 462 m |

All ten ends have P3 in the current supplement. [Transport Canada AC 300-006](https://tc.canada.ca/en/aviation/reference-centre/advisory-circulars/advisory-circular-ac-no-300-006) describes a four-unit wing bar. P3 identifies the system type. It does not specify an exact three-degree setting. ReCivil uses a nominal 3° with the existing beam model and lateral separation. Individual lamp calibration is not claimed. The [Canada Flight Supplement for CYYZ](https://imageserver.fltplan.com/afd/Canada/24DEC2026/CYYZ-2588.PDF) shows the anomalous right-side bank on 15R. It agrees with a clear four-unit line on the right in the imagery.

The [Canada Air Pilot General](https://www.navcanada.ca/en/capgen-en-20261224.pdf) explains the lighting codes. [Toronto Pearson](https://www.torontopearson.com/en/community/noise-management/understanding-airport-noise/runways) describes the parallel courses. Four-unit PAPI stations were estimated from [Esri World Imagery](https://server.arcgisonline.com/ArcGIS/rest/services/World_Imagery/MapServer) in each stored runway frame. Use these distances only to inspect the simulation. The simulator does not include charts, photographs, flight procedures or current operational restrictions.

Only 05 and 06L have touchdown-zone lights. Look for short steady bars and two flashing identifiers at 24R. There is no approach array at 23. Before the displaced thresholds, three centreline lights at 05, fourteen at 23 and four at 24R show red to aircraft rolling out in the opposite direction. Their faces toward arriving aircraft are dark. Both directions of 15R/33L omit centreline lights. The 33R extension intersects two other runways at approximately 293 and 599 m. Two stations are omitted to keep approach hardware off their pavement. Those gaps are a modelling choice.

## Crossings and terrain

Five supplied 61 m frames retain their original physical lengths, bearings, thresholds and wheel surfaces. The two northern intersections give visual priority to the through stripes on 05/23. The apparent crossing heights depend on the terrain provider because the decks fit independently. On [independent terrain tiles](https://registry.opendata.aws/terrain-tiles/) the two fits differed by about 1.87 m at 15R and 0.72 m at 15L. These are test inputs. Check both crossings with the installed terrain before taxiing.

Approach hardware uses 60 to 93 terrain probes per strip, at most eight per update. The replay checked 2,576 off-deck apertures and found a minimum clearance of 0.36 m after adjustment. This does not establish continuous wheel support. Keep airport activation and runway contact off until needed.

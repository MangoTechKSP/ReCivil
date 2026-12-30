# Seattle–Tacoma International • KSEA

## Installation and distances

The [FAA Northwest Chart Supplement, 24 December 2026, page 267](https://aeronav.faa.gov/afd/24dec2026/nw_267_24DEC2026.pdf) lists three grooved concrete runways with high-intensity edge lights and centreline lights. TORA, TODA, ASDA and LDA all equal the full runway lengths for both directions. The [FAA diagram 00582 for cycle 2613](https://aeronav.faa.gov/d-tpp/2613/00582AD.PDF) confirms the three-parallel layout. The [FAA Washington AIP, Seattle–Tacoma AD 2.12 through AD 2.14](https://www.faa.gov/Air_traffic/Publications/atpubs/aip_html/part3_ad_2.0_washington.html) supplies the threshold elevations and physical dimensions.

| End | Elevation ft | Length ft | System | TDZ lights | PAPI | Angle | Station m |
| --- | ---: | ---: | --- | --- | --- | ---: | ---: |
| 16L | 432.3 | 11,901 | ALSF-2 | Yes | 4 left | 3° | 462.69 |
| 34R | 346.7 | 11,901 | MALSR | Yes | 4 left | 2.75° | 438.30 |
| 16C | 429.4 | 9,426 | ALSF-2 | Yes | 4 left | 3° | 444.40 |
| 34C | 362.9 | 9,426 | MALSR | No | 4 left | 3° | 365.76 |
| 16R | 414.8 | 8,500 | ALSF-2 | Yes | 4 right | 3° | 441.66 |
| 34L | 356.2 | 8,500 | MALSR | No | 4 left | 3° | 381.61 |

The [FAA VGSI release of 24 December 2026](https://aeronav.faa.gov/Upload_313-d/VGSI/vgsi_20261224.csv) confirms the existing guide data. No generated catalogue changes are required. A fixed copy of these six entries serves as the fallback when that file is unavailable. The scenery keeps the installed 45.7 m widths, PAV tags, zero offsets and existing endpoint coordinates. Model lengths are 3,625.07 m, 2,868.72 m and 2,590.96 m. These differ from the declared distances by a few metres. Use the FAA's 9,426 ft for the centre runway in preference to the older Port project page's 9,425 ft.

## Markings, lights and pavement

- [FAA AC 150/5340-1M, Change 1](https://www.faa.gov/documentLibrary/media/Advisory_Circular/150-5340-1M-Chg-1-Airport-Markings.pdf) supplies the markings conventions. Use 12 threshold stripes on a 150 ft runway, stacked parallel designators, aiming points and 3/2/1 touchdown groups. The six ends follow the runway width and available landing length.
- [FAA Order 6850.2C](https://www.faa.gov/documentLibrary/media/Order/FAA_Order_6850.2C.pdf), page 10 and figures 2-1 and 2-4, supplies the nominal systems. The standard is 2,400 ft at 2.75 degrees or greater. Individual surveyed light positions, deviations and equipment outages were unavailable. The existing FAA approach builder provides the steady lamps, red side rows, and travel sequence.
- [FAA AC 150/5340-30J](https://www.faa.gov/documentLibrary/media/Advisory_Circular/150-5340-30j.pdf) informs the shared edge, threshold, end, centreline and touchdown layouts. The eight physical end lamps are reversible green/red apertures within the wider threshold rows.
- [Port of Seattle centre runway reconstruction](https://www.portseattle.org/projects/center-runway-reconstruction) gives 20 by 18.75 ft panels. The middle lane includes eight bays and a 6.096 m longitudinal repeat. The other two use the existing generic concrete panel grid. The common material's horizontal colour-noise pitch stays 7.5 m. Geometry represents the joint grid. There is no per-groove mesh.
- The [USDA NAIP collection](https://planetarycomputer.microsoft.com/dataset/naip) supplied the 7 October 2023 Washington 60 cm frames, identifiers beginning wa_m_4712238 and ending 10_060_20231007_20240209. The 34C crop reaches a tile boundary in the interior. It retains the complete blast pad, threshold and code. A moving aircraft obscures a section of 16L farther inside the runway. The four long pads and two shorter western pads are modelled as nominal 400 and 200 ft lengths. Shoulder widths, concrete colours and the tyre streaks are visual approximations, especially away from the thresholds. There are no new signs or assumed taxiway links.
- [SeaTac third runway, design and performance of MSE tall wall](https://library.geosyntheticssociety.org/wp-content/uploads/resources/proceedings/B.04%20SeaTac%20Third%20Runway%20Design%20and%20performance%20of%20MSE%20tall%20wall.pdf) documents major western fill and four terraces along the west wall. The model closes gaps below the deck with a compact visual skirt. Its height, footprint and terraces are scenery bounds, not a survey of the actual retaining wall. Actual buried depth varies by terrain pack. Approach supports and PAPI pads are non-colliding.
- The [AWS Terrain Tiles](https://registry.opendata.aws/terrain-tiles/) Terrarium PNGs at z12 and z13 are independent test terrain. They are not ground truth or a particular KSP installation. The third runway opened in 2008. The deep western trough in these tiles is inconsistent with the finished airport.

The installation contains the generated scenery. Reference imagery stays outside the package. The CPU previews project generated triangles onto a plain background. Their light-size approximation, saved phase, missing lens response and absence of stock game terrain must be distinguished from in-engine captures.

# Beijing Capital runways

## Published installation

The three strips in the airport catalogue cover all six ZBAA runway ends in CAAC AD 2.12. Each end has an individual PAPI entry and a matching fallback in the runway model. Left and right below refer to an aircraft looking along its landing direction. Each bank is on the left.

| End | PAPI station | Angle | Precision approach | Green wing bars | Touchdown lights |
| --- | ---: | ---: | --- | --- | ---: |
| 01 | 438 m | 3° | CAT III | Yes | 900 m |
| 19 | 414 m | 3.2° | CAT I | Yes | None |
| 18L | 423 m | 3° | CAT I | None | None |
| 36R | 420 m | 3° | CAT III | None | 900 m |
| 18R | 420 m | 3° | CAT I | Yes | None |
| 36L | 420 m | 3° | CAT II | Yes | 900 m |

Every end has a 900 m approach system with sequenced flashers. The red inner rows and extra 150 m crossbar represent the CAT II and CAT III installations. All six ends have a green threshold and red runway end. Centre lamps use 15 m pitch, white until 900 m remaining, alternating white and red for 600 m and red for the final 300 m. Edge lights have 60 m spacing with yellow in the last 600 m. No stopway is declared. Three clearways are listed separately from pavement and confer no additional usable runway in this model.

* [CAAC AIP China, ZBAA AD 2.12–2.14](https://www.piaviation.com/api/file/airport/1895440164655239170/6a742e970a3c2a3dda5dba3f.pdf#page=15), pages 15–18. This is a public copy of the advance AIP amendment AIRAC 01/27, effective 20 January 2027 at 16:00 UTC. Threshold coordinates are blank. Both the full and reciprocal directions retain the stored frame. These published installation details make no assertion about temporary operations or the current weather category.
* [Earlier ZBAA AIP lighting tables](https://yinlei.org/x-plane10/web/doc/ZBAA.pdf#page=18), pages 18–19 as indexed. The earlier search extracts include the same six stations and slopes, wing bars and category distinctions, including the 3.2° bank for 19. The full copy above is the reproducible reference. The [older CAAC airport chart](https://airportcodes.aero/charts/ZBAA.pdf) is for layout context only. Its all-asphalt western strip predates the 2020 rebuild.
* [Capital Airports Holdings, west runway reopening](https://www.cah.com.cn/content/2020/10-21/26670.html) and [construction report](https://www.cah.com.cn/content/2020/10-14/26620.html). The operator describes two 400 m sections of cement concrete and a 2,400 m asphalt middle. These facts were accessible in the indexed operator text. The host did not serve the article pages directly to the browser. [BCIA reopening announcement](https://www.bcia.com.cn/kgggxqy/10167/10167_11796e84df554a22ba86bc070ab251f5.html) corroborates the overhaul.
* [CAAC third-runway description](https://www.caac.gov.cn/PHONE/XWZX/HYDT/200707/t20070717_19200.html) and [CAAC centre-runway end works](https://www.caac.gov.cn/XWZX/DFDT/201312/t20131223_19608.html) provide background. AD 2.12 gives 1,525 m from the eastern to the middle centreline and 1,960 m from the middle to the west. The runway ends are staggered.

## Visible differences

| Runway | Published | Stored | Interpretation |
| --- | --- | --- | --- |
| 01/19 | 3,800 × 60 m | 3,798.62 × 60 m | Pale concrete, dark broad rubber, long pale chevron pads |
| 18L/36R | 3,800 × 60 m | 3,789.22 × 60 m | Dark asphalt, bright shoulders, compact numbers and suffixes, dark unmarked pads |
| 18R/36L | 3,200 × 50 m | 3,206.48 × 50 m | 400 m concrete at each end, asphalt core, shorter aiming blocks and narrower stripe field |

The dimensions are kept separate from the wheel deck. The west runway's modelled asphalt core absorbs its 6.48 m difference. No coordinates, slopes, displacement records, takeoff choices, terminal placements or collider definitions change.

[Esri World Imagery](https://server.arcgisonline.com/ArcGIS/rest/services/World_Imagery/MapServer) was inspected at levels 17 and 18 for all six ends. Ground scales are about 1.094 and 2.189 pixels/m. Imagery acquisition dates vary and could not be confirmed. The operator's measured 400 m transitions take precedence over apparent differences of a few metres in aerial imagery.

The 18R threshold shows about 12 stripes across the 50 m runway, against 16 on the wider pair of strips. Stripes are about 30 m long. The 01/19 chevron field spans roughly four 30 m pitches. The west strip has roughly two. The centre strip's two end pads have no clearly visible yellow chevrons. Compact centre-runway designators appear about half the height of their western counterparts. At the east end, 19 has an open descending numeral. Marking positions, colour, wear contours, shoulder boundaries and individual fixture coordinates are interpretations of the images and chart. Unverified taxi lines and temporary closure crosses are omitted. The approach bars, three-lens near groups, reduced distant apertures and 20-step flash timing use the existing Pudong representation.

## Terrain and cost

A replay on public [Terrarium terrain tiles](https://registry.opendata.aws/terrain-tiles/) revealed a mismatch with the published profile. Around 947 m along the stored 18L axis the interpolated height is 72.05 m, while the published grades imply about 34.68 m. Another station falls to 7.81 m where the grades imply 33.73 m. Both differences span multiple source pixels. The data do not identify the cause.

The centre strip uses deeper foundations for the approach structures, PAPI supports and edge skirts. This removed the floating supports in the replay. It does not alter wheel height or relax launch safety checks. At up to 10 m intervals across five lateral lines, the highest terrain above the standard level plane reached 6.18 m on 01/19, 4.75 m on 18L/36R and 4.87 m on 18R/36L. Using the median would bury much more of 18L. Raising the entire strip to the largest sample would leave a gap approaching 78 m elsewhere. Check the particular Sol installation before relying on clearance. This is an independent terrain test, not a measurement in KSP.

| Strip | Near triangles | Far triangles | Near optical faces excluding PAPI | Far optical faces excluding PAPI |
| --- | ---: | ---: | ---: | ---: |
| 01/19 | 5,840 | 1,674 | 865 | 649 |
| 18L/36R | 6,438 | 1,618 | 844 | 628 |
| 18R/36L | 6,346 | 1,522 | 799 | 583 |

The approach system reuses Pudong's lamp geometry. Across the two orientations and two detail levels of each Capital strip, twelve mesh cases passed. Another 236 control exports stayed byte-identical. Neither third-party photographs nor elevation tiles are part of the install.

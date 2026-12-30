# Frankfurt Main • EDDF

## Current operator and visual evidence

The [Fraport Airport User Regulations, C2.1, effective 23 April 2026, section 1.2](https://www.fraport.com/content/dam/fraport-company/documents/geschaeftsfelder/service/richtlinien-und-zahlungsbedingungen/richtlinien/en/C2.1%20FBO%20v1.5%20EN%20in%20Vorbereitung%20f%C3%BCr%20Ver%C3%B6ffentlichung.pdf/_jcr_content/renditions/original.media_file.download_attachment.file/C2.1%20FBO%20v1.5%20EN%20in%20Vorbereitung%20f%C3%BCr%20Ver%C3%B6ffentlichung.pdf#page=6) distinguish the four strips. The [operator's runway system notes](https://www.fraport.com/en/sustainability/dialog-with-neighbors/noise-and-air/flight-operations/runway-system-and-operating-hours.html) describe the usual traffic roles. The airport normally uses the outer two parallels for arrivals. A normal use pattern alone is insufficient grounds to extinguish the centre runway's installed approach lights.

| Physical strip | Operator dimensions | Exported model | Use reflected in the artwork |
| --- | --- | --- | --- |
| 07L / 25R | 2,800 × 45 m | 2,789.61 × 45.1 m | Northwest landing-only concrete runway, light centre and dark ends |
| 07C / 25C | 4,000 × 60 m | 3,988.73 × 60 m | Both operations, broad asphalt surface |
| 07R / 25L | 4,000 × 45 m | 3,993.58 × 45.1 m | Both operations, flexible pavement despite the historical CON tag |
| 18 | 4,000 × 45 m | 3,965.41 × 45.1 m | Departures southward, no painted 36 or arrival aids at either end |

The records retain their original endpoints, width tags, launch flags and zero displacements. The earlier DFS AD 2.13 gives 3,970 m TORA for runway 18, compared with 4,000 m physical length. These are different quantities. The model does not extend the contact deck. All roles here describe scenery. Launch availability remains governed by the existing game systems.

The [Hessian survey authority's DOP20 service](https://www.gds-srv.hessen.de/cgi-bin/lika-services/ogc-free-images.ows?language=ger&VERSION=1.3.0&REQUEST=GetCapabilities&SERVICE=WMS) returned 20 cm orthophotography. All eight feature-info responses give an acquisition date of 19 August 2025. The [provider](https://hvbg.hessen.de/landesvermessung/geotopographie/luftbilder/digitale-orthophotos-true-orthophoto) is the Hessian state survey administration.

The eastern pavement beyond 25L extends roughly 550 m, with closely spaced yellow chevrons. The 25C tail is approximately 290 m with a darker central strip. Both 07C and 07R have shorter tails near 70 m, with narrower arrows at 07R. The two northwest ends have unmarked dark pads near 30 m. The west departure strip has a dark first section, pale concrete beyond, a strip of threshold keys and the numeral 18 at the north end. The switch around 1,425 m matches both the archived AIP and the orthophoto. Fraport separately reports a change in load classification after 1,500 m. All imagery measurements are approximate visual dimensions. Threshold stripe length, single touchdown bars, aiming rectangles, centre paint wear and relative colour changes follow these photographs. There are no new taxiway routes, roadside signs or assumed traffic objects.

## Lighting sources and limits

The [DFS AIP Frankfurt index effective 24 December 2026](https://aip.dfs.de/BasicIFR/2026DEC24/chapter/cce6c752c929e41f21287e647efc79d9.html) lists the [aerodrome chart](https://aip.dfs.de/BasicIFR/2026DEC24/pages/3A26DD324FBCE616463DCCBFC8BA0C55.html) and [AD 2 EDDF 1-7](https://aip.dfs.de/BasicIFR/2026DEC24/pages/9A5B8DEA72D4EA951D9A597E3669106B.html). The public web index was reachable but its embedded chart content did not load here. The numeric lighting table could therefore only be read in an [archived DFS AIP, AD 2.12–2.14 and 2-5](https://flightcharts.thermo-technik-berlin.de/_Deutschland/EDDF/ED_AD_2_EDDF_en_2018-05.pdf#page=7). The archived lighting table is dated 7 December 2017, the chart 26 April 2018. This distinction matters. No claim is made that the complete December 2026 lighting table was verified.

The archive specifies white edges, 15 m centreline spacing and the final white/red then red bands. The parallel runway approaches carry green thresholds, white touchdown lights and red runway ends. Runway 18 has departure centreline, edge and stop lights. Its far catalogue label is not a second operational direction. The archival chart and orthophotos support left banks at 07L, 07C, 25C, 07R and 25L, and a right bank at 25R. The published nominal PAPI is 3 degrees. A 3.2-degree instrument procedure is not a separate physical PAPI bank.

| Ends | Archived MEHT | Optical station on this level mesh | Approximate leading edge of the aiming rectangles |
| --- | --- | --- | --- |
| 07L / 25R | 61 ft | 361.13 m | 346 / 452 m |
| 07C / 25C | 67 ft | 398.08 m | 414 / 458 m |
| 07R / 25L | 68 ft | 404.24 m | 426 / 466 m |

The model converts MEHT to a level-deck distance as (height in metres − 0.72 m) / tan(3° − 10′), consistent with Paris and Hong Kong. The optical bank deliberately differs from a surveyed station on sloping ground. The approach systems use a nominal 900 m precision array with steady and flashing bars. The exact manufacturer, lamp counts and individual offsets are approximations. Commercial chart summaries corroborate sequenced approach lighting and threshold recognition on the parallel runways. The implementation does not model special outages, runway closures or daily tower switching.

The game axes for the 07C and 07R approach systems cross runway 18 approximately 659 m and 621 m before the respective thresholds. The model omits three outer rows around each crossing to keep lights off the independently fitted runway 18 and its shoulders. This is an explicit simulation tradeoff. It is not a claim of gaps at the real airport.

The package includes original geometry and six derived guide records. It contains no survey photos or chart images.

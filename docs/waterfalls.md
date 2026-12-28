# Waterfalls

Offline effects require Sol Earth flight, ReCivil, waterfalls and both ReAtmoLoader.Ready and ReAtmoScene.Active. Turning ReAtmo off clears them.

| Site | Latitude | Longitude | Model basis |
| --- | ---: | ---: | --- |
| Horseshoe | 43.077305 | −79.075620 | 57 m drop, 670 m arc [geonames.nrcan.gc.ca](https://geonames.nrcan.gc.ca/search-place-names/unique?id=FBOXL) · [niagaraparks.com](https://www.niagaraparks.com/wp-content/uploads/2026/11/2026-27_NP_Study-Guide_EN_Digital.pdf#page=5) |
| Victoria | −17.924440 | 25.856670 | 1,708 m wide, 108 m drop [UNESCO](https://whc.unesco.org/en/list/509) · [Victoria Falls](https://en.wikipedia.org/wiki/Victoria_Falls) |
| Iguazu Devil’s Throat | −25.695590 | −54.436340 | 150 m U bend, 82 m drop [mapcarta.com](https://mapcarta.com/19275164) · [Devil's Throat, Iguazu Falls](https://en.wikipedia.org/wiki/Devil%27s_Throat%2C_Iguazu_Falls) |
| Angel | 5.967500 | −62.535560 | 807 m main drop, 150 m base [Angel Falls](https://en.wikipedia.org/wiki/Angel_Falls) · [geology.com](https://geology.com/records/highest-waterfall.shtml) · [worldatlas.com](https://www.worldatlas.com/falls/angel-falls-venezuela.html) |
| Kaieteur | 5.175000 | −59.480500 | 226 × 113 m [Kaieteur Falls](https://en.wikipedia.org/wiki/Kaieteur_Falls) |
| Huangguoshu | 25.992000 | 105.666000 | 77.8 × 101 m [Huangguoshu Waterfall](https://en.wikipedia.org/wiki/Huangguoshu_Waterfall) |
| Skógafoss | 63.532111 | −19.511139 | 60 × 25 m [Skógafoss](https://en.wikipedia.org/wiki/Sk%C3%B3gafoss) |
| Dettifoss | 65.814667 | −16.384472 | 45 × 100 m [Dettifoss](https://en.wikipedia.org/wiki/Dettifoss) · [Visit North Iceland](https://www.northiceland.is/en/destinations/nature/waterfalls/dettifoss-waterfall) |
| Rhine | 47.677220 | 8.615830 | 23 × 150 m [Rhine Falls](https://en.wikipedia.org/wiki/Rhine_Falls) |

Crests and flow use approximate map data and artistic spray. Coordinates are viewing anchors. [© OpenStreetMap contributors](https://www.openstreetmap.org/copyright) · [ODbL](https://opendatacommons.org/licenses/odbl/1-0/)

Variable throw, accelerating strands, rising mist and downstream foam follow photo references. [File:Niagara Falls Horseshoe aerial view.jpg](https://commons.wikimedia.org/wiki/File:Niagara_Falls_Horseshoe_aerial_view.jpg) · [File:Rainbow Horseshoe Falls view from Niagara River Parkway Niagara Falls Ontario Canada.jpg](https://commons.wikimedia.org/wiki/File:Rainbow_Horseshoe_Falls_view_from_Niagara_River_Parkway_Niagara_Falls_Ontario_Canada.jpg)

Only the nearest site loads. Main-thread terrain samples feed worker meshes for rock, water, splash and mist. Two draw groups freeze on pause. Terrain, collisions and river levels remain unchanged. Coarse elevations can leave seams.

## Rainbows

With the sun behind you, look into spray 40–42° from the antisolar point. Look down at high sun. Red lies outside violet.

Daylight and active ReAtmo are required. Celestial positions drive a primary spectrum blended by density and coverage. Secondary bows, cloud occlusion and seasonal flow are omitted. [weather.metoffice.gov.uk](https://weather.metoffice.gov.uk/learn-about/weather/optical-effects/rainbows) · [courses.ucsd.edu](https://courses.ucsd.edu/2011/Fall/physics1c/Lectures/F11Physics1CLec25B.pdf#page=18)

Compare Checks/Niagara.png and Checks/Rainbow.png under fixed conditions. Only the former disables dispersion.

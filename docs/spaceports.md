# Spaceports and VAB launch sites

ReCivil includes **18 rocket sites**. Each has a visual mount and a separate candidate for a ground start in the Vehicle Assembly Building (VAB). The scenery can appear even when the launch entry is disabled or the terrain fails the launch checks.

## Enable a site

1. In flight, open **Alt+Y → Launch sites → Rocket pads · VAB**.
2. Search for a site or its short ID and check the sites you want to use.
3. Return to the Space Center so ReCivil can sample the installed Earth terrain and register eligible sites. Open the VAB and choose the new ground start.
4. To remove an entry, clear its check box and return to the Space Center.

A start requires a dry, nearly level patch. The center must lie above 0.05 m and below 15,000 m elevation. Eight samples on a 16 m radius must each be above sea level and within 0.8 m of the center elevation. The start transform is set 0.35 m above the sampled center. Changing terrain packs can change which sites pass. Career restrictions and other launch-site mods can also affect availability.

**The craft starts on terrain beside the mount.** Towers, service bridges, rails, doors and tanks can be damaged by impacts. The mount is separate from the approved ground start. A tower does not dock, load propellants or clear launch clamps. The [experimental Starbase rails](starbase.md) have their own support controls. Terrain sampling cannot guarantee clearance for a large craft or objects added by other mods. Try a small craft in a disposable save first.

## Site guide

Offsets are approximate horizontal distances in metres from the model origin to the VAB ground start. E and W indicate east and west. N and S indicate north and south. These are in-game offsets chosen for separation from the model.

| ID | Site | Offset | Features to look for |
| --- | --- | --- | --- |
| StarbaseEast | Starbase, Texas, US | 65 E | Articulated catch arms, carriage, hoist, service boom, cooling plate and switchback stairs |
| KSC39A | Kennedy LC-39A, Florida, US | 110 E, 12 N | Falcon strongback, tall access tower, glazed crew bridge and lightning tip |
| KSC39B | Kennedy LC-39B, Florida, US | 130 E, 38 S | Artemis mobile launcher, five umbilical levels and three lightning towers with suspended conductors |
| CCS40 | Cape Canaveral SLC-40, Florida, US | 110 W, 5 N | Falcon strongback, shorter crew tower and four lightning masts |
| CCS41 | Cape Canaveral SLC-41, Florida, US | 108 E, 16 N | Atlas-style service mast, separate access tower, crew bridge and four lightning protection towers |
| VAFB4E | Vandenberg SLC-4E, California, US | 98 E | West Coast Falcon layout with a low service building and two masts |
| JSLC921 | Jiuquan 921, China | 105 W, 22 N | Ten fixed decks, four open service banks, thirteen access levels and an enclosed escape chute |
| WSLC101 | Wenchang 101, China | 124 W | Long March 5 service tower with a nominal 91.7 m main structure and four perimeter masts |
| WSLC201 | Wenchang 201, China | 114 E | Shorter 85.8 m main structure serving the Long March 7 family |
| XSLC2 | Xichang LC-2, China | 96 W, 12 N | Separate service and umbilical structures with a rollback track |
| TSLC7 | Taiyuan LC-7, China | 98 E | Compact tower, folded access galleries and an upper service cabin |
| Baikonur31 | Baikonur 31/6, Kazakhstan | 113 W, 22 S | Four counterweighted Soyuz support petals, two umbilicals and split, folding service towers |
| Vost1S | Vostochny 1S, Russia | 116 E | Soyuz support ring and a parked, seven-level mobile service tower |
| CSGELA4 | Kourou ELA-4, French Guiana, France | 110 E, 14 N | Ariane 6 rollback gantry, paired yellow upper-stage arms, water reservoir and four lightning masts |
| SDSCSLP | Satish Dhawan Second Launch Pad, India | 108 W, 15 N | Mobile pedestal, paired rail tracks, three swing platforms and three lightning towers |
| TNSCLP1 | Tanegashima Yoshinobu LP-1, Japan | 96 W | Fixed service structure, mobile-launcher umbilicals, twin lightning towers and spherical storage vessels |
| Mahia1A | Māhia LC-1A, New Zealand | 48 E, 51 N | Short Electron strongback, compact tank group, equipment cabin and single mast |
| Wallops2 | Wallops LC-2, Virginia, US | 66 W, 18 N | Electron installation with two taller perimeter masts |

## Operational limits

Only **Starbase** has an articulated tower. Its default tracking and visual catch do not support a craft. The separate experimental rail-force mode requires explicit arming, close alignment and normal simulation speed. Once engaged, its four controls raise the requested height by 1 m, lower it by 1 m, stop the hoist or release support. Restore thrust before releasing. A supported craft can fall. Read the [Starbase operating notes and interlocks](starbase.md) before trying this mode.

The other 17 models are static interpretations. Folded arms, mobile towers and cranes are modeled in a fixed position. Only nearby pads use detailed bracing, fittings, lighting and guardrails. Distant models retain the main outlines and omit many small parts. Geometry checks do not establish successful KSP launches or validate physics under load.

## Hardware references

These are original visual approximations. Building dimensions, orientations, secondary equipment and the distance to parked gantries have been adapted to the local scenery footprint. Site layouts represent a mix of historical and current equipment.

- **United States.** NASA describes [Mobile Launcher 1](https://www.nasa.gov/humans-in-space/exploration-ground-systems/mobile-launcher/) and [Kennedy ground systems](https://www.nasa.gov/humans-in-space/exploration-ground-systems/facilities-used-for-sls-and-orion/). Additional context comes from [ULA's SLC-41 Starliner mission](https://www.ulalaunch.com/missions/archived-launched/atlas-v-starliner-cft) and [Vandenberg's Falcon launch coverage](https://www.vandenberg.spaceforce.mil/news/article-display/article/1050374/falcon-9-launches-from-vandenberg/).
- **China.** [China Manned Space Agency](https://www.cmse.gov.cn/fxrw/tgyhyszbhrw/kpzsa1/201109/t20110928_41155.html) describes the crew tower, fixed floors and rotating platforms. [China Aerospace Science and Technology Corporation](https://m.spacechina.com/n2014789/n2014824/c4544697/content.html) reports the two Wenchang tower heights.
- **Kazakhstan and Russia.** [ESA's Soyuz installation photographs](https://www.esa.int/et/articles/about-us/directorates/space-transportation/building-the-soyuz-launch-facility-at-europe-s-spaceport-part-two) illustrate the common four-arm support mechanism. [Roscosmos](https://t.me/s/roscosmos_gk?after=13905) describes Vostochny's 52 m service tower.
- **France.** [ESA's Ariane 6 launch complex guide](https://www.esa.int/media/ariane-6-launch-complex-processing) describes the 90 m mobile gantry, rail system, lightning protection and upper-stage arms.
- **India.** [ISRO's Second Launch Pad overview](https://www.isro.gov.in/ISRO_EN/SpaceOnWheels.html) describes the rail-mounted pedestal, repositionable platforms and lightning protection.
- **Japan.** [JAXA's Tanegashima guide](https://global.jaxa.jp/countdown/f11/presskit/tnsc_guide_e.pdf#page=14) describes the H-IIA-era LP-1 structure and 74.5 m lightning towers.
- **New Zealand and the United States.** [Rocket Lab's launch-site overview](https://rocketlabcorp.com/launch/launch-with-us/index.php) and [LC-2 opening announcement](https://rocketlabcorp.com/updates/rocket-lab-opens-launch-complex-2-confirms-u-s-air-force-payload-as-first-electron-mission-from-u-s-soil/) identify the two Electron facilities.

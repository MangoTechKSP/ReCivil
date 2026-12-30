# Launch sites on sloping terrain

The scenery and the launch start use separate ground checks. The pad, assembly hall and adjoining work areas follow their own survey heights. A parked craft needs a sufficiently flat patch of terrain even when the model is hidden. The separate ground start is deliberate. Activating a pad never disables the slope or water check.

The launch desk shows a warning beside a requested start that did not register. Select its row for details. A pad needs solid ground at the centre and at the eight samples on a 16 m radius. A height difference above 0.8 m at any sample blocks registration. An existing site with the same internal name keeps ownership. Disable and re-enable the request after resolving a conflict. Airport warnings can apply to only part of the airport.

## Xichang and Vandenberg

At Xichang LC-2 the ordinary height grid can straddle a narrow crest. Up to four passes refine the highest sample inside the actual slabs. This adds at most 32 terrain queries distributed over the existing frame budget. A flat site needs no extra queries. A crest far from the first set of high readings can still be missed.

At Vandenberg SLC-4E the track and horizontal integration facility can be at nearly the same height with a depression between them. The track now extends its side walls into the measured relief. Their depth is the greater of 2.74 m and the local relief plus 1 m. Neither the track surface nor the launch location moves.

The SLC-4E strongback has separate braces, equipment mounts, service lines and a pivot cradle. Inside the integration hall, the trusses and fixtures leave the central lane clear. Floodlight lenses and hall fittings use the existing lighting system.

## Cape Canaveral

On SLC-40, the white crew access arm has five windows, triangular brackets and a dark flexible collar. The service platforms and upper enclosure follow the [Crew-9 preflight photographs](https://images.nasa.gov/details/NHQ202409240007). The escape chute is stowed.

SLC-41 represents the Atlas V and Starliner configuration. The [exposed crew access truss](https://images.nasa.gov/details/KSC-20160815-PH_KLS01_0126) ends at the white room. The mast, transporter and supply lines follow the [OFT-2 rollout](https://images.nasa.gov/details/KSC-20220518-PH-KLS01_0237). Service routes and equipment sizes are approximate.

Both sites now extend the main foundations into the measured relief, close the ramp sides and expose the flame opening through the table. The crew arms retain their original pivots.

## Kennedy Space Center

LC-39A represents the Crew Dragon configuration seen in the [NASA Crew-5 photographs](https://images.nasa.gov/details/NHQ202210050024) and [Crew-2 night view](https://images.nasa.gov/details/NHQ202104230048). Its access arm has five window bays, a weather collar at the pivot and a separate underside support. The side lights represent glazed panels. The interior is closed. [NASA describes the 212 ft boarding level](https://www.nasa.gov/blogs/commercialcrew/2025/03/14/nasas-spacex-crew-10-arrives-at-launch-complex-39a-2/). The model uses the existing hinge and a 247 ft service body. The launch table leaves an open throat. Check both detail levels with the arm retracted and deployed.

LC-39B shows ML-1 in its [June 2019 rollout position](https://images.nasa.gov/details/KSC-20190628-PH_FWM01_0206). The lower trusses spread out to meet the platform. Service galleries, piping, a three-flight access stair and a [flame deflector](https://images.nasa.gov/details/KSC-20180516-PH_KLS01_0015) sit above the sloping approaches. The near tower distributes 662 steps over 17 levels, following the [mobile launcher fact sheet](https://www.nasa.gov/wp-content/uploads/2020/04/718660main_mobile-launcher.pdf#page=2). Riser locations and equipment enclosures are approximate. The model stays on the pad.

Both berms have deeper outer faces. At LC-39A the track also meets the independently sampled hall apron. Rebuilding the local terrain can change the bottom of the bank without changing the upper pad elevation.

## What the offline checks cover

These measurements use the generated meshes and two zoom levels of [Terrain Tiles on AWS](https://registry.opendata.aws/terrain-tiles/), with [Tilezen attribution](https://github.com/tilezen/joerd/blob/master/docs/attribution.md). Both grids derive from public elevation data and can include surface structures. Actual placement depends on the planet installation.

| Location | Previous result at zoom 15 | Revised result |
| --- | --- | --- |
| SLC-40 foundation edges | Up to 1.85 m above the surface | At least 1.06 m below the surface |
| SLC-41 foundation edges | Up to 2.55 m above the surface | At least 0.68 m below the surface |
| Xichang apron | Ground up to 1.46 m above the apron | At least 0.128 m sampled clearance |
| SLC-4E track | 5.04 to 10.31 m of open space below the unsupported stretch | Both side faces extend into the sampled terrain |
| LC-39A final track | Gaps of 1.52 to 7.74 m below the edge | Side faces reach below the sampled terrain |
| LC-39A hall junction | 10.69 m height difference | Less than 1 mm in local model coordinates |

The second grid gave 0.050 m minimum sampled clearance at Xichang. These measurements test the scenery. Some ground starts fail the slope guard on one or both grids. Verify the terrain, runway clearance and launch start in the intended installation before using a long-running save.

## Xichang LC-2

The rebuilt mobile enclosure follows the [reported 97 m height](https://news.youth.cn/gn/202112/t20211230_13371907.htm). The fixed tower and lightning masts follow [the site interview](https://news.enorth.com.cn/system/2006/08/18/001388130.shtml). The projecting cranes, service arms, rail bogies and colour scheme draw on [launch photographs](https://sichuan.scol.com.cn/ggxw/202112/58380906.html). The enclosure is shown in its launch position. The model fits 77 m of the reported 150 m track within the existing site. Setback, drains, lattice reinforcement and retaining walls are approximate.

The old model obstructed 212 of 225 clearance samples at one detail level and 207 at the other. Both revised meshes cleared the same checks. The new downhill toe reached at least 2.97 m below the two sampled terrain surfaces. The platform does not excavate the planet terrain. The existing terrain start still fails the 0.8 m slope guard on both test grids. The guard remains active even where the visible platform clears the hillside.

## Xichang LC-2 service structures

The fixed tower has three groups of projecting galleries, a recessed lift core and diagonal braces. A travelling frame supports the mobile enclosure. The close view includes axle ends, ribbed skirts, pipe risers and steel cages. The distant mesh retains the grouped decks. The [launch-site photograph](https://imgcdn.scol.com.cn/NEWS_3CCC1242AA274ABF2D627AB0582E9E05.JPG) and [oblique view](https://history.ifeng.com/c/7yBKGhHnbvb) informed the outlines and steel colours. Pipe routes, brackets and individual deck heights are artistic estimates.

The model has 42,192 triangles near and 10,235 far. Offline checks covered all four wheel rows, 385 deck samples per level and the modelled service tower travel. The launch square had 0.18 m of additional plan clearance. The separate ground-start square remained at least 27.5 m from the retaining works on a synthetic hill. These tests cannot establish actual terrain clearance or vehicle behaviour in a running game.

# Tower obstruction lights

At dusk, look towards the crowns of the ITC and Grand Gateway towers in Xujiahui, China Zun in Beijing or the Empire State Building in New York. Follow one tower for several seconds. Its red lights come on together, then fade. Nearby towers can peak at different times. During the day the red discs disappear.

## Timing and placement

Each two-second red cycle has a 56 ms rise, a plateau until 354 ms and a fade ending at 480 ms. A stable building key selects one of 64 phase offsets. The simulation approximates a synchronised red installation at 30 flashes per minute, informed by [FAA AC 70/7460-1M Change 1, Appendix A](https://www.faa.gov/documentLibrary/media/Advisory_Circular/AC_70-7460-1M_Change_1_POST.pdf#page=77). Individual sites and countries have different requirements. Colours, intensities and timing here are artistic estimates.

Authored lamps use the actual housings. Broad mast caps carry a larger depth offset so the casing does not hide the lit disc in a level view. This affects the apparent depth of the aperture only. Packed landmark meshes can reuse the distant model's fixture locations. On eligible generated buildings at least 100 m tall, the system selects up to four exterior roof vertices, separated by at least 16 m. A separate fallback uses a high point on other tall landmark meshes and skips selected historic structures.

Generated towers check nearby buildings once during tile construction. A beacon inside a taller wall or sharing another lamp's position can move up to 16 m along its own roof perimeter. Candidate positions must keep the original elevation and avoid crowding the other lamps on that roof. If the perimeter offers no better position the original light remains. It can still disappear behind real obstructions.

In 20 offline districts at a flat ground datum, 147 of 7,096 ordinary lights moved at each detail level. Near-view roof lots with every light centre hidden from all sampled directions fell from 39 to 27. The distant count fell from 38 to 26. The check used identical positions and phases at both distances. On seven measured districts the placement pass took less than 0.4% of the district worker's CPU cycles. A narrow Bangkok roof remains hidden behind nearby equipment in the close model.

## Close views of generated roofs

At the highest building detail level, approach the corner of a generated tower at least 100 m tall. A mounting shoe, shaft, collar and red cover remain visible between pulses. The lamp centre stands 68 cm above the roof. At close range the aperture has a nominal radius of 32 mm. It grows with distance from 16 to 90 m, reaching the existing 18 cm far-field radius. The screen-space filter still sets a minimum size. The 82 landmark models without custom housings now use the same hardware and close-range aperture as ordinary buildings. The fixture disappears with the owning renderer on collapse and returns on repair. Custom lanterns retain their own apertures.

The hardware uses one shared mesh with 162 vertices and 320 triangles. A district stores positions and damage keys in 160 m cells. At normal zoom and full precision the renderer tests the nearest 160 m, or 85 m in light mode, then submits visible fixtures in groups of at most 256. It reads the same missing-lot mask as the building. Nothing is submitted in map view, on distant districts or without GPU instancing. Those paths retain the original building lights when the buildings are visible. The mount has no separate collider, light component or shadow draw.

An offline test casts 1,800 centre rays through the actual hardware at five-degree increments from 60° below to 60° above horizontal. The redesigned housing clears all the rays. Nearby parapets, other buildings and steep views outside the sample can still obstruct the light.

## Shared corners

When two generated roofs cannot separate coincident lamp positions along the perimeter, the connected roofs can share one clock. They retain their original damage owners, so removing one roof cannot extinguish the other. Roofs clipped by a tile boundary keep priority. Two incompatible boundary clocks remain separate to avoid breaking either adjoining tile.

The cuts between timing bands now sit one sixteenth of a band farther from the tile centre. This keeps two adjacent clipped wings on the same clock at a Pudong corner without linking the damage owners. A flat-ground replay of nine tiles checked 3,413 lamps per detail level. All co-located heads in each tile agreed. All four pieces of the sampled cross-tile roof selected the same phase. Unrelated roofs can still share a phase.

## Grand Gateway 66

Both Xujiahui towers retain the twelve red apertures around their office floors. The highest of these sits at 224.90 m. Each tower now has a thirteenth aperture 16 cm above the unique 262 m sail tip. It follows the same clock and power as the other lamps. The [owner's exterior photograph](https://www.hanglung.com/getmedia/a55df852-8eb3-4686-ba16-8dec03419ce6/20210601_GG66-Award_EN_Final.pdf#page=2) shows the crown geometry. The fixture location is a modelling inference.

## Surveyed buildings

On the HSBC Main Building in Hong Kong, lights sit on four outer pipes of the tallest mast groups. The Tokyo Bunkyo Civic Center has a lamp on the antenna axis. At One Blackfriars in London it sits at the high end of the inclined rim. The four screens of Shenzhen's Dabaihui Plaza each carry their own lamp at the tip. These are estimated fittings on modelled structures.

The comparison covers 648 camera positions per tower, using a 600 m radius with bearings sampled every 5 degrees and nine elevation angles below the light. A view counts when at least one lamp centre is clear. A roof can still screen a lamp in a steep view.

| Building | Before, near | After, near | After, distant |
| --- | ---: | ---: | ---: |
| HSBC Main Building | 357 | 648 | 648 |
| Bunkyo Civic Center | 468 | 484 | 487 |
| One Blackfriars | 385 | 400 | 409 |
| Dabaihui Plaza | 436 | 648 | 648 |

Across 912 landmark models of at least 95 m, 785 have authored light positions and 82 use a shared fixture. Forty-five have no signal, including selected historic silhouettes and models below the placement threshold. The maximum measured difference between the two detail levels was below 0.1 mm in a fixed local coordinate frame. These figures describe model consistency. Actual installation coordinates were not surveyed.

## Three skylines

- The [Kuwait Towers](https://whc.unesco.org/en/tentativelists/5933/) have concrete shafts that measure 20, 18 and 12 metres across at ground level. The model groups enamel plates into staggered panels on the reservoir shells and leaves clear openings for the viewing galleries. Each shaft carries a signal.
- In Tokyo, [Tange Associates](https://www.tangeweb.com/project/modegakuen/) describes the three school towers inside a tapered shell. The model has three vertical ribs, an outer diagrid and a glazed skin over recessed floors. The three lights align with the ribs.
- At the [Kenyatta International Convention Centre](https://kicc.co.ke/the-view-from-the-top-kicc-rooftop-draws-kenyas-young-visitors/), four lights sit beyond the roof deck. A stepped, glass-fronted gallery projects above the shaft. The adjacent conical auditorium has a separate roof and columns.

These are original interpretations. The fixture positions, colours and dimensions of individual components are estimates. The helipad is scenery.

### Smaller fittings

The Torch Doha, Wembley Stadium, Brooklyn Tower and Bitexco Financial Tower had offsets of 18 to 35 cm between the close and distant models. The new housings use the same centre and clock across both models. The offline view test covers 20,736 camera positions at 20, 85 and 600 m. Differences in visibility between models fell from 1,744 views to 1,356. The Wembley arch still blocks some steep lines of sight.

## Beijing and London

Each tower uses four lanterns. The posts on China World Tower 3A sit on the four corner uprights. On 3B they align with the apex of a truss on each side. At The Shard the last glass chord on each of the four tallest blades sets the mounting point. Both detail levels and the packed model use the same optical centres. Fittings and flash patterns are model estimates.

## Raised roofs

In a Bangkok district, four narrow roof sections over a tower retained their lights above a five-metre gap after a collapse. In the offline replay, damaging the supporting tower leaves all 424 lights available. Destroying it leaves 420, including after reloading at either level of detail. Nearby cooling equipment can move to an unobstructed bay on the same roof. No lights or equipment are moved between buildings.

This support check runs on a primary collapse of an ordinary building at least 100 m high. It considers low raised sections that end within 2 m above the supporting tower. It skips ambiguous spans, modelled landmarks, tile edges and sections with another possible support. Each qualifying section still has its own record and loses power when its queued fracture is built.

## Television towers

The red lanterns at the Oriental Pearl Tower, Macau Tower, Kuala Lumpur Tower and Berlin TV Tower sit on the mast axis. In close views the cap has a gasket, a fluted lens, retaining rods and a weather hood. Farther away a simpler housing keeps the same optical centre. The signal replaces permanently glowing painted antenna sections. Shanghai now retains thirteen painted sections in both models.

Berlin uses three radial lights on each of the model's 270.5, 302.5 and 334.5 m bands. The tip light shares their clock. The [Berlin operator's illustration](https://tv-turm.de/wp-content/uploads/2024/01/Turm_Karte_Kinder_E_RZ.pdf) and [Shanghai's visitor guide](https://english.shanghai.gov.cn/en-ScenicSpots/20231205/19a5f5184eca45728fd57a4d4c8efc61.html) provide tower references. The fixture layouts, colours and timings are model estimates.

The table counts clear rays to the top light at peak power on the detailed geometry. Each tower was sampled from 600 m, at 72 bearings and nine viewing angles from 5° to 45° below the signal. The revised distant representations also cleared all 648 rays per tower. At nearly vertical angles the shaft can still block the aperture.

| Tower | Previous | Revised |
| --- | ---: | ---: |
| Berlin TV Tower | 469 | 648 |
| Macau Tower | 487 | 648 |
| Kuala Lumpur Tower | 487 | 648 |
| Oriental Pearl Tower | 553 | 648 |

## Short flashes at low frame rates

The two white beacons average their existing pulse over the preceding frame. The calculation integrates the two smooth edges and the plateau in the vertex shader. It adds no timers, per-light objects or history buffers. A paused clock uses the instantaneous value. Exposure is limited to half a second, so an extended stall or a jump in simulation time can still skip a flash. Timing follows [Unity scaled shader time](https://docs.unity3d.com/2019.4/Documentation/Manual/SL-UnityShaderVariables.html), independently of the wall clock.

In a constant 10 fps replay, 17 of the 64 possible phase offsets previously missed an entire 75 ms daylight pulse. The averaged signal recovered all 64. Offline checks cover 6 to 240 fps and a sequence of uneven frame intervals. The time-integrated signal is conserved before display clipping. Peak brightness can fall when a long frame spans a short pulse.

## Roof visibility

The table counts camera positions with a direct view of at least one lit centre at peak power. The Merdeka column of interest is the top light alone. Each test uses the packed mesh, 72 bearings, nine angles from 5° to 45° below the crown and a camera distance of 600 m. Buildings nearby, weather and other obstructions are excluded.

| Building | Before | After | Change |
| --- | ---: | ---: | --- |
| Hong Kong International Commerce Centre | 28 | 648 | Four casings meet the roof rim. |
| Shanghai World Financial Center | 411 | 648 | Both ends of the observation ridge flash together. |
| Shanghai Tower | 410 | 648 | Three brackets sit on the outside roll. |
| Merdeka 118 | 409 | 624 | The optical centre clears more of the flared tip. |

At Merdeka the twelve lower casings now use horizontal mast directions. The detailed ribs support each barrel. The distant proxy omits some housing geometry and can leave a gap of up to 59 mm. The top signal can still disappear behind the cap. The [Shanghai Tower architect](https://www.gensler.com/projects/shanghai-tower) and [Merdeka contractor](https://news.samsungcnt.com/en/features/engineering-construction/2024-09-merdeka-118-an-engineering-marvel-and-the-worlds-second-tallest-building/) describe the buildings. Lamp positions are inferred from the models.

## One World Trade Center

The [installer](https://www.flashtechnology.com/freedom-tower/) identifies the [FTB 205 white system](https://www.flashtechnology.com/wp-content/uploads/2020/03/FTB-205-High-Intensity-White-Strobe-with-Single-Enclosure.pdf). The model places one optical proxy on the mast axis at 541.55 m. It represents the aviation signal separately from the decorative spire illumination. The clock runs at 40 flashes a minute. Its envelope lasts 75 ms in daylight and 180 ms at night, with a smooth transition between them. The settings use the L-856 timing ranges in [FAA AC 150/5345-43J](https://www.faa.gov/documentLibrary/media/Advisory_Circular/150-5345-43J.pdf#page=23). The model does not reproduce measured candela, individual sectors or the precise installation.

The white lamp uses the existing vertex tint to select the pulse. Light gain, damage keys and the far-light filter still apply. At 20, 85 and 600 m, the packed mesh cleared all 2,376 sampled centre rays from 30 degrees below the horizon upward. From much farther below, the mast can hide the signal. Moving the glow farther towards the camera made the distant mesh disagree with the close view.

## Burj Khalifa

The [owner](https://www.burjkhalifa.ae/the-tower/structures/) describes a white xenon signal at 40 flashes a minute. The [lighting supplier](https://www.flashtechnology.com/burj-khalifa/) identifies the high-intensity system. The model keeps the existing lamp on the tapered spire at 827.655 m and uses the white strobe clock with a separate phase. An increased optical offset keeps the mast from covering the centre at low angles. At 85 and 600 m range, each of the three model paths cleared all 3,312 tested centre rays from 65 degrees below the horizontal upward. The optical offset is at most 1.50 m, so a thin object closer to the lamp than that can appear behind it. The physical mast, casing, collision mesh and damage owner are unchanged.

## Jin Mao Tower

The [owner](https://www.chinajinmao.cn/jinmao/dyyw/swzp/2024/12/I1314613670000459776.html) lists a height of 420.5 m. The red pulse sits within the model's tapered cap at 420.15 m. Its housing depth shifts the projected disc towards the viewer. Placement is inferred from the model. In the near, packed and distant views the revised lamp cleared 8,424 of 8,424 sampled centre rays at elevations of −45 degrees and above, up from 8,397. Part of the disc can still be hidden. Neither landmark requires an extra lamp or draw pass.

## Emirates Towers

Both fixed spire heads keep the existing red timing. The apparent depth offset has increased from 0.78 to 1.14 m along the viewing ray. This moves the visible disc clear of more of the tapered casing. The attached model does not move. Thin objects within the offset distance can still lose occlusion priority.

A CPU comparison of 1,800 camera angles at each distance found two remaining disagreements between packed and distant visibility per tower, down from 55 on the office tower and 49 on the hotel. From steep angles the shaft can still hide a lamp.

## Distant lights

A lens can project to less than one pixel. Sampling only at pixel centres could produce extra dark frames during a pan. The shader now derives the projected radius from camera depth at the lens. Below 1.5 pixels it blends in a quadratic filter. A narrower linear filter takes over below a half-pixel radius to reduce light leaking around foreground edges. The red, green and blue energy of the original disc is distributed over at most three pixels on each axis. Very dim outer samples are discarded to avoid painting opaque dark squares. The near disc retains its rim and hot core. No extra texture, draw call or light object is required.

Run `python tools/obstruction_lights.py` to check the shader constants, timing and 15 radii with 1,024 positions apiece. A separate 96 × 96 sweep at peak power and a half-pixel radius found 22.9% completely dark positions before filtering and none after. These are CPU samples of the emission term with no occlusion, exposure or post-processing. A one-pixel foreground edge can still leave some glow visible around its sides. The filter writes opaque depth. Check anti-aliasing, background windows, dusk contrast and camera motion in flight.

## Shared boundaries

The two halves of a high-rise can arrive as separately clipped map features. When a roof crosses just one tile boundary along a measurable segment, the lighting clock uses the position of the cut and the source height. At corners and isolated points the local clock remains in use. For 53 sampled distant districts this brought 66 mismatches among 69 coincident lamp pairs down to zero. All 10,765 interior or otherwise excluded lamps retained their previous timing. Close but distinct roofs can now flash together when they have the same height and fall into the same one of 32 boundary bands. Differently cut or differently tagged features can still disagree. The two meshes keep separate damage ownership, so removing one half does not remove the neighbouring half.

## One International Finance Centre

In Hong Kong the four apertures now sit at 210.08 m on the model, above the 209.98 m rib tips. With the camera level, all 288 centre rays clear the roof in both models. Previously 32 cleared it at close detail and 40 in the distant model. At one degree below the horizontal there are fewer clear centres in the distant model, 240 instead of 264. The height is a model adjustment, not a survey of the installed lights.

## Damage and distance

The damage record for a generated lot uses its outline and rounded source height. Deriving that height from the placed roof and foundation could move half-metre values across a rounding boundary when terrain samples changed. A Manhattan outline with a 101.5 m tower reproduced the error on a controlled 3 cm change of terrain. The same four lights now follow the same building at either detail level. A half-metre tie has a separate damage key even if another building on the same outline has the adjacent whole-metre height. This distinction leaves the seed used for window details alone. Changed footprints, distinct data sources or coincident parcels can still be ambiguous.

Records are local to the current flight. The first damaged building needs no per-area lookup table. A second damaged building creates an index for the remaining records. Replaying still follows housing order. Run `pwsh -File tools/MapTests/DamageReplayChecks.ps1` to check repeated hits and area isolation. The test uses 4,096 lots and 2,048 damage records, then changes the capacity and recreates the housing. Separately, the stock checks verify aperture ownership and power after collapse.

## Intermediate levels

The [CITIC Tower corner-access system](https://www.coxgomyl.com/project/citic-tower/) and [Ping An facade access record](https://www.manntech.com/wp-content/uploads/2017/08/Manntech-Ping-An-Finance-Center-Shenzhen-Case-Study.pdf) document service floors. The following light positions are artistic estimates on the model. They have not been surveyed on either building.

Four lamps sit on the corner ribs of China Zun at 348.05 m. The two Ping An levels sit on steel folds at 285.75 m and 459 m, with four fixtures on each. They share the clock of their own crown. Across near, distant and packed meshes, the three levels were sampled every 5° at elevations of −12°, 0° and +12°. Each of the 1,944 views retained at least two unobstructed lamp centres. The twelve lamps add 24 triangles per detail level in total.

## Roof edges and distance changes

At the International Commerce Centre in Hong Kong, four lenses sit 12 cm above the 484 m metal rim. The New York by Gehry lamps clear the drums at 8 Spruce Street. A CPU check at 85 m used 72 horizontal directions and 25 points per disc. The Hong Kong roof went from zero visible samples to 6,592 of 7,200. All 288 centre rays cleared the roof.

Eleven towers had a shift over half a metre between detail levels. The Shanghai World Financial Center moved its lamp almost 70 m because the highest vertex changed ends. The close model now checks the distant location against real top faces. A gap over 12 cm or insufficient roof height leaves the original seat in place. The eleven revised positions agree within 11 cm. Some edges of the glow are more occluded at 600 m. All sampled centres on those roofs remained visible. There is no per-frame search.

The city shader animates one quad per aperture using Unity time and the existing night and power controls. Changing the view does not restart the cycle. No light objects, timers or physics bodies are created per lamp. Test twilight, damage, close and distant views and pauses on graphics hardware. CPU previews use simulated glow and window lighting.

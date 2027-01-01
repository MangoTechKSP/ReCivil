# Taxiways and vehicle exclusions

To drive on a ReCivil taxiway in flight, enable airport scenery, **Runway collisions** and **Taxiway and apron collisions** in **Nature**. The new **Collisions and durability** page controls obstacles and impact resistance separately. All of these switches are independent of airport registration in the editor.

## What the model covers

The shared layout places a parallel 24 m lane alongside the runway, with two 26 m returns, a curved yellow centreline and runway holding marks. On the way to the runway the two solid lines come first, followed by two broken lines at close range. Lit layouts use flush green markers down the centre and blue lights beside the lane. Paint, lighting and support use the same left or right side. Detailed fittings fade with viewing distance. The green and blue lights use batched geometry.

The [FAA AIM lighting](https://www.faa.gov/air_traffic/publications/atpubs/aim_html/chap2_section_1.html) and [marking conventions](https://www.faa.gov/air_traffic/publications/atpubs/aim_html/chap2_section_3.html) informed the visual treatment. Dimensions and placement are adapted for play. These are simplified connections based on runway data. They do not reproduce each airport's published taxi diagram and cannot be used for navigation.

For the included airport data, 2,660 existing layouts and the separate [Shuttle Landing Facility](shuttle-landing.md) retain their ground connections. A further 401 secondary strips have a parallel lane, including 47 on the opposite side. For 720 strips no new layout was selected. The planner checks nearby runways and terminal areas. It can skip a lane when the active space centre overlaps it. Extra lanes do not add gates or departure points. A clear pavement footprint does not imply wingtip, landing gear or terrain clearance.

## Vehicle boundaries

Generated road traffic, including bicycles, avoids mapped airport polygons, runway and apron reserves, the space centre and modelled launch compounds. Roads outside the boundary can still carry traffic. A road that crosses an airport can have active sections on either side. These masks affect ReCivil vehicles. They do not delete the visible roads, parked aircraft, pedestrians, player craft or vehicles from other mods. Generic passenger stands retain their bridges and safety cones without parked apron buses or baggage tractors.

The airport footprint combines available map polygons with estimated rectangles. A missing boundary can leave gaps or suppress traffic on a neighbouring road. Recheck third-party space centre locations after switching sites.

## Checks in flight

- Inspect CYVR 08L and CYHU 06R from both ends. Compare near and distant pavement and confirm the side of the parallel lane. Look for obstructed turns or shoulder lights inside an apron opening.
- Enter a test flight through map view and roll from a primary apron to the runway. Check taxi support after returning from map view and after changing vessels. Disable taxi support away from the pavement and check that it releases.
- Inspect the space centre, a launch yard and a road crossing an airfield. Watch for cars between lanes, inside apron boundaries and on reloaded tiles. Traffic should continue outside. Repeat at dusk and with airport rendering off.

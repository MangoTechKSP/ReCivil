# Flight verification

The headless suite checks generated geometry, local motion, collisions, data loading and packaging. Use a disposable save on a GPU-equipped computer for the following checks. The coordinates describe simulated locations. They are unsuitable for navigation.

## Optional BDArmory Plus integration

Check KSP.log for the nuclear explosions connection. In a disposable flight, keep solid collisions off, enable both damage controls and load a district with ordinary buildings and a landmark. Trigger one delayed NukeFX event and check that the count stays unchanged during the delay, then increases once per affected building. Check that adjacent tiles and landmark roofs respond. Allow the mesh queue to drain. Switch detail levels, leave the district and return. Confirm that damage survives without a second blast. Use **Repair all** and verify the buildings and ground cover return.

Repeat with paintball mode on, with each damage control disabled in turn and with a zero building multiplier. Confirm no blast damage in each case. Restore normal settings and check a conventional explosion separately.

## Airports

On a backed-up save, choose a small plane and test a terminal on each side of a runway. Compare the selected apron with the offline diagram. Confirm that the plane faces the taxiway. Taxi slowly across the seam to the parallel strip, turn at both exits and cross onto the runway. Check for wheel snags and terrain clipping. Inspect one turn with a remote camera and check map transitions. With the craft clear of the deck, turn off taxiway contact and revisit the Space Center. A saved apron departure should disappear. Choose a runway end and check that it returns. Confirm that unselected and third-party sites are unchanged.

1. Start in full-scale Sol Earth flight. Open **Launch sites → Airports**. Select a runway end and use **Preview in Position**. Search KDEN, ZBAD, EGLL, OMDB, KJFK, WSSS, RJTT, LFPG and YSSY. Check each runway direction. Selecting the reciprocal end should move the preview to the opposite threshold and change the heading by 180°. Cancel before moving and confirm that the original vessel stays put.
2. Star one airport, clear the query and reopen the panel. Verify the saved entry survives a restart. Confirm that starring an airport leaves SPH unchanged. Enable the airport to request all runway ends, return to the Space Center and inspect the hangar launch choices. Use a small test aircraft with extended landing gear. If the terrain is uneven, use Position to inspect the runway first. Record any height or orientation error. Confirm that disabling the option removes only ReCivil sites on the next visit to the Space Center.
3. Check runway lights at dusk and painted numbers from both directions. Check parallel and crossing runways for terminal interference. On a fresh install or after upgrading from Beta 31, confirm that wheels rest on the runway with airport scenery enabled. Repeat in map and remote-camera views. Turn off Runway collisions in Nature, reload the flight and verify that the preference persists and wheels now contact the underlying terrain.
4. Compare the 48 terminal studies listed in the [airport catalog](airports.md). Denver uses tent peaks, Beijing Daxing a radial roof and oculus, London Heathrow a vaulted roof with exposed trusses and Dubai a curved shell with an inset skylight. Check the hand-built roofs against the mapped halls, replacing duplicated buildings and watching for material changes across distance levels. Some gate positions and service areas are estimates.

5. On EGLL 09L, inspect the 306.93 m displacement and the undisplaced opposite end. On KJFK 13R and 31L, check 622.71 m and 994.56 m respectively. Check the threshold stripes against the green lights, arrows and approach arrays. Confirm the red lights and deck remain at the pavement ends. Compare both SPH and in-flight starts with the selected threshold. Check a concrete surface for flicker when taxiing. Inspect LEMD, OTHH, VTBS and KIAD from both the apron and the terminal side.

## Starbase

Follow the [tower control procedure](starbase.md) to test launch detection, the service interlock and visual alignment.

Open **Launch sites → Rocket pads → Starbase → Preview in Position**. Check the height and descent setting. Review before confirming. Inspect the mast from a safe distance. Within 5 km, use Nature to disable tracking, change height and opening, and park the arms. Large vertical moves should open the arms first. Check pause and high warp. For automatic tracking approach slowly, aligned with the mount. With rail forces disabled, neither tower nor arms should constrain a vehicle.

In a separate disposable flight, follow the experimental support procedure. Keep thrust available, confirm that a tilted or off-center craft cannot engage, then test a centered hover and gradual load transfer. Compare one-metre lifts in both directions. Check the stop control, map view and position-transfer lock. Restore thrust before testing the manual and ascent releases. Confirm that no support or pending request survives a craft change or a reload.

## Cities and wildlife

Inspect the clock faces of Elizabeth Tower, the Petronas bridge and facade, the Capitol colonnade and the platforms on the Oriental Pearl Tower. Compare near and distant views. Check that street entrances and roof details disappear at distance. Try a glancing impact on a slope and a direct impact on level ground. Observe the rebound, settling and repairs. Follow the [ecology checks](ecology.md) in both standalone and compatible Parallax installations.

## Performance

Use the same save, camera, field of view and time of day. Record frame time, main-thread time, peak memory, draw calls, visible objects and pauses when crossing tile boundaries. Compare normal and performance modes at the same range. Repeat with streaming disabled. A lower triangle count alone does not demonstrate a higher frame rate.

## Close detail checks

- Approach an equipped runway from both ends in daylight and darkness. At the same distance from the lamps, raise the camera from well below to well above the nominal three-degree approach. Check all five red and white patterns and compare the cockpit and external views.
- Inspect a parked jet from the stand and from above. Check the wheels, engine clearance and bridge connection. Fly away and confirm the aircraft is absent from the distant mesh.
- At maximum complexity, inspect a Manhattan low-rise block and a residential street outside New York. Look for landing braces, awning stripes and rooftop rack clearance. Lower complexity and reload the same parcels. Confirm the extras disappear.
- Inspect Paris from the front and the apse of Notre-Dame, then circle the Pantheon. Watch for flicker on overlapping arches or trim. Check that stripes stay on the moving zebra at close range.

## Close scenery and debris

Orbit Taipei 101, Marina Bay Sands and the Seattle Space Needle. Revisit from a distant tile and confirm that railings and facade details disappear cleanly. Inspect the base of a mangrove and a willow crown from ground level. Compare the foliage shader with the solid cards on the CPU review sheet. For a repeatable impact on an ordinary building, compare late panel contacts at maximum damage detail and medium detail. Check that the rubble stays fixed during a floating-origin shift.

## Destination controls

Open Destinations in the editor and enter a name with no matches. Open Launch sites, inspect both lists, then go back. Check that the original query and category remain intact. Repeat after selecting an airport by ICAO and a rocket pad by name. Verify each opt-in independently. On a small flight window use the launch tab.

With the ReCam 1.0.14 release installed, check that every original control still works. Drag away from the new shortcut before releasing, then repeat while opening the map. Neither case should leave the mouse captured. Resize until the shortcut no longer fits and open the same window from the sidebar.

## Map view

Enable runway contact and enter map view with a packed orbiter above 24,000 m. A missing radar height can appear as −1 m. It must not trigger a physical runway query there. In a 3,600-frame replay at 100× warp the unknown-height case went from 3,600 searches to zero. Verify low flight with unknown height separately. Physical support must remain available there. A remote camera near an airport may still request its visible scenery.

At Starbase, repeat a map round trip while stationary, with a moving carriage and with support attached. On an ordinary map entry the hidden camera has no usable coordinates. ReCivil hides the idle tower and its three work areas once and retains their meshes. Normal range selection resumes on return. Check that the same mechanism is still present, its position updates after a floating-origin change and an unoccupied tower is disarmed. During support or solid-contact operation the existing physical path takes priority. Switch vessels and leave the low-flight envelope to test disposal.

Run `pwsh -File tools/MapTests/StarbaseMapChecks.ps1` for 600 hidden frames, 600 support frames and a partial yard. Run `pwsh -File tools/MapTests/DeskLayoutChecks.ps1` for closed, hidden and reopened windows. The tracking station, space centre and editor wait for a fresh layout before redrawing. Check input focus, a late toolbar click and reopening after a window loses focus. In a managed replay, removing unused layout groups saved 368 bytes per closed layout event. This measurement does not predict a frame rate.

Perform a round trip near a group of pads, then near a Great Wall section. Check for flicker, buried sites and stale positions. Change vessels, KSC and detail while in the map. At the new location, only current sites should appear. Leaving the flight envelope or disabling scenery must release retained roots. Check that a previously hidden or destroyed site stays hidden. Repeat during arm motion and while a model is being prepared.

The offline test `pwsh -File tools/MapTests/SceneParkingChecks.ps1` exercises the real parking, tick and cleanup methods with simulated scene objects. In 600 consecutive parked frames, 24 pad roots and 72 wall pieces each hid once. On a return to the same location each received a new transform before reactivation, with no mesh requests. The check does not time Unity renderer activation. With solid contacts enabled, destruction disabled and time warp at most 4×, active pads instead follow their terrain positions under hidden renderers. Confirm the wheel deck and pad independently. Return with a pending impact to check that ground fire can start after the first rebase.

Load a large city at low altitude in external flight view. Pan the camera with the default range, then repeat with 25 km. Open the map for 30 seconds and return to the same craft. Record the transition frames separately from steady map frame times. Compare against the same save with ReCivil disabled, using matching terrain, weather, time warp and view settings.

- Verify that traffic, buildings, falling debris and smoke stay hidden. Return during a collapse and check that debris resumes without a jump in simulation time.
- Repeat with an occupied user platform, a runway deck and a taxi apron. Test low-speed building contacts with destruction on and off. Enable only tree trunks and enter map view. Confirm that no tree contact remains until the flight view resumes. Check the Starbase support procedure independently.
- Switch off destruction and enable solid buildings. Stay near a wall in map view, move to a second district and return during a collision. Confirm that only the new location takes contact and that returning to the flight camera leaves no misplaced burn marks.
- Change vessels, go on rails and leave the low-flight region. Check that the old airport and coverage mask never appear at the new location.
- With Mirage coverage installed, verify that the map shows the original global night lighting. Return to a stationary city, then repeat after damaging a building or moving away.

The offline checks count calls to the real map and airfield logic against simulated Unity objects. They exercise visibility, transforms, contacts, parking, rescan and mask invalidation. They cannot predict a frame rate. Run each PowerShell script in a fresh PowerShell 7 process from the repository root.

```powershell
pwsh -NoProfile -File tools/MapTests/MapFrameChecks.ps1
pwsh -NoProfile -File tools/MapTests/AirfieldsChecks.ps1
dotnet run --project tools/MapTests/MaskChecks.csproj -c Release
```

# Flight verification

The headless suite checks generated geometry, local motion, collisions, data loading and packaging. Use a disposable save on a GPU-equipped computer for the following checks. The coordinates describe simulated locations. They are unsuitable for navigation.

## Airports

1. Start in full-scale Sol Earth flight. Open Position and expand Airport departures. Search KDEN, ZBAD, EGLL, OMDB, KJFK, WSSS, RJTT, LFPG and YSSY. Check each runway direction. Selecting the reciprocal end should move the preview to the opposite threshold and change the heading by 180°. Cancel before moving and confirm that the original vessel stays put.
2. Star one airport, clear the query and reopen the panel. Verify the saved entry survives a restart. Enable the SPH option, return to the Space Center and inspect the hangar launch choices. Use a small test aircraft with extended landing gear. If the terrain is uneven, use Position to inspect the runway first. Record any height or orientation error. Confirm that disabling the option removes only ReCivil sites on the next visit to the Space Center.
3. Check runway lights at dusk and painted numbers from both directions. Check parallel and crossing runways for terminal interference. There should be no wheel contact with the synthetic surface unless runway collisions are enabled. Test the map and remote-camera views while stationary.
4. Compare the nine roof profiles listed in the [airport catalog](airports.md). Denver uses tent peaks, Beijing Daxing a radial roof and oculus, London Heathrow a vaulted roof with exposed trusses and Dubai a curved shell with an inset skylight. These forms share a representative concourse footprint. Real gate positions and local taxi charts are outside the scope of this version.

## Starbase

Follow the [tower control procedure](starbase.md) to test launch detection, the service interlock and visual alignment.

Use the Starbase shortcut from Airport departures. It sets 220 m above the terrain with descent disabled. Review before confirming. Inspect the mast from a safe distance. Within 5 km, use Nature to disable tracking, change height and opening, and park the arms. Large vertical moves should open the arms first. Check pause and high warp. For automatic tracking approach slowly, aligned with the mount. Neither tower nor arms should constrain a vehicle.

## Cities and wildlife

Inspect the clock faces of Elizabeth Tower, the Petronas bridge and facade, the Capitol colonnade and the platforms on the Oriental Pearl Tower. Compare near and distant views. Check that street entrances and roof details disappear at distance. Try a glancing impact on a slope and a direct impact on level ground. Observe the rebound, settling and repairs. Follow the [ecology checks](ecology.md) in both standalone and compatible Parallax installations.

## Performance

Use the same save, camera, field of view and time of day. Record frame time, main-thread time, peak memory, draw calls, visible objects and pauses when crossing tile boundaries. Compare normal and performance modes at the same range. Repeat with streaming disabled. A lower triangle count alone does not demonstrate a higher frame rate.

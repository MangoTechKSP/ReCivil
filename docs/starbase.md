# Starbase tower

The tower is an original, approximate reconstruction of the original orbital pad at [Starbase, Texas](https://liftoffwatch.com/rockets/starship?fleetStage=stacked). The mount is centered at 25.997° N, 97.156° W. It is visual scenery. The model never applies forces, captures a booster, transfers resources or modifies a craft.

## Operate the tower

Open **Alt+Y → Nature** within 5 km of the mount. The parked carriage is 86 m above the pad. Disable tracking for manual control. The carriage opens the arms before a large change in height. **Park arms** clears both automatic requests.

For a visual approach, use the active vessel and enable **Track nearby vessel**. Arm the visual catch separately when the reference point is within 90 m horizontally and between 0 and 165 m above the mount. The readout measures horizontal offset and signed vertical velocity at the pad. The target starts at the craft reference point. The **Catch pin height offset** slider moves it from 50 m below to 80 m above that point. The offset is vertical in the tower frame. It does not detect pin geometry or compensate for vehicle tilt. Set it before arming. Switching vessels or leaving the tower resets the offset. The rails are 2.8 m above the carriage.

- Inside 12 m, the tower checks height and speed. Hold within 1.4 m of the center, within 1 m vertically of the rails, below 2 m/s overall and 1.2 m/s vertically for 0.65 s to start closing. The predicted horizontal error two seconds ahead must also be within 1.8 m. The estimate assumes constant surface velocity. Once aligned, the predicted exit limit increases to 3 m. Signed east and north readings identify the direction of the current error.
- The service arm requires an unarmed, nearly stationary craft within 4 m of center and between 14 and 135 m high. The catch arms park before the boom swings over the mount. Movement cancels service. The carriage waits for the boom to retract.
- An ascent faster than 1.5 m/s within 15 m of center triggers launch clearance. Tracking returns to park. Changing vessels, leaving the local view, packing or exceeding 4× warp clears the requests.

Test the timing and alignment with your own vehicle before relying on the visual cues. Flight control remains entirely with the pilot.

## Experimental VAB entry

Enable **Show Starbase East in the VAB** under **Position → Airport departures** and return to the Space Center. The new ground launch point is 65 m east of the visual mount. It does not rely on an orbital mount collider. It checks the center and eight terrain samples on a 16 m ring. A sample at or below sea level or more than 0.8 m above or below the center prevents registration. The check does not account for the footprint of an arbitrary craft or scenery from other mods.

Disable the switch and revisit the Space Center to remove the entry. Test with a backed-up save and a small vehicle. An editor or career restriction can hide the site. These checks cannot establish in-game spawning or stability on a headless build.

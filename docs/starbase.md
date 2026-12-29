# Starbase tower

The tower is an original, approximate reconstruction of the original orbital pad at [Starbase, Texas](https://liftoffwatch.com/rockets/starship?fleetStage=stacked). The mount is centered at 25.997° N, 97.156° W. By default the arms only follow the craft. An experimental mode can support its weight at normal speed. The tower has no docking port or resource connection.

## Model configuration

This reconstruction follows the circular mount used during [Flight 5](https://www.spacex.com/launches/starship-flight-5/). The six support legs, twenty clamp positions, service lines and cooling plate belong to that configuration. The catch arms carry raised rails and deep trusses with braced roots. The overhead sheaves, hoist ropes, work platforms and disconnect arm have separate travel paths.

The fully deployed service plate has only about 15 mm of model clearance around a perfectly centred cylinder of 4.5 m radius. Even small protrusions or an off-centre approach can use up this gap. Check your craft with the plate retracted first. These are model dimensions. Verify physical clearance with each craft.

## Operate the tower

Open **Alt+Y → Nature** within 5 km of the mount. The parked carriage is 86 m above the pad. Disable tracking for manual control. The carriage opens the arms before a large change in height. **Park arms** clears both automatic requests.

For a visual approach, use the active vessel and enable **Track nearby vessel**. Arm the visual catch separately when the reference point is within 90 m horizontally and between 0 and 165 m above the mount. The readout measures horizontal offset and signed vertical velocity at the pad. The target starts at the craft reference point. The **Catch pin height offset** slider moves it from 50 m below to 80 m above that point. The offset is vertical in the tower frame. It does not detect pin geometry or compensate for vehicle tilt. Set it before arming. Switching vessels or leaving the tower resets the offset. The rails are 2.8 m above the carriage.

- Inside 12 m, the tower checks height and speed. Hold within 1.4 m of the center, within 1 m vertically of the rails, below 2 m/s overall and 1.2 m/s vertically for 0.65 s to start closing. The predicted horizontal error two seconds ahead must also be within 1.8 m. The estimate assumes constant surface velocity. Once aligned, the predicted exit limit increases to 3 m. Signed east and north readings identify the direction of the current error.
- The service arm requires an unarmed, nearly stationary craft within 4 m of center and between 14 and 135 m high. The catch arms park before the boom swings over the mount. Movement cancels service. The carriage waits for the boom to retract.
- An ascent faster than 1.5 m/s within 15 m of center triggers launch clearance. Tracking returns to park. Changing vessels, leaving the local view, packing or exceeding 4× warp clears the requests.

Test the timing and alignment with your own vehicle before relying on the visual cues. Flight control remains entirely with the pilot.

## Experimental rail support

**Use a disposable save.** After engagement the tower applies forces to the active vessel. A vessel that loses support can fall. Do not save or reload while suspended. Check vehicle clearance and keep attitude control and engines available. No in-game stability or structural test has been performed.

1. Set the pin offset before arming. Use a vertical control point and hover at normal speed. Select **Arm visual catch**, then **Enable rail forces (experimental)**. Both switches start off. The visual setting alone has no effect on vessel physics.
2. Hold while the arms close. Rail engagement requires the arms within 0.1° of closed, horizontal error at most 0.75 m, pin error within 0.35 m, speed at most 0.8 m/s, rise at most 0.35 m/s and a control axis within about 10° of vertical. A grounded or packed vessel and an EVA kerbal are ineligible.
3. Wait for **Rails engaged**. Gradually reduce thrust while watching the acceleration readout. At rest without thrust the spring should compress by about 0.27 m on Earth. Maintain attitude control. If the readout disappears, restore thrust immediately.
4. Use **+1 m** or **−1 m** to move the hoist at up to 0.3 m/s. **Stop hoist** holds the current carriage height. Watch for ground and tower intersections. The simulation infers a contact point from the configured offset and has no collision model for pins, engines or other hardware.
5. Restore thrust before pressing **Release rail support now**. The rails cannot pull down on an ascending vessel. Changing craft, accelerating time, leaving flight or exceeding the support envelope releases the craft. Opening the map alone preserves a supported craft. Position transfers are unavailable while supported.

The fixed-step controller gives each distinct dynamic rigid body the same acceleration. The compressive spring is capped at 22 m/s² and lateral centering at 3 m/s² per horizontal axis. The system does not command attitude, change velocity directly or alter a craft file. Support releases beyond a 2 m radius, above 3 m/s speed, above 1.2 m/s climb or outside the permitted height and tilt limits. Tracking and forecast interlocks may release earlier. The numerical tests exercise a point mass with gravity and constant thrust. Part flex, engine transients, staging and the KSP physics integrator require a flight test.

## Experimental VAB entry

Open **Launch sites → Rocket pads · VAB**, enable **Starbase East** and return to the Space Center. The new ground launch point is 65 m east of the visual mount. It does not rely on an orbital mount collider. It checks the center and eight terrain samples on a 16 m ring. A sample at or below sea level or more than 0.8 m above or below the center prevents registration. The check does not account for the footprint of an arbitrary craft or scenery from other mods.

Disable the switch and revisit the Space Center to remove the entry. Test with a backed-up save and a small vehicle. An editor or career restriction can hide the site. These checks cannot establish in-game spawning or stability on a headless build.

# Vessel contacts and breakage

The flight renderer keeps one damage history per lot and flight. Normal vessel sweeps and supported weapon events share the same health and fracture budgets. The response is an artistic game effect. By default, the sweep adds no forces to a craft. The optional [solid obstacles](collisions.md) use physical contacts at low speed and can damage a craft.

* The center sweep uses surface-relative velocity. The separate part sweeps include motion of the sampled point relative to the vessel center, so a rotating extremity can leave a different mark. Only part of the vessel's mass contributes to an outlying contact.
* An ordinary wall uses the nearest real footprint edge, including courtyard boundaries. Roof and floor contacts use a vertical normal. Authored landmarks use the nearest triangle from the detailed collision mesh.
* Contact angle, position across the frontage, elevation and occupied footprint area affect the amount of game health consumed. A shallow pass can detach a strip of panels in the direction of travel. Internal members have a narrower release area. Small scrapes accumulate before replacing a mesh.
* Debris leaves the contact area first. A direct hit can produce an asymmetric release wave, with upper pieces continuing along the incoming direction. The existing limits on live fragments, dust, wind, rubble and simultaneous animations still apply.
* Weapon integrations can also hit trees, actors, road sections and lamps. Resistance settings apply before recording damage. Turning off damage or resetting the scene retains the existing behavior.

## Neighbouring structures and flybys

A direct collapse can send one delayed wave into neighbouring loaded tiles. The reach and smoke spread grow with the height of the source. The simulation ranks structures by exposure and can affect up to 24 per wave. Secondary damage cannot start another wave.

In Japan, loaded planes in flight can trigger damage to nearby scenery without a collision. The proximity test covers buildings, trees, traffic and pedestrians within 250 m and can start fires. Yasukuni Shrine has its own 500 m trigger. Scripted collapses do not propagate. These events only affect scenery. Landed craft, EVA characters and packed vessels do not trigger them.

## CPU checks

Run `StructureHealth.CheckImpacts()` alongside the existing contact checks. It compares equal-energy contacts at different angles, heights and offsets, tests a roof and an inclined landmark triangle, rejects invalid inputs, compares local and total release counts and checks propagation timing. The ordinary collapse constructors remain available for geometry previews and weapon integration tests.

# Vessel contacts and breakage

The flight renderer keeps one damage history per lot and flight. Normal vessel sweeps and supported weapon events share the same health and fracture budgets. The response is an artistic game effect. It does not simulate engineering performance, add forces to a vessel, or modify KSP vehicle physics.

* The center sweep uses surface-relative velocity. The separate part sweeps include motion of the sampled point relative to the vessel center, so a rotating extremity can leave a different mark. Only part of the vessel's mass contributes to an outlying contact.
* An ordinary wall uses the nearest real footprint edge, including courtyard boundaries. Roof and floor contacts use a vertical normal. Authored landmarks use the nearest triangle from the detailed collision mesh.
* Contact angle, position across the frontage, elevation and occupied footprint area affect the amount of game health consumed. A shallow pass can detach a strip of panels in the direction of travel. Internal members have a narrower release area. Small scrapes accumulate before replacing a mesh.
* Debris leaves the contact area first. A direct hit can produce an asymmetric release wave, with upper pieces continuing along the incoming direction. The existing limits on live fragments, dust, wind, rubble and simultaneous animations still apply.
* Weapon integrations retain their supplied damage, accumulation, rebuild queue and release timing. Turning off damage or resetting the scene retains the existing behavior.

## CPU checks

Run `StructureHealth.CheckImpacts()` alongside the existing contact checks. It compares equal-energy contacts at different angles, heights and offsets, tests a roof and an inclined landmark triangle, rejects invalid inputs, compares local and total release counts and checks propagation timing. The ordinary collapse constructors remain available for geometry previews and weapon integration tests.

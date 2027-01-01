# Collisions and durability

Open the ReCivil flight window from the game toolbar or the ReCam shortcut and select **Collisions and durability**. All six options start off, including on upgrades from an older beta. Preferences are shared across flights on this installation.

For a forgiving flight, leave everything off. A glancing pass can damage scenery without turning a wall into a physical obstacle. **Restore easy damage** clears all six options in one action. It leaves the master damage setting, existing damage and flight support settings alone. Use **Repair all** to reset damage.

## BDArmory Plus

ReCivil observes ordinary explosions and nuclear detonations separately. Neither requires solid building colliders. Enable **Impact damage** and **BDArmory building damage** in flight. Both default to on. Paintball mode, zero global damage or zero building damage in BDArmory suppress the effect. Map view, pause, relocation and warp above 4× suspend the adapter.

Only active, loaded scenery participates. Disabling ordinary buildings leaves registered facilities and landmarks eligible. Nuclear damage uses BDArmory's reported game radius and the distance to the nearest modeled surface, including roofs and glazing. Close hits can collapse a tower. Hits near the edge may leave a breach. Building resistance still applies. EMP and visual effects do not create additional hits.

Damage is recorded immediately. ReCivil replaces up to three building meshes per frame, or one in the lighter mode. A dense district may take time to settle. **Repair all** clears flight damage, including ground-cover clearings.

The expected connection line in KSP.log is `[ReCivil] BDArmory connected: nuclear explosions`. A missing or incompatible NukeFX interface leaves other supported channels available. Third-party effects that bypass both `NukeFX` and `ExplosionFx` are outside this integration.

## Solid obstacles

Choose buildings and facilities, tree trunks, both or neither. An enabled solid obstacle can stop or damage your craft. Keep clear of walls and trunks while changing these settings. Existing runway, apron, platform and tower support have separate controls. Changing these switches does not enable a departure site.

- Contacts are local to the active craft and pause above 50 m/s. Higher speeds use swept visual damage. The collider count beside the heading reports the currently registered obstacles.
- At normal detail, the system selects up to 48 building surfaces within 145 m and 28 upright tree trunks within 64 m. The lighter setting uses 20 surfaces and 12 trunks within 35 m. The building range stays at 145 m.
- Trunks use a narrow capsule. Leaves and small branches remain passable. Tree colliders are released in map view, during relocation and above 75 m from the terrain. Building contacts follow nearby districts in map view.
- Glass can lose a local pane before the building fails. An opening in a glazed surface can still have a floor, frame or wall behind it. Visual damage and native collisions can run together.

## Impact resistance

The four groups operate independently of solid obstacles. Use building resistance alone to require harder hits without adding physical walls. Switch on both building options to allow a wall to stop a slow craft without collapsing.

| Group | Effect when enabled |
| --- | --- |
| Buildings and facilities | Ignore light strikes. Contact angle and position affect the work that reaches the structure. Only a quarter of the excess above the threshold counts. |
| Tree trunks | Low-speed contact below 9 m/s no longer fells a tree. A direct damage event needs at least 25 game damage units. |
| Roads and street furniture | A road section or lamp takes four times the damage to break. |
| Road vehicles | Motor vehicles withstand lighter strikes. Pedestrians and bicycles keep their normal reactions. |

These are gameplay thresholds. They do not estimate real-world impact forces. Switching modes does not repair existing damage.

## What can change

An awning, balcony or roof unit can transmit a strike to its building. Overpasses and lower roads have separate heights. A missing span can take its lamps out of service. Local traffic at a gap is removed and does not plan a detour. Some fixtures, plantings and decorative details share their parent structure's damage state. Runway surfaces are split into sections so damage can remove the underlying pavement in the same section. Ordinary rolling and deck support have separate checks.

The record lasts for the current flight. Replacing a visible district can restore the damage and pending collapse effects. Returning from a scene change or loading a save starts a new flight record. Terrain, effects, stock game buildings and other mods' scenery are outside these controls.

## Flight checks

Use a disposable save. Check a slow taxi beside a trunk and an ordinary building with all six switches off. Repeat with each obstacle enabled separately, then compare a light strike with a harder one at the same height. Confirm that **Restore easy damage** releases both types of obstacle. Test the launch facility and the tree line after changing vessels. Fly over a damaged overpass, leave the district and approach again. Check that lamps attached to the missing section stay dark and other roads remain visible. Repeat at dusk, after a transition to map view and after **Repair all**.

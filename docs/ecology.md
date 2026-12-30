# Wildlife and woodland

ReCivil uses mapped meadow and forest masks on loaded near tiles. Geographic bands choose potential herds, not surveyed animal positions. Look for zebra in the southern African interior, caribou in northern North America and Scandinavia, pronghorn on the western North American plains, or deer in Nara and Richmond Park.

Each local herd probes parallel, tile-local routes up to 180 m long on mapped terrain. On [unmapped offline terrain](wilderness.md), the normal budget allows up to 480 m. Routes longer than 180 m use a 30-minute cycle. Reloading a herd restores the migration phase from universal time. Open routes from 28 to 180 m support a twelve-minute feeding cycle based on universal time. Animals graze locally when blocked. The local cycle stays within its tile. The [seasonal routes](migration.md) reconstruct the moving group on adjacent tiles. EVA proximity and approaching vessels trigger a head lift and flight response. The existing vessel collision test still excludes EVA. The renderer draws up to 24 animals or eight in performance mode.

At high detail the forest grid spacing falls from 12 to 9.5 m. Silver birch, Mediterranean cypress and acacia add regional crowns and simplified distance meshes. Inventoried and hand-placed trees retain their original assignments. Each [regional form](forest-notes.md) has an approximate crown contact volume. Broken trees use the original family meshes.

## Searching for resident groups

A padded test of the district bounds skips the candidate loop outside the supported habitats. Ordinary habitat uses the first 128 candidates. A park overlap or a featured location retains the full 384 attempts. The same terrain, road, building and water checks still apply to every accepted position. Seasonal migration uses a separate path.

The offline comparison covered 106,389 grid and region samples. Across 734 districts before featured overrides, 610 skipped the resident search, 109 used the shorter loop and 15 retained all attempts. These figures describe search work, not population counts or frame times.

## Resident groups

Elephant families and lion groups use open savanna in selected regions of Africa. Hippos choose dry banks near water. River depth and swimming are outside this release. Sheep use selected pastures. A matching latitude alone cannot place a group. The ground mask and available space still have to fit the animal. The positions are simulated, so a flight over a named reserve may encounter no herd.

The migration category in Destinations tracks the three long-distance ground routes and fourteen bird routes by simulation time. Local groups use a shorter feeding cycle. Only loaded animals interact with the vessel. The renderer keeps its limit of 24 visible ground animals, or eight in performance mode.

## Flight checks for a GPU-equipped installation

1. Enable vegetation without Parallax scatter. Verify trees are visible outside the active space center and absent from its exclusion zone. Disable vegetation and check that hand-placed trees remain.
2. Approach a grazing herd on EVA to within 12 m. Check the startle pose, faster stride, recovery and lack of EVA collision damage.
3. Observe a broad meadow for twelve minutes at normal time. Check travel in both directions, grazing stops and avoidance of roads and water. Revisit after a floating-origin shift.
4. Compare near and far crowns at 109 m. Enable performance mode and confirm reduced draw distance and a lower animal cap.

## Migrating geese

Fourteen illustrative regional flyways follow estuaries, lakes and coastal approaches. Geese fly at 15–17 m/s on continuous outbound and return legs with 310 m turns. Universal time determines each flock’s progress across tile boundaries, even when the scenery is unloaded. Terrain samples every 64 m or less provide a smoothed height envelope. The routes are artistic approximations without obstacle surveys, seasonal tracking or physical collisions.

With animals enabled, follow the Hudson north from New York Harbor toward the George Washington Bridge. Look near 205 m above the water. Other routes cross Tokyo Bay, the Thames and Laguna Madre near Starbase. Check that birds hold a V while alternating between flapping and gliding. A predicted close approach by the active vessel makes the formation rise and resume flapping. Pause, change camera targets and return to check continuity. Fast-forward, then return to normal time and check that the formation has advanced.

The normal budget is two flocks of thirteen birds, with articulated wings within 380 m at normal zoom. Performance mode allows one flock of nine with articulation within 180 m. Beyond that distance a single silhouette mesh replaces the articulated parts. The headless geometry check is `Flyway.Check()`.

## Ground cover

Look for groups of saplings and fan-shaped ferns under tree cover, violet and yellow blooms in open meadows and low rock clusters at higher elevations. Placement follows the existing near-ground mask and deterministic spatial patches. Burn marks replace the burnable plants with scorched tufts. Performance mode retains grass and stones and skips the extra understory batches.

## Land animals in 1.3.3

Look for bison in open Yellowstone and northern Great Plains meadows, moose in boreal clearings in North America and Scandinavia, and gemsbok (southern oryx) on Kalahari grassland. These regional ranges are illustrative. Habitat still requires a loaded tile with mapped grass, suitable slope and clear ground. The climate-based wilderness option can supply approximate habitat outside the offline atlas.

The new animals have distinct meshes and gaits. Bison have a shoulder hump, thick limbs, broad muzzle and beard. Moose have long legs, a hanging throat bell, palm-shaped antlers and a high step. Oryx have facial stripes, long tapered horns and a quicker diagonal trot.

Approach on EVA. A startled animal warns calm companions from its own group within 36 m once. Indirect alerts last 2.6 seconds and cannot chain. Compare the bison’s longer pause and glance toward the source with the oryx’s rapid escape. Move away and check that normal grazing resumes. The original 24-animal draw limit (eight in performance mode) remains in effect.

## Coat and head detail

Zebra stripes now share the barrel and neck surfaces. A raised crest, tapered tail brush, dark muzzle, ears and nostrils move with the existing rig. Gemsbok flank markings are part of the coat mesh, with ridged horns and visible eyes. Bison have curved horn tips and ears. Moose have nostrils and brow highlights. Impala rump markings now appear on both sides. Duplicate caribou shoulder geometry was removed. The animation and instancing APIs are unchanged.

## Returning to a herd

A fallen resident keeps its identity when a tile reloads. The renderer samples the current terrain at the resting place and checks the same surface restrictions used by living animals. A new runway clearance, a flooded bank or an unsafe slope can hide the body. Once the spot is safe again, the resident returns at the corrected elevation and stays dead. Other members retain their individual routes.

## Group travel and disturbance

Members of a migratory group now use the shortest of their parallel, previously validated corridors. They share the same turning points along the migration axis and the same feeding cycle. An animal without a safe 28 m corridor stays in its original clearing. Different turning speeds and escape responses can still separate companions temporarily.

A new breach can startle nearby land animals within 78 m. A full collapse can affect animals within 210 m, including loaded herds on adjacent tiles. A delay based on distance at 343 m/s precedes the response. Animals closer to the impact stay alert for longer. This is a behavior cue without a sound asset. Reloading settled rubble does not send a new alert. Each animal has one pending cue, and a stronger disturbance can replace a weaker one.

For a flight check, watch a herd from outside its normal avoidance radius. Trigger a collapse near the edge of the occupied tile. Compare the timing of the head lift and escape response for individual animals on each side. Move away, revisit the rubble and check that the previous impact does not replay.

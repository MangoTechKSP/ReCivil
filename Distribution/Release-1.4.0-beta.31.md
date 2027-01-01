# ReCivil 1.4.0-beta.31

## BDArmory Plus scenery damage

- ReCivil now observes the separate NukeFX detonation event. Loaded buildings and handcrafted landmarks can collapse even with solid obstacles disabled. An accompanying EMP does not count as a second hit.
- Damage falls off with distance to the actual structure. ReCivil records building damage before processing roads, actors and vegetation. It prioritizes landmark collapses while keeping the existing per-frame mesh budget.
- Large clearings use local spheres instead of enumerating potential grass roots throughout the affected area. Repairing scenery clears these records.

Enable **Impact damage** and **BDArmory building damage** in flight. BDArmory paintball mode and zero damage multipliers suppress hits. Only loaded scenery is affected. Other mods that bypass BDArmory Plus explosion events may behave differently.

## Installation and testing

Replace the old ReCivil folder with the one under GameData in the single ZIP for Windows, Linux or macOS. Keep the existing Sol requirements listed in the README. BDArmory Plus is optional and is not bundled. The separate CKAN file is for testing.

The adapter was checked against BDArmory Plus 1.13.1.0 assembly metadata and an isolated Harmony fixture. Offline tests exercised China Zun and Shanghai World Financial Center at both detail levels. Live detonation timing, visual behavior and frame time still need verification in KSP.

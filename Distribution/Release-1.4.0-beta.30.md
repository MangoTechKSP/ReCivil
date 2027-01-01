# ReCivil 1.4.0-beta.30

## Street trees and lighting

- Temperate deciduous trees lose leaves with the local season. Close trees have branching silhouettes and finer twigs. Evergreens keep foliage. The nearest trees use a larger share of their existing mesh budget for wood.
- In gaps in aerial coverage, the forest generator uses mapped land cover, regional canopy data and terrain. Tree positions in those gaps are estimates. Roads, water and protected runway areas still exclude generated trees.
- Avenue and side-street lights have a continuous S-shaped arm, a short tail, a tapered mast and a slim LED housing. Look underneath for the three lens banks. Shared meshes switch resolution with distance. A broken fitting loses its street illumination.

## Runways

- The active stock KSC runway on Sol Earth moves up 3 m at all three facility levels. The light fixtures, collision surfaces and spawn points move with it. The base extends down on supported readable meshes. The launch pad keeps its original elevation.
- ReCivil airport strips now sample across the pavement and beyond the thresholds. A second check accounts for terrain that loads later. Adjustments wait while a nearby loaded craft relies on the surface. Sharp features between samples or beyond the probe height may still protrude.

## Shanghai

- Both Grand Gateway 66 towers have sloping circular openings, inner walls and exposed supports. The internal collapse model stops below the openings.
- The lower gallery of the Shanghai World Financial Center sits on the solid sill of the trapezoid. The opening has the same proportions at both detail levels.

## Installation and testing

Install the single ZIP for Windows, Linux or macOS. Merge its GameData directory into the KSP installation, replacing the old ReCivil folder. Keep the existing Sol requirements listed in the README. The separate CKAN file is for testing.

This beta uses offline mesh and simulation checks and a headless Unity build. Live wheel contact, terrain streaming, seasonal transitions, lighting and frame time still need verification in KSP.

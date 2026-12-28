# Regional forest forms

All 14 tree forms share one instanced foliage material. The nearest oak and spruce can use individual blade meshes under the existing specimen limit. Other nearby trees use branches and wind-responsive foliage. The distant crown preserves the species silhouette with fewer branches. The new species reuse the existing bark, leaf and crown shader paths.

| Form | Placement cue | Shape | Near / distant triangles |
| --- | --- | --- | --- |
| Silver birch | Northern woodland | Pale stem, dark lenticels and a loose drooping fringe | 672 / 28 |
| Cypress | Mediterranean belt | Narrow, upward-growing sprays | 674 / 28 |
| Acacia | Dry southern Asia and Africa | Lateral forks ending in shallow umbrella crowns | 674 / 32 |
| Weeping willow | Temperate banks close to mapped water | Hanging curtains with slender tips | 670 / 29 |
| Eucalyptus | Australia | Peeling bark and blue-green leaves on open forks | 617 / 26 |
| Maple | East Asia and northeastern North America | Red and copper fans with paired winged seeds | 666 / 32 |
| Cedar | Pacific coastal forests and some Japanese stands | Dark tiers of folded sprays | 658 / 24 |
| Mangrove | Tropical WorldCover class 95 below 20 m | Low crown with branching stilt roots | 646 / 25 |
| American sycamore | Eastern US lowlands, especially near mapped water | Heavy, angled forks with mottled, pale upper bark | 654 / 32 |
| Jacaranda | Open or built-up planting masks in selected warm regions | Arching limbs with scattered violet flower clusters | 645 / 32 |
| Kapok | Selected lowland tropical forests | Buttresses and a raised, spreading crown | 634 / 32 |

## Placement

The terrain and land-cover checks run before procedural species selection. Municipal inventory records retain their original positions and transforms. Hand placements and explicit broadleaf, pine and palm assignments keep their models. The procedural pass reserves a small gap around accepted inventory records even on tiles without a land-cover layer.

The jitter, acceptance, species and pose of each procedural candidate depend on its cell. Adding a local exclusion leaves candidates elsewhere in place. A continuous lattice crossing tile boundaries controls stand density, smaller gaps and species mix. It wraps across the antimeridian. The familiar forest and meadow candidate budgets still apply. A changed procedural layout can move trees relative to an earlier release.

The distribution is an artistic approximation. Satellite cover cannot identify a species or a surveyed trunk. Elevation and geography guide the mixtures. The bright maple and flowering jacaranda use fixed colors throughout the year. Tall tropical trees are compressed to fit the scenery scale.

## Ground layer and contacts

At full detail, fern patches and 126-triangle sapling groups share the existing sample positions under tree cover. Flowering shrubs are less frequent in shade. The open meadow retains yellow and violet flowers. Burn marks affect the new saplings. Performance mode skips the added understory batches.

An analytic trunk and a single ellipsoid approximate each standing tree. The cypress has a narrow contact volume, the acacia and jacaranda have low wide crowns, and the kapok leaves open space beneath its branches. Snapped trees and offscreen shadow casters still use one of the three base families. There are no per-tree physics objects. Extra draws depend on which species and detail levels are visible.

## Botanical references

The designs use original procedural geometry. The [North Carolina State Extension guide to American sycamore](https://plants.ces.ncsu.edu/plants/platanus-occidentalis/) describes irregular crowns and exposed pale bark. The [University of Florida IFAS jacaranda profile](https://edis.ifas.ufl.edu/publication/ST317) documents its open habit, arched branches and terminal flower panicles. [Oregon State University](https://landscapeplants.oregonstate.edu/ceiba) and the [Florida Museum](https://www.floridamuseum.ufl.edu/caribarch/education/ceiba/) illustrate the buttresses and elevated horizontal branches of silk cotton trees.

## Flight review

Compare crown spread just inside and outside 109 m at normal zoom. Check a narrow cypress and a broad acacia from the side and above. Follow a bank to inspect changes in the riparian mixture. At ground level, check the fern and sapling groups, then toggle performance mode and inspect burn marks. Static CPU projections approximate cutout coverage and lighting. They cannot verify GPU shadows, runtime wind, contact timing or frame rate.

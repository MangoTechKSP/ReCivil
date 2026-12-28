# Regional forest forms

Five additional tree silhouettes share the existing instanced foliage material. Close models use tapered branches and wind-responsive leaf clusters. Distant crowns use 3D ellipsoid projections centered on the same growth points. Distant trees have at most 32 triangles each. The independent model check allows up to 680 for each near tree.

| Form | Habitat heuristic | Model detail |
| --- | --- | --- |
| Weeping willow | Temperate areas close to mapped water | Raised scaffold branches with hanging curtains |
| Eucalyptus | Australia | Pale curved trunks, open forks and drooping blue-green leaves |
| Japanese maple | Temperate East Asia | Low fans of red and copper foliage |
| Western red cedar | Western North America | Drooping sprays on a tapering evergreen crown |
| Mangrove | Tropical coastal WorldCover class 95 | Arching stilt roots and dense, low crowns |

The habitat rules give regional character. They do not identify individual species from satellite data. Foliage colors are fixed, including the maple cultivar. Existing street inventories, explicit masks and hand-placed trees retain priority. The original deterministic placement, density, collision proxies, generic fallen-tree meshes, grass scorching and shadow budgets remain in use. The number of additional instanced draws depends on how many regional forms and detail levels are visible together.

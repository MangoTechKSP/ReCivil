# Forests and meadow detail

## Where to look

On steep, wooded terrain, compare two sides of a valley with similar slope and canopy cover. On a level meadow, compare a walking view with a low pass. The maximum detail setting adds smaller tufts close to the view focus. Moving the model detail slider below maximum removes that extra pass. Performance mode draws four fans per grass patch in place of eight.

## Tree distribution and colour

The full-detail mountain rule uses the length of the local gradient in dense measured woodland. The former sum of the two absolute rises biased growth toward the cardinal directions. The change is restricted to closed cover and keeps the existing treeline, ground masks and cliff checks. A tile containing only sparse background paths, parks or water can still support natural forest. Protected, built-up and surveyed areas retain their own placement rules.

Dense tropical stands use a regional palm mixture. [Muscarella et al. (2020)](https://doi.org/10.1111/geb.13123) informed the distinction between American and other tropical forests. The species choices remain estimates. The model varies secondary crown size with measured canopy. A small warmth value travels with each stem across distance changes and damage. Registered urban trees keep their locations. Snow and atmospheric shading still affect the final colour.

A synthetic 30-degree hillside produced trees at all 24 tested orientations, up from four. Interior probes on 34, 36, 39 and 43 degree test slopes stayed clear. Across 29 selected mountain tiles the stem count rose from 565,713 to 709,320. The mean projected canopy fraction increased from 23.36% to 29.27%. Generating ten timed high-detail examples took about 22% more worker CPU cycles than the preceding forest revision. Additional storage averaged about 678 KiB per sampled mountain tile. These samples emphasise mountains and do not represent a global average.

## Beta 12 grass density and cost

A 512 by 512 texture holds four procedurally drawn fans of curved blades. Each full patch uses 32 vertices and 16 triangles. Ground slope tilts the patch. Root shading, varying green tones, seed heads and a slight twist break up the silhouette. Maximum detail adds four-fan patches within 10 m, fading over the outer 2.5 m. The extra pass checks meadow masks, terrain height, water, obstacles, fire and protected sites.

Seven matched 1280 by 720 CPU projections used a level meadow, 1.43 m eye height, 48 degree vertical field of view and nine degrees downward pitch. The middle column uses the same primary placements as the maximum setting, with the extra nearby pass disabled.

| Measure | Previous grass | New primary patches | Maximum detail |
| --- | ---: | ---: | ---: |
| Visible ground covered by grass | 6.02% | 34.38% | 41.01% |
| Empty 64 px squares in the lower 448 rows | 43.37% | 15.82% | 6.73% |
| Raw grass fragments per screen pixel | 0.061 | 1.276 | 1.537 |

In this sample the extra pass averaged 15.6 instances and about 124 triangles in one extra instanced draw. At 13 m overhead the extra pass contributed nothing. Raw fragment counts include transparent pixels before alpha and depth rejection. The maximum setting increases the grass raster count about 25 times over the former sparse blades. Actual GPU time, frame pacing, fine mip detail and shimmer need testing on graphics hardware.

## Beta 13 blade edges

The geometry trims two corners of each fan and follows the existing texture coordinates. A narrower root section and varied seed maturity reduce the long straight edges that showed through at walking height. Vertex, triangle and draw counts are unchanged. The same seven camera positions now show 43.63% coverage at maximum detail and 22.14% in the light mesh test. Raw fragments fell 7.46% and 7.12% respectively relative to Beta 12. About 9% more samples survived the alpha cut. These changes can affect GPU time in opposite directions. Some visible clusters and flat roots remain.

## Beta 15 clearings and canopy

A small runway or building reservation used to suppress secondary growth across the whole tile. Growth now respects the local clearance margin. Denser mountain stands gain secondary conifer crowns above 450 m. In 29 terrain cases the same 709,320 roots produced a projected closure of 30.07%, up from 29.27%. The forest worker used about 4.8% more cycles in a separate 17-case comparison. A check across 31 inventory tiles in New York, Paris and Washington preserved all 111,901 registered trees. The inventory colours stay unchanged.

The grass fans now follow the upper blade tips more closely and put less surface below ground. Across seven software views at 1280 × 720, maximum-detail coverage changed from 43.63% to 43.54% and raw fragments fell 9.59%. In light mode coverage changed from 22.14% to 22.02% and raw fragments fell 9.73%. Geometry counts are unchanged. These figures describe samples in a software rasterizer. They do not predict frame rate.

# Forests and meadow detail

## Trees without local imagery

Registered trees and explicit planting rules keep their own placement. For procedural trees, a classified orthophoto pixel has priority, followed by the local WorldCover cell. A zero in either mask means the next source can be used. A missing or unreadable optional mask no longer discards the district's vector features. Mapped woods and parks can supply trees in gaps. Both the main and short-range passes check elevation, slope, water, roads and reserved ground.

With wilderness enabled, a rural tile containing only supported roads, water, park boundaries, woods or grassland can also use the [offline canopy index](wilderness.md). A low percentage now produces scattered stands instead of rejecting the whole tile below a 70% average. The same regional samples and continuous density field apply across the road. A mapped wood can remain wooded where the regional estimate is low. Mapped grass and meadows stay open. Town buffers, survey reservations, built parcels and unrecognised features prevent this broad fill. Completely unmapped rural tiles retain the climate fallback.

The index summarises historical cover over several kilometres. It cannot locate individual trunks or identify recently cleared parcels. No additional download or per-frame map lookup is required. The tile worker reuses the sampled neighbourhood with the existing page cache and candidate limits.

Run `pwsh -File tools/SceneryChecks/SceneryChecks.ps1` for the CPU checks. A level test tile with the same woodland strip, road, river, meadow and runway reservation produced 3,246, 10,747 and 35,576 stems at synthetic background cover levels of 0%, 23% and 89%. These counts include the mapped woodland and illustrate model behaviour only.

## Forests from low flight

Distant tiles submit compact groups of crowns using the available orthophoto classification, ESA WorldCover or regional tree-cover density. Vector roads, water, open ground and occupied parcels cut the canopy. The trees represent stands where the input is a cover map. Registered tree locations still control the detailed nearby canopy. The far draw has a separate, fixed instance budget and does not allocate tree colliders or casters. Shore plants follow mapped water edges on the dry side.

## Wind moving across a meadow

Grass bends in the same direction across neighbouring patches. An integer number of cycles per tile preserves wave phase at the edges. The shader compensates for each tuft's rotation. Both the ten-fan and twenty-fan meshes use one float per instance in the existing vegetation property buffer. Planted garden fans share the same buffer with wild grass.

The Beta 25 wind test over 1,536 views at four quality settings preserved all 239,085 submitted transforms, including non-grass models. The full setting submitted 712,204 grass fans over 384 views. The warm loops allocated no managed memory in the offline test. The test does not measure native property uploads, GPU cost or the effect of anti-aliasing.

Dense canopy groups reserve their final storage once during tile construction. In a 30-tile mountain replay this reduced allocation during canopy construction by 65.7%. All 743,056 tree transforms and tones stayed the same.

## Where to look

On steep, wooded terrain, compare two sides of a valley with similar slope and canopy cover. Walk through a meadow, then fly over the same patch at 5 and 25 metres. The detail slider changes how far the denser ground cover extends. Performance mode also uses a lighter patch mesh.

## Beta 26 meadow layer

The 1024 × 1024 atlas contains four groups of leaves. The bake resolves the crease and twist of each blade, leaves gaps between the roots and adds slender seed heads. It uses the same texture lookup as before. The colour of a tuft is tied to its heading and stays fixed as the wind moves through it.

The renderer places extra tufts on staggered rows with stable offsets. Individual patches taper off at different distances to avoid a visible circle around the camera. The near layer has a shorter range in performance mode. The entire footprint must clear blocked ground and pavement. Local exclusion zones, charred ground, altitude limits and terrain checks also apply.

At full detail the extra layer reaches up to 25.9 metres horizontally. In performance mode it reaches 13.35 metres. In a software projection of 24 matched views per setting, the change from Beta 25 was as follows.

| Measurement | Beta 25 | Beta 26 |
|---|---:|---:|
| Ground covered in walking views | 47.56% | 88.74% |
| Ground covered within four metres | 30.51% | 80.06% |
| Empty sample blocks | 11.84% | 0.03% |
| Oblique views at 13 m | 15.42% | 48.67% |
| Vertical views at 24 m | 15.25% | 28.12% |
| Walking views in performance mode | 24.65% | 71.70% |
| Raw grass fragments per screen pixel, walking | 1.09 | 5.00 |

The vegetation cache grows by about 213 KiB per grove renderer. CPU cycles for the walking placement step increased by a factor of 1.79 in this replay, with no recurring managed allocation. Raw fragments include transparent areas before depth rejection. These counts do not predict frame rate. Some gaps and flat patches are still visible from above. In a separate six-pose vertical sample at 36 and 42 metres, the new blades covered slightly less ground than before.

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

## Beta 16 ground contact

Two central fans and six irregular outer fans distribute the blade roots across a wider area. The four-fan option uses alternate fans from the same pattern. Within one terrain cell, the blades follow the local slope from its four corners. At a crest they follow the chord across the base, with a downward adjustment to keep the roots in the soil.

Across 192 paired software views on six sampled landscapes, both versions used 23,885 placements and 348,496 triangles. The share of covered pixels rose in 187 views. The walking average increased from 42.37% to 47.42%. At 13 m the average increased from 13.51% to 15.38%. In the terrain contact test, 31 of 306,208 lower corners appeared above the soil, down from 370. The largest residual gap was about 3 cm.

Raw fragments fell 9.25% in aggregate. Six views had more raw fragments and 17.43% more samples survived the alpha test across the set. Dense, overlapping blades can cost more to shade. The software comparison does not establish a GPU speedup.

### Reusing grass placement

The renderer keeps local blade transforms and four terrain snapshots, about 179 KiB in total per grove renderer. It compares the current heights before reusing a tile. Each placement also has to match its source, point and scale. Grass still follows the current view, terrain exclusions, pavement masks, burns and floating origin. A cache collision causes a fresh calculation.

An offline replay matched 1,106,609 ordered transforms across 7,030 calls. In a separate 24-view comparison the local placement work used about 39% fewer CPU cycles at maximum detail. Moving the camera to a distant, uncached area every frame instead cost about 6–8% more CPU cycles. These figures measure one part of the grass renderer. For a quick check of mask changes, rebasing, terrain edits and cache collisions, run `pwsh -File tools/MapTests/MeadowChecks.ps1` in the source tree.

## Forest colour at distance

A tree's orientation previously controlled both its colour variation and its maximum visible range. The last trees to disappear were also the warmest. Measured natural stands now permute the 16-bit orientation sample for colour only. The map's local palette, species, ground elevation, cover and patch variation still apply. Placed trees, municipal inventories and imagery-derived stands keep their original colours.

Before the mountain range adjustment below, in 34 mountain samples with 856,200 trees, the last tenth by display range averaged 35.07 signed tint units warmer than the full population. The difference fell to 0.05 units. A separate comparison across 99 cases retained the positions, models and ranges of 1,925,544 trees. Computing the tint took about 1.4% more worker CPU cycles. The change adds no per-frame tree pass. These measurements compare model output. Actual leaf colour and GPU rendering need a visual check.

## Conifer visibility on approach

In measured forest above 450 m with more than 75% cover, larger conifers now tend to remain visible longer. The same size sample that sets their initial scale sets the range within the existing interval, before local growth and clearance rules. The alpine thinning boundary, tree positions, orientations, contact rules and colours stay the same. Inventory trees retain their original ranges.

At 1,350 m, the 34 mountain samples had 125,005 trees in range, up from 124,722. On the 24 affected tiles the projected crown envelope over forest increased from 13.43% to 14.83%. This estimate ignores cutouts in the foliage. The triangle count grew by 0.20% and the projected screen area estimate rose by 9.8%. At 10 m the projected area changed by 0.12%. The temporary tree record remained 32 bytes. Profile distant fill cost on graphics hardware.

## Keeping cover across a search boundary

The near-grass search can grow from a three-by-three to a five-by-five neighbourhood. The smaller guard could drop part of a meadow as the camera moved. The revised guard keeps the existing placement sequence. A CPU replay checked 392 boundary crossings and matched 1,157,667 previously accepted transforms. The walking sample added about 0.5% more grass. Selected boundary views added about 6.7%. Actual overdraw still needs a graphics test.

## Grass sampling at tile boundaries

The meadow loop clips the search to the camera radius and the current tile. It accounts for the full range of plant jitter before scanning, then skips ground sampling for points already outside the horizontal radius. The final terrain, masking and slope checks still apply. This reduces prefetching outside the view.

Across 9,928 calls, the old and new loops submitted the same 1,203,311 transforms in the same order. Five paired CPU runs across 24 moving views measured median grass-loop cycle reductions of 11.4% at full detail, 26.9% at 80% detail and 17.0% in light mode. A four-tile crossing saved 33.4%. These are CPU loop timings. The number of pixels to shade has not changed. Run `pwsh -File tools/MapTests/MeadowChecks.ps1` to check conservative bounds, cache reuse and terrain changes.

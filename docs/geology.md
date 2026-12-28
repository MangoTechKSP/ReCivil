# Geology and airborne ash

Open **Nature** and enable **Yosemite, Yellowstone and Everest terrain**. Select a landmark to fill the Position form and review the destination before confirming a move. El Capitan is best viewed looking north from the valley. The caldera button leads to the Gibbon River escarpment. Grand Prismatic and Old Faithful have separate destinations. The [Everest scene](everest.md) opens a southwest approach to the summit. These scenes run offline, independently of waterfall and vegetation preferences.

**Simulate eruptions and volcanic ash** displays the current or next simulated vent. Its button prepares a viewpoint south of the vent. **Preview Etna eruption for this flight** temporarily replaces the schedule with a mature event at Etna. Turn it off to return to the same timeline. No preview is saved. Position shortcuts can change a vessel's location only after confirmation.

## Landscape construction

Two cropped [USGS 3D Elevation Program](https://www.usgs.gov/news/technical-announcement/new-elevation-map-service-available-usgs-3d-elevation-program) grids are embedded in the assembly. The public [3DEP ImageServer](https://elevation.nationalmap.gov/arcgis/rest/services/3DEPElevation/ImageServer) supplied bilinearly sampled elevation in metres. The model stores south-to-north rows of signed 16-bit elevation differences at 0.1 m increments, compressed with gzip. Quantization is separate from the survey's vertical accuracy.

| Site | Center latitude, longitude | Dimensions | Nominal spacing |
| --- | --- | --- | --- |
| El Capitan | 37.7315, −119.6376 | 161 × 133 | 15 m |
| Gibbon escarpment | 44.6540, −110.7707 | 129 × 113 | 15 m |

To reproduce the extracts, request TIFF using exportImage with bboxSR and imageSR 4326, adjustAspectRatio=false, pixelType=F32, interpolation=RSP_BilinearInterpolation and the dimensions above. Pixel centers span the indicated distances on a 6,371,010 m sphere. Each bounding box extends half a cell beyond the outermost centers. The Yosemite bounds are −119.651330518, 37.722529281, −119.623869482, 37.740470719. The Gibbon bounds are −110.782931324, 44.646378261, −110.758468676, 44.661621739.

The renderer registers the survey against surrounding terrain at the same coordinates. It compares separate valley and upper-shoulder medians, so a common altitude shift is distinguished from missing relief. A full-resolution host surface receives at most a 9.5 cm granite skin or a 7 cm tuff skin. Higher local outcrops take precedence. A coarse planet receives a bounded correction toward the registered survey elevation. The correction tapers into a 3.5 m buried perimeter. This approach neither modifies PQS nor displaces the planetary terrain. Granite staining and dark inclusions interpret the [Yosemite geologic inventory](https://irma.nps.gov/DataStore/FileSource/Get/2188442?filename=yose_gri_rpt_view.pdf). The placement of individual veins is artistic. Yellowstone's [large caldera](https://www.usgs.gov/observatories/yvo/news/caldera-or-craterwhats-difference) retains the planet's regional relief. The detailed patch covers the [Gibbon Falls crossing](https://www.usgs.gov/media/images/gibbons-falls) of the northern escarpment, including a narrow surface ribbon along the measured channel. It covers a small fraction of the full caldera.

The two original thermal scenes use [Grand Prismatic Spring](https://www.nps.gov/places/000/grand-prismatic-spring.htm) dimensions and microbial colors and [Old Faithful](https://www.nps.gov/places/old-faithful-geyser.htm) eruption statistics from the National Park Service. The spring has radial runoff channels. Steam and water bursts follow universal time, with a mean 90-minute period for the geyser and varying burst duration and height.

## Volcanic activity

The [Smithsonian Global Volcanism Program, Volcanoes of the World](https://volcano.si.edu/database/webservices.cfm) Holocene WFS layer supplied representative coordinates and identifiers for 32 volcanoes. Their modeled activity is fictional. No live alerts are consulted. Yellowstone is excluded from the random cycle.

Each 365.2422-day interval starting at UT zero has 13–18 events with jittered start times. Each lasts 1.2–5 days. A deterministic hash selects the vent, intensity, wind direction and speed. Changing time warp, returning after a flight or revisiting a site reconstructs the same episode. Fast, glowing ejecta return near the source. Rising ash expands, drifts downwind and separates into a cloud and descending curtains. Nearby flecks pass the camera inside the fallout corridor. A terrain-following ash deposit accumulates and fades. This is a visual approximation of [USGS volcanic ash transport](https://volcano.wr.usgs.gov/volcanic_ash/ash_particle_size.html), with event-local wind and a finite rendering radius. It has no physical collision, engine or health effects. Fitted surfaces may intersect terrain or nearby scenery on different planet builds.

## Verification

Call `Geology.Check()` in a CPU geometry check to validate 101 years of events, downwind settling and six bounded previews. `Geology.Preview(id)` supports `ElCapitan`, `YellowstoneRim`, `GrandPrismatic`, `OldFaithful`, `Everest` and `Eruption`. The preview uses small faceted proxy volumes for transparent airborne parcels. Runtime uses animated camera-facing quads, with a maximum of 448 plume parcels and 236 close flecks, or 168 parcels at reduced detail. Terrain acquisition samples at most 23 points per frame across all active patches and yields after approximately 0.5 ms. Mesh construction runs on workers.

For a flight check on a graphics-capable machine, disable waterfalls, visit each landmark and compare both detail settings. Enter the Etna preview, look north, follow the downwind plume, then turn preview off. Pause, reload and verify that simulated timing is unchanged. Check map view and leave the rendering radius to verify clean removal.


## Existing relief and terrain mods

The Yosemite and Gibbon relief patches each read a 45 by 45 height grid from the current celestial body over multiple frames. Near-field raycasts accept a height adjustment only from a collider parented to that body's PQS. The fitting step compares 396 Yosemite samples and 255 Gibbon samples against that grid in tangent-space metres. Terrain curvature is included on both sides. The calculation uses relative heights at matching positions, so a previously modeled mountain is not added a second time.

The park toggle, flight rendering state, camera range and per-site loading state govern whether a local scatter exclusion is eligible. The CPU footprint helper covers the cliff, channel, thermal interior or central summit area. The full survey rectangle contains surrounding forest and must remain available to ordinary vegetation. The volcanic ash layer does not reserve a permanent vegetation footprint.

The CPU check `Geology.CheckTerrainFit()` tests a level floor, a resolved survey raised uniformly by 83 m and the same survey lowered 32 m with a cross-slope and a 37 m central outcrop. It verifies upward unit normals, peak-height bounds, buried outer seams and the inner footprint extents at both sites. This is an offline registration test. The test machine lacked installed Sol and Parallax Continued folders. Live PQS tessellation, shader displacement, scatter dispatch and differing terrain packs still need a graphics-capable flight check.

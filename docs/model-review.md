# Model review and evidence limits

The checks below combine original mesh exports, the CPU rasterizer, three privately supplied architectural references and the elevation records described in [Geology](geology.md). The source photographs are not packaged. CPU sheets show vertex colors and geometry with fixed lighting. They do not reproduce material reflections, atmospheric scattering, transparency or in-flight detail switching.

## Shanghai crown profiles

Grand Gateway 66 has two hollow circular crowns. The [plaza view](https://www.hysan.com.hk/app/uploads/2020/08/GRAND-GATEWAY-mobile.jpg) and a [night view](https://www.shanghai-vision.com/uploadfiles/2018/04/20180410170037037.jpg) informed the mirrored profiles. Inside each sloped rim the model exposes ribs and a recessed service floor. The roof outline, equipment and inner dimensions are estimates. At both detail levels, downward traces check the opening and floor, and horizontal traces check that the two sides have different heights. The core used during collapse ends below the crown.

Compare the [Shanghai World Financial Center](https://www.kpf.com/project/shanghai-world-financial-center) with the architect's [transverse section](https://e1.nmcdn.io/assets/kpf2024/wp-content/uploads/imported-files/Shanghai-World-Financial-Center_P2R-1440x1613.webp) and [view from below](https://e1.nmcdn.io/assets/kpf2024/wp-content/uploads/imported-files/Shanghai-World-Financial-Center_P2L-1440x2000.webp). The lower glazed gallery sits on the sill. The [observation deck](https://www.swfc-shanghai.com/pdf/swfc_project_brochure_cn.pdf#page=6) overhead spans 55 m. Projected clear widths above the lower gallery and below the upper span are approximately 60% and 71% of the full crown. These proportions are estimates from the section. Sweep tests at both detail levels check the solid base, the lower gallery, the unobstructed trapezoid and the upper span.

## Street lamps

The large fixture uses a 9.2 m optical axis, with a smooth rise of 0.59 m from the mounting collar. A shorter fixture serves narrower roads. The perspective reference sets the proportions. Heights and clearances are modelling choices. The curved arm, finial, tail and lens have separate contact regions tied to one damage record. Both lamp sizes use three resolutions with shared instance geometry. On systems without GPU instancing, the road mesh carries the lightest model. Ground illumination follows the original lamp ownership map in both paths.

## Independent city and stadium checks

[First 72 catalog models](https://github.com/MangoTechKSP/ReCivil/blob/v1.4.0-beta/Checks/ReCivil-Field-Review.png) · [Rio de Janeiro near and distant geometry](https://github.com/MangoTechKSP/ReCivil/blob/v1.4.0-beta/Checks/ReCivil-Rio.png)

The contact sheets use different scales per building. The Rio sheet changes the viewing angle for the distant mesh. Compare the bowl shape, roof and facade systems of the eight stadiums on row five of the catalog sheet. Five venues have an additional build-time check against accidental reuse of the same mesh. The source notes for [Rio](rio-model-review.md), [London and Paris](channel-model-review.md), [US cities](us-model-review.md) and the [Pearl River Delta](pearl-river-delta.md) record the features and remaining approximations.

## Geological scenery

| Observation | Change or verification | Remaining uncertainty |
| --- | --- | --- |
| Regular dark and light bands crossed the plateau and Gibbon upland in the first mesh proof. | Replaced the two periodic color terms with three scales of deterministic interpolated noise. | Lithologic colors and vein positions are artistic. |
| Apparent vertical streaks occur on very steep parts of the Nose. | Verified the source window is 161 by 133 samples, spaced 15 m. The mesh contains 42,240 triangles. | A height field cannot resolve overhangs. Bare-rock faces and sub-grid ledges need denser 3D survey evidence. The perimeter blend depends on the planet's relief. |
| The Yellowstone relief looked nearly flat at the same scale as Yosemite. | Confirmed 147.5 m of total sampled relief across the 129 by 113 Gibbon grid, compared with about 1,163 m across the Yosemite grid. No vertical exaggeration was applied. | This is a local escarpment, not a survey of the entire caldera. The surface ribbon follows sampled channel minima. |
| Grand Prismatic showed repeated evenly spaced spikes at its outer edge. | Replaced the 27-cycle motif with irregular lobes and two spatial scales of channels. Reduced the maximum channel contribution to radial displacement from 16.5% to 3.6%. The pool has nominal axes near 81 and 68 m. | Spring margins, runoff and steam change over time. No dated perimeter survey was available. |
| Sparse near-vent packets occasionally left an apparent break in the plume. | Reserved 26 existing parcels for a staggered 15-second source stream. Replaced pointed opaque CPU proxies with rounder volumes scaled by opacity. | These proxies are for shape review only. Runtime uses animated translucent billboards. Particle trajectories use simulated local wind, not live meteorology. |

## Architectural references

1. The close balcony view shows a dense opaque spandrel below dark glazing, narrow louvers, projecting slabs and independent condenser brackets. With a 3.10 m example storey, the original 1.07 m sill and 0.14 m head covered about 39% of the elevation. The revised sill uses 42.6% of the pitch before clamping. The example opaque fraction including the head is about 47%. The modeled bay projects 1.60 m. A dark underside and angled stays make this projection visible from below.
2. The wider view shows a dark vertical glass strip, narrow office windows, two rooftop caps and a communications mast. The office preview uses a 38 m frontage and a 25 m main volume. Its 7.92 m mast is an inferred proportion. The neighboring red dormer roof is modeled separately.
3. The side view shows offset window sizes, pipe stacks and a caged ladder. The ladder has 0.574 m rail spacing and 0.318 m rung pitch. These are model dimensions. The photograph does not establish an absolute scale or the exact position of the far end of the ladder.

The photos are oblique and contain no camera calibration or measured elevations. The modeled dimensions, counts of hidden bays, roof equipment, side elevations and window illumination patterns are interpretations. The four buildings are architectural studies. Live parcels use eligible street elevations on existing mapped shells and retain the shared street-detail budget.

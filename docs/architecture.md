# Architectural review

Apply this review to every named building, terminal, launch complex and new procedural building family. A plan survey or a large mesh alone cannot establish a visual match. Keep incomplete work identifiable in beta releases. Do not describe it as a finished replica.

## Reference and construction

1. Identify the site and the era being modelled. Record a plan or footprint, at least two independent elevations or oblique views, reliable dimensions, and the source of each. Mark estimates. Retain links and attribution. Keep private photographs out of the repository and release.
2. Match the large shapes before adding trim. Check bearing, storey heights, setbacks, depth of wings, courtyards, changes of level, openings, and the silhouette at both ends of the site. Repeated bays should reflect the real building. Variation should have an architectural reason.
3. Build depth where a viewer sees parallax. Include window reveals, entrance recesses, structural supports, parapets and roof edges. A dark rectangle on a continuous wall fails the close view. Avoid unbroken blocks, stairs that terminate in mid-air, exposed interiors, cliffs through walls, doubled roofs and unsupported overhangs.
4. Compare each elevation in a single neutral material under grazing light. Then inspect source colours, material scale, the shadows below eaves, edge wear, both night and daylight, and the transition from a close pass to a distant skyline. Keep geometry and shading checks separate. Record which views require a graphics device.
5. Inspect the full site on low and high relief. Related buildings and infrastructure must connect. Check terminals against apron geometry and runway clearances. Check launch sites with arms in both positions, ground decks and the departure corridor. Keep existing roads, landmarks, vegetation exclusions and terrain in the inspection.
6. Audit both detail levels for finite coordinates, triangle area, winding, normal length, recognisable silhouette, CPU cost, draw calls and memory. Preserve close structural features when they cast a visible shadow. Use shared surfaces and early removal of subpixel geometry to limit distant cost and shimmer.

## Counting city buildings

Run `python tools/city_progress.py` after rebuilding the landmark inventory. The report in `.work/review/city-progress.tsv` separates mapped outlines, buildings selected for individual work, and reviewed models. It includes per-city near and distant triangle totals for the candidate buildings. A candidate can also appear in the survey column. Never add those columns together.

Each row of `Checks/city-buildings.tsv` nominates one named building or a connected complex under a stable world ID. A complex counts at most once unless its buildings have independent models and an independent reference review. Generic blocks, windows, roofs, repeated floor modules, search aliases, separate distance levels and non-building monuments do not increase a city's score. A surveyed plan can be nominated after a site-specific reconstruction. A nomination receives credit only with a matching current fingerprint and a completed visual review. Check remaining targets with `python tools/city_progress.py --require-targets`.

The model pipeline records face counts for profiling. Preserve complete authored meshes and measured plan outlines. Run `python tools/check_survey_detail.py` to check the transition from 8-bit to full-size roof indices. `tools/preview/damage.ps1` tests dense model import, packed file integrity, a large vector tile, near and distant footprints, the optional native collision geometry and a sweep through the final facade bay. Keep distance selection and per-frame scheduling independent of the triangle count of an individual asset.

## Reproducing a review

Run the following commands from the repository on a Windows build host with the supported reference assemblies. They use the CPU and the production mesh builders.

```powershell
.\tools\preview\review.ps1
.\tools\preview\review.ps1 -Sites Potala,Prambanan,Kukulkan,Neuschwanstein -Clay -UseBuiltAssembly
.\tools\preview\review.ps1 -Sites Potala,Prambanan,Kukulkan,Neuschwanstein -UseBuiltAssembly
.\tools\preview\launch.ps1
python tools/architecture_review.py
```

The first pass writes the geometry audit and contact sheets. The next two produce matching angles in neutral clay and vertex colours with a fixed sun and shadow map. These images exclude game shaders, terrain, weather and live reflections. The launcher preview uses the same two-column controller and data as the game. The output folder is `.work/review`.

The generated register covers the complete current landmark, airfield and launch pad inventories. Each row starts pending. It can progress only when an explicit review record in `Checks/architecture.tsv` cites a repository evidence file. A reviewed record must match its current geometry fingerprint. For a streamed facility the fingerprint covers its site data and builder sources. Landmark fingerprints include the packed near mesh, the glass and city shaders, their shared material includes and the city geometry sources. Source changes conservatively reopen distant model reviews even if their face counts stay constant. A later change reopens the review. An offline geometry pass does not advance a visual review. Use `python tools/architecture_review.py --require-reviewed` to list blockers before describing the full inventory as reviewed.

Record the visual comparison, remaining discrepancies and performance observations in the evidence file. Use `in-progress` for work still missing an angle, material check, placement check, or game validation. Use `reviewed` only after all six steps. Generated city infill uses the review record of its construction family and does not receive an individual real-world match claim.

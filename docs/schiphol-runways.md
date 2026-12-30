# Amsterdam Schiphol runway evidence

## Published data

The [LVNL Netherlands eAIP, EHAM AD 2, AIRAC 13 effective 24 December 2026](https://eaip.lvnl.nl/AIRAC%20AMDT%2013-2026_2026_12_24/eAIP/EH-AD%202%20EHAM%201-en-GB.html) supplies marking, surface, dimension, displacement, declared distance, lighting and optical data in sections 2.9 and 2.12–2.14. The reference here is a dated configuration. The operator's [flight paths and runway use](https://www.schiphol.nl/en/schiphol-as-a-neighbour/flight-paths-and-runway-use/) gives context on directional use. Exact strip identities, widths, displacements and lengths in the application govern selection. The model keeps the six pairs, stored positions, contact surfaces, endpoints, apron placements and launch choices intact.

| Pair | Published dimensions, m | Stored length and width, m | Published / stored displacement, m | Approach each way, m | Centreline spacing, m | Edge spacing, m |
|---|---|---|---|---|---|---|
| 04 / 22 | 2020 × 45 | 2012.84 × 45.1 | None | 450 simple / 450 simple | None | 50 |
| 06 / 24 | 3439 × 45 | 3492.79 × 45.1 | 06 at 244 / 244.20 from runway end | 900 / none | 15 | 60 |
| 09 / 27 | 3453 × 45 | 3441.13 × 45.1 | 09 at 90 / 89.61 | None / 750 | 15 / 30 | 30 |
| 18C / 36C | 3300 × 45 | 3296.09 × 45.1 | 36C at 450 / 449.88 | 900 / 900 | 15 | 30 |
| 18L / 36R | 3400 × 45 | 3396.35 × 45.1 | 18L at 575 / 575.16 | None / 900 | 15 | 30 |
| 18R / 36L | 3800 × 60 | 3797.51 × 60.4 | 18R at 270 / 270.05 | 900 / none | 15 | 60 |

## Kaagbaan

The contact deck is 3,492.79 m long. In the simulation's local tangent plane the published south-west end lies 11.63 m after the deck begins. Threshold 06 is 255.83 m from that same deck origin. At the other end, threshold 24 coincides with the published runway end 49.16 m before the end of the deck. This last margin is backing pavement. The painted strip measures 3,432 m in the simulation. Its difference from the declared 3,439 m reflects the projection and Earth model. The runway and terminal contact meshes have not moved.

The catalogue records both offsets from the contact deck so marks, lamps, guide and optional departures share one datum. On a level test surface the editor and registration paths placed both starts within 0.1 m of the intended 105 m beyond each threshold. A 20 × 40 m wheel rectangle retained over 12 m of lateral clearance. This test does not guarantee ground clearance for a particular craft or terrain installation. In particular, 06 still failed the existing terrain guard on the unadjusted negative elevation sample. The guard remains in place.

## Lighting

The six precision approaches have 900 m touchdown lighting, including the shorter 27 approach. The two short simple arrays have a single nominal crossbar. The other four ends have no approach or touchdown system. All thresholds have an inbound green row and no wing bars. Directional red end rows, red displaced edges, yellow final 600 m and alternating white/red then red centreline sections use the existing aperture shader. Half of the 09 centreline fittings are visible only from 09. In the 36R direction the centre and edge circuits finish at the displaced 18L line. The physical 18L starter remains available looking south. The AIP lists a 2200 m edge-light length for 04 against the 2020 m physical runway and 2020 m entry for 22. The model uses the stored pavement at 50 m pitch and avoids an unsupported light extension.

| End | PAPI | MEHT, ft | Model station after threshold, m |
|---|---|---:|---:|
| 04 | Left 3° | 50 | 293.38 |
| 22 | Left 3.1° | 48 | 271.47 |
| 06, 36C, 36R, 18R | Left 3° | 70 | 416.56 |
| 24 | Both sides 3° | 70 | 416.56 |
| 09 | Left 3° | 64 | 379.61 |
| 27 | Left 3° | 67 | 398.08 |
| 18C | Left 3° | 68 | 404.24 |
| 18L, 36L | Absent | — | — |

The optical positions follow the existing model's lower on-slope ray, using `(MEHT × 0.3048 − 0.72) / tan(angle − 1/6°)`. This is an estimate. The shared lateral bank spacing and lens elevation remain unchanged. No prediction of eye-to-wheel clearance, operational status, emergency use or aircraft eligibility is made.

## Aerial comparison

The [2026 high-resolution Dutch public imagery](https://www.pdok.nl/-/hoge-resolutie-luchtfoto-2026-nu-beschikbaar-bij-pdok?redirect=%2Fnieuws%2F-%2Farticle%2Fvan-pdok-data-naar-gezonde-gebiedsontwikkeling) supplies independent visual evidence. The review used the [PDOK WMS](https://service.pdok.nl/hwh/luchtfotorgb/wms/v1_0?service=WMS&request=GetCapabilities) layer `2026_orthoHR`. Credit goes to Samenwerkingsverband Beeldmateriaal via PDOK, [CC BY 4.0](https://creativecommons.org/licenses/by/4.0/). The review crops are rotated, resized and assembled for comparison. The survey photographs are not part of the distribution.

- The first group of aerial views covers 04, 22, 06, 24, 09 and 27. The near-threshold pale fields at 24, 09 and 27 appear to extend approximately 165, 210 and 300 m past their thresholds. The step in tone is visible on the aerials. Repair joints, tyre deposits and individual patch patterns are artistic approximations. The turquoise field off 24 was excluded because its permanence is uncertain.
- The north–south views cover 18L, 36R, 18C, 36C, 18R and 36L. The 18L and 36L departure ends lack aiming blocks and touchdown bars. The 60 m Polderbaan has sixteen long threshold stripes. The narrower pairs use twelve. The other ten ends show pairs of single touchdown bars and broad aiming rectangles. Approximate leading stations in metres from threshold are 305, 288, 420, 433, 398, 423, 421, 427, 427 and 419 for 04, 22, 06, 24, 09, 27, 36R, 18C, 36C and 18R respectively.
- Pre-threshold arrows are interrupted through 09/27 at the 18L starter. The first 18L arrow is 27 m from the threshold line. Small paved end extensions are visual approximations constrained within the existing 45 m protected margins. They do not imply declared stopways or add any usable runway.

## Limits

The 06/24 contact deck extends beyond the painted strip. The five other strips retain their existing baseline differences. Lamp positions follow nominal spacing and the model's thresholds. Published local departures from those spacings, including G3 and some approach stations, are not individually surveyed. Crossbars, rack geometry, colour, wear and fixture counts within bars remain approximations. No flashing system was inferred. The model does not invent taxiway curves, signs, special road supports, tunnels or live traffic restrictions. The narrow protected approach corridors may interrupt procedural roads, particularly beneath the 27 approach. Physical highway coexistence there has not been demonstrated. The runway crossing check concerns the two runway meshes and their projected apertures. Separately fitted decks can differ in elevation under unusual terrain or scenery settings.

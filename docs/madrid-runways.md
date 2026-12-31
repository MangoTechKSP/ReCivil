# Madrid–Barajas LEMD

## Evidence and placement

[ENAIRE AIP Spain, AD 2 LEMD](https://aip.enaire.es/AIP/contenido_AIP/AD/AD2/LEMD/LE_AD_2_LEMD_en.html) sections 12 to 14 give threshold coordinates, displacements, declared distances and optics. Section 23 gives the arrestor dimensions and localizer distances. The [official airport chart](https://aip.enaire.es/aip/contenido_AIP/AD/AD2/LEMD/LE_AD_2_LEMD_ADC_1_en.pdf) cross-checks the layout. See also the [AIRAC 12/26 amendment](https://aip.enaire.es/AIP/contenido_AMDT/LE_Amdt_A_2026_12_AD_2_LEMD_en.html). These are permanent layout references. The scenery omits temporary notices and live runway selections.

| Landing / departure | Declared LDA / TORA, m | Stored deck / shift, m | Published displacement, m | Estimated paired PAPI station, m | Published MEHT, m |
|---|---:|---:|---:|---:|---:|
| 18R / 36L | 3365 / 4179 | 4358.89 / 985.11 | 814 | 422 | 20.59 |
| 18L / 36R | 3000 / 3500 | 3502.88 / 499.87 | 500 | 416 | 22.79 |
| 32L / 14R | 3060 / 3988 | 4101.90 / 1050.04 | 928 | 381 | 23.35 |
| 32R / 14L | 3000 / 3500 | 3498.58 / 499.87 | 500 | 386 | 22.19 |

All four landing ends have 900 m CAT II/III, green wing bars, white touchdown lights and a 3° optical path. None of the four takeoff ends have these aids. Each has a red end row. The 15 m centreline runs in the departure direction through the displaced area. The landing direction begins at threshold. Edge lights use 60 m spacing, red to the landing threshold, yellow for the final 600 m. Centreline lights alternate red/white from 900 to 300 m remaining and show red for the last 300 m. No sequenced flashers were inferred. The rapid-exit cues and reduced PAPI intensity on 32L are not reproduced. The shared shader uses its existing nominal bank geometry and brightness.

[Esri World Imagery](https://services.arcgisonline.com/ArcGIS/rest/services/World_Imagery/MapServer) was consulted at levels 16 to 18 in the existing runway frame. Both rows of four PAPI housings are visible on each landing approach. Stations were estimated from those images, rounded to metres, with several metres of uncertainty. They are measured from the stored landing thresholds. The database MEHT also depends on the vertical profile. Directly dividing it by tan(3°) would not locate the banks on this flat model. The 36L concrete starter is 273.5 m per section 12. The dark marks there, contrasting adjacent asphalt at 18R and 32L, pale 18L and 32R, compact designators and displaced arrows follow aerial appearance. Joins, surface wear, paint widths and individual lamp spacing within groups are approximations. No imagery is distributed.

The two visual arrestors use the published 69.2 by 63.1 m dimensions. Their far edges are interpreted as 3318 − 78 = 3240 m and 3300 − 9 = 3291 m from 32L and 32R respectively. No wheel support, arresting force, runway registry, launch choice, touchdown physics or terminal placement changes. The illuminated limits use the AIP displacements measured from the stored thresholds except that 500 m is snapped to the stored 499.87 m. This preserves the existing wheel deck. At 18R and 32L the extra 171.11 m and 122.04 m before the illuminated limit remain in the deck. The landing-length errors relative to AIP are +8.78, +3.01, −8.14 and −1.29 m in table order. The computed threshold residuals range from 0.49 to 11.82 m. All coordinates and elevations here are for scenery QA only.

## Visual protection at 14L and 14R

The off-deck chevrons and arrestor bed follow a short visual ramp when sampled terrain rises above the runway plane. The ramp starts beyond the final wheel contact, rises at up to 3% for 120 m and levels out. The optional fit uses 24 extra probes on 14L and 18 on 14R. It shares the existing limit of eight probes per update with the lamp survey. No additional per-frame terrain lookup is required after the survey. A failed tail sample leaves this part flat without discarding the separate approach lamp correction.

An independent [Terrarium terrain model](https://registry.opendata.aws/terrain-tiles/) gave a rise of 3.60 m on 14L and 0.60 m on 14R. All 960 sampled bed positions and 2,025 chevron positions cleared that proxy. A small unpainted strip at 14L still intersected it in 35 of 2,205 samples within the first 34 m. The installed terrain may differ. A raised bed cannot stop an aircraft.

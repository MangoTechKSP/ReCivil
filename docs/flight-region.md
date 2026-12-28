# Regional scenery events

With impact damage enabled, a loaded, airborne plane can trigger scripted scenery damage in Japan. The local distance is 250 m from the centre of mass in three dimensions. Surveyed shells use the nearest model triangle. Other houses use their walls or roofs. Trees use crown envelopes and road users use the same collision shapes as ordinary traffic contacts. The [Yasukuni event](yasukuni.md) has a separate 500 m radius. Ground vehicles, parked aircraft, packed vessels and crew on EVA cannot start these events.

A scripted failure is confined to the trigger. It cannot send another damage wave. Fire uses the local burn system, its surface masks and its existing limits. Broken scenery persists according to the per-flight damage, vegetation and traffic lifetimes. The effect applies to loaded scenery. It never applies an impulse to a KSP vessel.

## Offline region mask

The source was the Japanese Ministry of Land, Infrastructure, Transport and Tourism's 2022 National Land Numerical Information, supplied by [geoBoundaries gbOpen JPN ADM0](https://github.com/wmgeolab/geoBoundaries/tree/main/releaseData/gbOpen/JPN/ADM0) as JPN-ADM0-22093344, distributed under [CC BY 4.0](https://creativecommons.org/licenses/by/4.0/). The source has been modified. At the northern straits the mask excludes land administered by Russia according to [Natural Earth 1:10m administrative areas, version 5.1.2](https://github.com/nvkelso/natural-earth-vector/blob/v5.1.2/geojson/ne_10m_admin_0_countries.geojson), public domain. The mask is a gameplay approximation.

The converter buffers the shore by 0.0038 degrees to allow approaches from over water, samples half-open scanlines at 500 rows per degree and merges overlapping intervals. The compressed intervals are embedded in the plugin. No network or per-object geographic query is needed. The source digests are checked before conversion.

```shell
python tools/japan_region.py geoBoundaries-JPN-ADM0.geojson ne_10m_admin_0_countries.geojson
```

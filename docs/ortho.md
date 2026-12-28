# Orthophoto land cover

Enable imagery for 45 offline z14 tiles in five 3×3 groups (3.7 MiB).

| Area | X | Y | Imagery dates |
| --- | --- | --- | --- |
| Apple Park | 2638–2640 | 6357–6359 | 2024-05-29 |
| San Francisco Bay | 2620–2622 | 6330–6332 | 2024-05-20 |
| White House and National Mall | 4684–4686 | 6266–6268 | 2025-08-09, 08-26 |
| Midtown | 4823–4825 | 6156–6158 | 2024-09-13 |
| Lower Manhattan, Liberty Island and Brooklyn Bridge | 4822–4824 | 6159–6161 | 2024-07-02, 09-13 |

USDA imagery uses temporary signed reads. Only classifications ship. Import authorized imagery elsewhere. [planetarycomputer.microsoft.com](https://planetarycomputer.microsoft.com/api/stac/v1/collections/naip) · [Microsoft Planetary Computer](https://planetarycomputer.microsoft.com/dataset/naip)

## Rebuild

Run from root. Install once and back up tiles before overwriting.

```powershell
python -m pip install -r tools/requirements.txt
python -m pip install opencv-python-headless numpy certifi
python tools/ortho.py --naip --year 2024 --center 37.33486 -122.00901
python tools/ortho.py --naip --year 2024 --center 37.7952 -122.4028
python tools/ortho.py --naip --year 2025 --center 38.895 -77.0365
python tools/ortho.py --naip --year 2024 --center 40.74844 -73.98566
python tools/ortho.py --naip --year 2024 --center 40.71274 -74.01337
```

Offline rasters need CRS, affine transform and 8-bit RGB. Optional band four must be NIR or undefined. Alpha is ignored. Inputs fill missing pixels in order.

```powershell
python tools/ortho.py --source "D:/ortho/west.tif" "D:/ortho/east.tif" --center 31.236 121.50 --radius 1
```

--center takes latitude then longitude. Radii 0–3 yield 1, 9, 25 or 49 tiles excluding empty coverage.
--stage prepares NAIP under .work/ortho separately from runtime cache.
--lanes checks aligned endpoints, continuous narrow pavement and Atlas, water and Vision exclusions. Review before release. No bundled gaps qualified.

Copy GameData/ReCivil/PluginData/Ortho to the matching game folder and reload flight. Vision supplies buildings.

## Format

X-Y.ort stores 1024² gzip bytes east then north from southwest. Values 0–3 mean baseline, canopy, paved exclusion and grass. Optional X-Y.lanes stores northwest-origin gzip MVT transportation.

Web Mercator classification uses NIR, color, contrast and connectivity at 1.8–1.9 m resolution. Shadows, roofs, narrow paths and dry lawns confuse it. It cannot identify individual trees or infer routes from color alone.

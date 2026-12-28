# Mirage night lighting

A grayscale mask suppresses ground glow while keeping windows, reflections and street lights.

## Requirements

Optional on Sol Real with Mirage night emissions and matching shaders.
Build locally. Stock bundles leave overlapping lights.
Unity 2019.4.18f1 targets Windows D3D11. Restore stock for Vulkan.
Terrain, weather, lava and day emissions stay unchanged.

## Coverage

Wall and courtyard outlines and distant landmark triangles determine coverage.

| Distance | Ground glow |
| --- | --- |
| Through 500 m | Off |
| 500–530 m | Smooth fade, half at 515 m |
| Beyond 530 m | Full |

Nearest Euclidean distances affect adjacent streets and water. Resolution limits precision.

One 512–4096 pixel channel follows ReCam targets including 25 km tile edges. Background updates track tiles, visibility, destruction and repairs. Partial damage retains coverage. Map, body change, exit or disabling cities clears it.

## Build and rollback

Match both source versions. Adjust paths and run from root in a temporary project. [github.com](https://github.com/MangoTechKSP/ReCivil/releases)

```powershell
.\tools\mirage-coverage.ps1 -UpstreamRoot ..\Mirage-eox-tls -Unity 'E:\MangoTech\unity\2019.4.18f1\Editor\Unity.exe'
```

Test AssetBundles/StandaloneWindows/MirageTerrain-windows.unity3d with tools/mirage-check.ps1 -PatchedProject pointing to the temporary project. Check dateline, poles, zoom, small buildings, day transitions and restoration. Black suppresses glow.

Close KSP. Back up GameData/Mirage/Shaders/MirageTerrain-windows.unity3d outside GameData before replacing it. Keep one bundle. Restore while closed. Rebuild after upgrades.

## Verification

Check Midtown or Lujiazui at night for fading ground glow and lit windows.
Hide ordinary buildings to isolate landmarks. Disable cities to restore glow.
Check the map for residual dark patches.

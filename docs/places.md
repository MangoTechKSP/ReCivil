# Offline places and transfers

ReCivil.dll embeds 854 settlements in 202 country codes and 26 languages plus 1,256 landmarks (1,177 in 17 metropolitan groups, one each in Barcelona and Milan, and 77 independent). All landmarks have English and both Chinese scripts.

## Search and move

Mix languages and abbreviations offline. NYC ESB finds Empire State Building. Expand cities for landmarks.

Search Helsinki or Helsingfors to see all 50 Helsinki sites. Try Rock Church, Ständerhuset, Löyly, Oodi or Sibeliusmonumentet. The two Suomenlinna destinations are the church and lighthouse, and the King’s Gate ramparts.

Beijing has 79 destinations and 24 models. Forbidden City selects the three halls. Search individual gates, towers or Inner Court. Legacy China World Trade Center Tower III selects A.

Selection fills decimal or DMS coordinates. Check clearance above roofs, slopes, water and vessels before confirming on Earth. Transfers reset surface speed. Aircraft must regain airspeed.

Keep normal time. Verification requires the original craft center within 2 m for half a second, with two retries. Switching vessels cancels. Wait for Physics Range Extender. Search KSP.log for Earth transfer requested and Earth transfer verified.

Only explicit online search sends terms to Photon independently of streaming. Requests are five seconds apart with twelve results and 32 cached searches. Rate limits apply. [github.com](https://github.com/komoot/photon#photon)

## Data rights

| Data | Source |
|---|---|
| Settlement names | Public domain with SHA-256 verification [Natural Earth 1:10m Populated Places v5.1.2](https://github.com/nvkelso/natural-earth-vector/blob/v5.1.2/geojson/ne_10m_populated_places.geojson) · [naturalearthdata.com](https://www.naturalearthdata.com/about/terms-of-use/) |
| Additional names | CC0 coordinates and revisions [Wikidata:Licensing](https://www.wikidata.org/wiki/Wikidata:Licensing) · [CC0](https://creativecommons.org/publicdomain/zero/1.0/) · [P625](https://www.wikidata.org/wiki/Property:P625) |
| Model positions | Model coordinates with Names.tsv translations [Q9188](https://www.wikidata.org/wiki/Q9188) · [Q11208](https://www.wikidata.org/wiki/Q11208) · [Beijing-Cb](beijing-cbd.md) |
| Online results | Separate from offline data [© OpenStreetMap contributors](https://www.openstreetmap.org/copyright) · [ODbL](https://opendatacommons.org/licenses/odbl/1-0/) |

Catalog code uses AGPL v3. OpenCC converts Chinese during generation only. [OpenCC](https://github.com/yichen0831/opencc-python)

## Regeneration

src/Places/Places.targets packs Places.tsv and Sights.tsv into ReCivil.Places.gz. Only updates need network and Python 3.10+ from root.

```powershell
python -m pip install requests opencc-python-reimplemented==0.1.7
python tools/Places/build.py --check
python tools/Places/build.py
python tools/Places/Sights/catalog.py build Checks/landmarks.csv
```

Use --check or --source PATH for local Natural Earth GeoJSON. Sights uses selection.txt, models.txt, other.txt, chinese.txt, helsinki.tsv and cached Wikidata revisions. Review changes.

Run .NET Framework 4.7.2 tests for DMS, multilingual search, city links and counts.

```powershell
dotnet build tools/PlaceTests/PlaceTests.csproj -c Release
./tools/PlaceTests/bin/Release/net472/PlaceTests.exe
```

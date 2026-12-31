# Optional aircraft integration

The ReCivil plugin targets KSP 1.12 and .NET Framework 4.7.2. No aircraft plugin is required. Resolve the public static type `ReCivil.PositionApi` in the assembly `ReCivil` once per flight. Call the following methods on the Unity main thread. A missing assembly, method or active flight is a normal fallback.

| Method | Result |
| --- | --- |
| `bool Open()` | Open Position in an eligible external Earth flight. |
| `bool OpenLaunchSites()` | Open the two departure lists. |
| `bool FindAirport(string query)` | Open the airport column with an ICAO or IATA code, a city or an airport name. |
| `bool FindPad(string query)` | Open the pad column with a site ID, name or alias. |
| `bool IsOpen()` | Report whether Position or the departure picker is visible. |
| `bool Close()` | Dismiss either view. A previously confirmed descent has its own controller. |
| `bool TryGetApronPreview(string airport, out double latitude, out double longitude, out double heading, out int surveyRadius)` | Read the published apron reference pose and any horizontal survey bound in metres. |
| `bool TryGetAirfieldSurface(UnityEngine.Collider collider, out string airport, out string lowEnd, out string highEnd, out bool taxiway)` | Identify an active ReCivil runway or taxi surface by collider identity. |

Opening a search returns whether the panel accepted the request. Results load asynchronously. These calls never enable a departure, choose a runway end or move a vessel. Airport IDs are the stable database codes. An apron or taxi hit reports the associated primary strip and sets `taxiway` to true. A false return clears the strings and flag. It can still be a valid stock surface.

## Aprons, gates and ReVehicles

Use `PositionApi.FindAirport("KLAX")` for a known field or `PositionApi.OpenLaunchSites()` for the full selector. Check the Boolean result. Leave selection and confirmation with the player. A successful call only opens the browser. Both runway and apron departures require explicit selection. Cabin ownership can prevent opening the browser.

The [apron list](aprons.tsv) contains one outbound reference pose per eligible airport. Columns are airport ID, side, latitude, longitude and clockwise true heading in degrees. The normal position is 137 m from the runway centreline facing the parallel taxiway. The heading already accounts for a reversed terminal side. KTTS uses a separate pose. Read the generated coordinates directly if displaying a preview. Never use the row index, a mapped bridge way, mesh order or the word `apron` as a gate identifier.

Call `PositionApi.TryGetApronPreview("KLAX", out lat, out lon, out heading, out radius)` on the main thread in flight. Pass the database airport ID, case insensitive. Use the browser to resolve IATA codes or translated names. A successful lookup returns degrees, including clockwise heading from true north. Zero radius means the horizontal survey is unavailable. This function consults the local catalogue even if the airport has not been enabled or streamed. It does not test wheel contact, occupancy, loaded terrain or the player's launch settings. Failure returns four zeros. Never place a vessel from a preview.

ReCivil exposes no public gate enumeration, reservation, pushback, boarding bridge motion or aircraft placement method. Bridge paths describe scenery. They have no verified stand ID, docking envelope or live interlock. `TryGetAirfieldSurface` identifies a hit on a streamed contact surface. It cannot certify stand clearance. The departure terrain check covers a 12 m ring. It cannot establish wing or tail clearance for a narrow-body aircraft or a 747-400. Do not advertise a supported maximum span at an ordinary apron.

### In-flight clearance estimates

With a supported ReVehicles aircraft, choose the apron in the flight picker. The line above the runway ends shows the aircraft and span. An orange warning recommends another start when the centred outline plus 3 m of horizontal margin exceeds the model radius, or when the aircraft is taller than the 23 m survey ceiling. The outline radius is half the diagonal of the aircraft's length and span. A missing measurement does not imply a free path. This advisory never changes the enabled starts or bypasses confirmation.

The offline check projects both levels of the mapped terminal, including bridge geometry, onto the ground. It measures the shortest horizontal distance to the 32 m straight segment from the apron origin to the parallel taxiway. It considers triangles intersecting the height band from 0.8 to 23 m in a common level frame. The reported radius rounds down and stops at 55 m. At WIOK, VEGT, NTTM and SBNF the bounds are 33, 43, 45 and 50 m respectively. The survey covers 2,499 mapped layouts. KTTS and fields without a mapped terminal have no estimate.

Seventeen published origins moved along the apron. For example, the old outbound line at NTTM crossed the projected terminal mesh. Moving the marking 56 m along the apron leaves about 45.9 m to the nearest projected triangle. The checks do not cover turns after reaching the taxiway, vertical terrain offsets, other aircraft, gear positions or the offset of a vessel's root from the centre of its envelope.

### Pudong geometry check

The painted lead-ins at Pudong do not imply wheel support. At 84 inspected Terminal 1 stop marks, the nearest test wheel was at least 384 m outside the available ReCivil wheel surfaces. No inspected passenger bridge qualifies for a start.

The internal study point `ZSPD/17L-35R/REMOTE-157` is a simulated remote stop on the reversed runway frame. It is not a real gate number or a selectable start. At unit scale the MAX 9 reference origin is (140.03, 3.20, 0) metres in that frame with local forward along +X. An offline reverse turn and taxi study checked 4,202 poses and 12,606 wheel positions. The smallest measured support margin was 13.64 m before a 0.056 m interpolation allowance. Live scenery, occupancy, wheel rays and the aircraft reference transform still need validation. Never transfer a craft using the uncorrected latitude and longitude of a simulated stop.

### Aircraft-side contract for future gate selection

ReVehicles provides the following optional callbacks on `ReVehiclesGateApi`. These are aircraft-side methods. ReCivil uses `TryGetEnvelope` in the flight picker. It can bind `TryGetDoor` for compatibility checks. The picker does not move a bridge or use a live door position. ReVehicles remains optional.

```csharp
bool TryGetEnvelope(Vessel vessel, out string variant, out float length, out float span, out float height)
bool TryGetDoor(Vessel vessel, string doorId, out Vector3 sill, out Vector3 outboard)
```

Use dimensions in metres. Agree on the reference point, aircraft axes, wheel offsets, sill coordinate frame and door identifiers before enabling docking. Resolve the current vessel again after loading or changing scene. The editor may have no flight vessel. A missing or invalid envelope must leave gate departure unavailable. Falling back to an explicitly selected runway or apron remains possible.

A usable gate record needs an airport-scoped stand ID, a nose-in stopping datum, true heading, surveyed limits, pavement support, boarding side and an unobstructed pushback path. Test each wheel against the active deck and terrain and sweep the aircraft envelope past bridges, buildings, parked traffic and adjacent stands. Validate the aircraft again after a floating-origin change or a different vessel selection. A bridge additionally needs a valid door anchor and permission from the aircraft's parking, engine and door interlocks. Keep the bridge parked on any failed check. Do not infer interlock permission from a successful door query.

## Raycast landing gear

* ReCivil creates static, non-trigger box colliders on layer 15 only when surface contact is enabled. Taxi and apron contact is a separate option. A taxi rectangle can share a GameObject with the runway. A shuttle taxi segment can be on a child object. Other objects including buildings use this layer too.
* Probe from each gear attachment along its suspension axis during physics updates. Include stock terrain and layer 15 in the aircraft's normal mask. Exclude triggers, the vessel's own parts and out-of-travel hits. Evaluate the actual hit normal and suspension travel before accepting a load. When more than one surface is present, use the nearest valid support.
* A single-part aircraft still needs a separate suspension calculation at every wheel. Apply forces at their contact points. Filtering only by a child part or trusting a single ray from the vessel origin can select the aircraft itself or tip it on a slope.
* Decks stream, tilt with the surveyed profile and rebase with the planet. Recheck the hit each physics tick. Never retain a world point or assume a static collider has a rigidbody. Clear stale compression on warp, vessel changes and teleports. The optional surface query allocates no scene objects.
* Starts are off by default. Enabling one airport requests both directions of all safe strips. Taxi starts need separate approval. An editor spawn transform is 0.35 m above the sampled deck or terrain. This offset does not define the aircraft's wheel extension, centre of mass or clearance. Use the craft's own landing geometry.
* Flight preview opens a separate confirmation. Its descent target starts with 18 m above terrain plus any deck correction. It does not register a launch site. Keep normal ground detection active as scenery streams in.

## Cabin and input

The optional assembly `ReVehicles` can expose `ReVehicles.ReVehiclesBridge` or a global `ReVehiclesBridge`. Use public static Boolean properties `Available` and `CabinActive`. Zero-argument Boolean methods and static Boolean fields also work. Binding happens on flight setup. The scan checks both camera owners regardless of assembly order. ReCivil only reads these flags. It never calls a cockpit toggle or tutorial and never acquires camera ownership.

With an active cabin ReCivil declines position requests and transfer authorization, closes its open position or departure view and releases its associated locks. The flight shortcut is Alt+Y. An aircraft's raw Unity shortcuts should also respect KSP keyboard locks, text entry and IME composition. Use `IsOpen()` to detect either ReCivil picker when implementing conflicting raw shortcuts. The camera check is independent of the optional ReCam integration.

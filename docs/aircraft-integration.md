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
| `bool TryGetAirfieldSurface(UnityEngine.Collider collider, out string airport, out string lowEnd, out string highEnd, out bool taxiway)` | Identify an active ReCivil runway or taxi surface by collider identity. |

Opening a search returns whether the panel accepted the request. Results load asynchronously. These calls never enable a departure, choose a runway end or move a vessel. Airport IDs are the stable database codes. An apron or taxi hit reports the associated primary strip and sets `taxiway` to true. A false return clears the strings and flag. It can still be a valid stock surface.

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

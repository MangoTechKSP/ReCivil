# ReCivil 1.4.0 Beta 28

**Collisions and durability** adds two optional physical obstacles and four separate resistance controls. All six start off. Buildings and tree trunks can stop a slow craft when enabled. You can make scenery harder to damage without adding solid obstacles. Restore easy damage clears all six choices.

- Roof equipment, balconies and awnings pass hits to the building beneath them. A broken pane can leave an opening in an otherwise intact wall.
- Damage to a street, bridge deck or lamp follows the local section. Runway pavement is cut at the same boundaries as the deck so an intact neighbour cannot cover a destroyed section.
- Vehicles, pedestrians, birds and vegetation use additional contact checks. A single flight retains local damage through district changes. Decorative pieces can still share one parent.
- Local power loss includes older lit windows and flashing approach fixtures. Nearby obstacles update within a distance and speed budget.

- Airport ground layouts now include 401 additional parallel lanes with two exits each, selected from runway geometry. Curved yellow lines and holding marks lead to the strip. Lit layouts have inset green lights and blue edges. See the taxiways guide for coverage limits.
- ReCivil road vehicles avoid marked airfields, modelled apron areas, launch compounds and the active space centre. Generic stands no longer contain parked service vehicles. Roads, aircraft and player craft remain.

Extract the single GameData folder into the KSP directory. Use a disposable save while testing this beta. Flight physics and frame rates still need in-game validation. See the included collisions guide for limits and test routes.

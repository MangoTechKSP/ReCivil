# Tower obstruction lights

At dusk, look towards the crowns of the ITC and Grand Gateway towers in Xujiahui, China Zun in Beijing or the Empire State Building in New York. Follow one tower for several seconds. Its red lights come on together, then fade. Nearby towers can peak at different times. During the day the lit discs disappear.

## Timing and placement

Each two-second cycle has a 56 ms rise, a plateau until 354 ms and a fade ending at 480 ms. A stable building key selects one of 64 phase offsets. The simulation approximates a synchronised red installation at 30 flashes per minute, informed by [FAA AC 70/7460-1M Change 1, Appendix A](https://www.faa.gov/documentLibrary/media/Advisory_Circular/AC_70-7460-1M_Change_1_POST.pdf#page=77). Individual sites and countries have different requirements. Colours, intensities and timing here are artistic estimates.

Authored lamps use the actual housings. Broad mast caps carry a larger depth offset so the casing does not hide the lit disc in a level view. This affects the apparent depth of the aperture only. Packed landmark meshes can reuse the distant model's fixture locations. On eligible generated buildings at least 100 m tall, the system selects up to four exterior roof vertices, separated by at least 16 m. A separate fallback uses a high point on other tall landmark meshes and skips selected historic structures.

Generated towers check nearby buildings once during tile construction. A beacon inside a taller wall or sharing another lamp's position can move up to 16 m along its own roof perimeter. Candidate positions must keep the original elevation and avoid crowding the other lamps on that roof. If the perimeter offers no better position the original light remains. It can still disappear behind real obstructions.

In 20 offline districts at a flat ground datum, 147 of 7,096 ordinary lights moved at each detail level. Near-view roof lots with every light centre hidden from all sampled directions fell from 39 to 27. The distant count fell from 38 to 26. The check used identical positions and phases at both distances. On seven measured districts the placement pass took less than 0.4% of the district worker's CPU cycles. A narrow Bangkok roof remains hidden behind nearby equipment in the close model.

The city shader animates one quad per aperture using Unity time and the existing night and power controls. Changing the view does not restart the cycle. No light objects, timers or physics bodies are created per lamp. Test twilight, damage, close and distant views and pauses on graphics hardware. CPU previews use simulated glow and window lighting.

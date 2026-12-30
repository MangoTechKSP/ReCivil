# Tower obstruction lights

At dusk, look towards the crowns of the ITC and Grand Gateway towers in Xujiahui, China Zun in Beijing or the Empire State Building in New York. Follow one tower for several seconds. Its red lights come on together, then fade. Nearby towers can peak at different times. During the day the lit discs disappear.

## Timing and placement

Each two-second cycle has a 56 ms rise, a plateau until 354 ms and a fade ending at 480 ms. A stable building key selects one of 64 phase offsets. The simulation approximates a synchronised red installation at 30 flashes per minute, informed by [FAA AC 70/7460-1M Change 1, Appendix A](https://www.faa.gov/documentLibrary/media/Advisory_Circular/AC_70-7460-1M_Change_1_POST.pdf#page=77). Individual sites and countries have different requirements. Colours, intensities and timing here are artistic estimates.

Authored lamps use the actual housings. Broad mast caps carry a larger depth offset so the casing does not hide the lit disc in a level view. This affects the apparent depth of the aperture only. Packed landmark meshes can reuse the distant model's fixture locations. On eligible generated buildings at least 100 m tall, the system selects up to four exterior roof vertices, separated by at least 16 m. A separate fallback uses a high point on other tall landmark meshes and skips selected historic structures.

The city shader animates one quad per aperture using Unity time and the existing night and power controls. Changing the view does not restart the cycle. No light objects, timers or physics bodies are created per lamp. Test twilight, damage, close and distant views and pauses on graphics hardware. CPU previews use simulated glow and window lighting.

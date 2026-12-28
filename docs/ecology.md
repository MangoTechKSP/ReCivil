# Wildlife and woodland

ReCivil uses mapped meadow and forest masks on loaded near tiles. Geographic bands choose potential herds, not surveyed animal positions. Look for zebra in the southern African interior, caribou in northern North America and Scandinavia, pronghorn on the western North American plains, or deer in Nara and Richmond Park.

Each herd probes parallel, tile-local routes up to 180 m long. Open routes of at least 28 m support a twelve-minute feeding cycle based on universal time. Animals graze locally when blocked. They cannot migrate across unloaded tiles. EVA proximity and approaching vessels trigger a head lift and flight response. The existing vessel collision test still excludes EVA. The renderer draws up to 24 animals or eight in performance mode.

At high detail the forest grid spacing falls from 12 to 9.5 m. Silver birch, Mediterranean cypress and acacia add regional crowns and simplified distance meshes. Inventoried and hand-placed trees retain their original assignments. Alternate crowns use the existing broadleaf collision and broken-tree model.

## Flight checks for a GPU-equipped installation

1. Enable vegetation without Parallax scatter. Verify trees are visible outside the active space center and absent from its exclusion zone. Disable vegetation and check that hand-placed trees remain.
2. Approach a grazing herd on EVA to within 12 m. Check the startle pose, faster stride, recovery and lack of EVA collision damage.
3. Observe a broad meadow for twelve minutes at normal time. Check travel in both directions, grazing stops and avoidance of roads and water. Revisit after a floating-origin shift.
4. Compare near and far crowns at 109 m. Enable performance mode and confirm reduced draw distance and a lower animal cap.

# Beijing Daxing International Airport

## Reference evidence

- [Zaha Hadid Architects](https://www.zha.com/projects/architecture/beijing-daxing-international-airport?disclaimer=true) describes the joint design with ADP Ingénierie and the six branching daylight paths. [Arup](https://www.arup.com/en-us/projects/beijing-daxing-international-airport/) describes the design team and its structural review.
- [The architect’s roof plan and photographs by Hufton+Crow](https://mag.tecture.jp/project/20200913-beijing-daxing-international-airport/) inform the curved white soffits, recessed raked glazing, inclined bridge braces, ground service bays, entry islands and roof contours. The project specifications give a 45 m central skylight and bronze-finished aluminium cladding. The warm metal color represents the finish.
- [Beijing municipal airport profile](https://zdzqgw.beijing.gov.cn/zqfw/bjdxgjjc/bjdxgjjcjs/202410/t20241012_3917907.html) describes five piers, the 80 m glass dome, eight primary column locations and 104 boarding bridges. [Architectural Digest’s overhead photograph](https://www.architecturaldigest.com/gallery/futuristic-airports-designed-famous-architects), [the construction company’s aerial view](https://en.ccccltd.cn/yw/djt/Airport_Engineering/202108/t20210827_141708.html) and [the January 2019 roof detail](https://finance.sina.com.cn/roll/2019-01-21/doc-ihqfskcn9187892.shtml) show the elliptical light wells, radiating seams, offset garden slots, woven dome ribs and the separated northern entrance.
- [Terminal relation 12731810](https://www.openstreetmap.org/relation/12731810), [service building 638506047](https://www.openstreetmap.org/way/638506047), the gate and parking-position survey, and the jet bridge paths use map data © [OpenStreetMap contributors](https://www.openstreetmap.org/copyright), [ODbL 1.0](https://opendatacommons.org/licenses/odbl/1-0/). OSM snapshots are from 28 December 2026. The gate survey uses the bounding box 39.502, 116.399, 39.516, 116.424. The measurements use ReCivil’s local spherical projection. The source photographs and plans are study references only.

## Geometry and limits

The model uses one ring of six primary oval daylight wells and two additional wells on the check-in side. Each has an actual recessed throat and curved glass. Narrower sockets lie at the two outer shoulders. The five airside wings carry tapered garden courts. The north hall has a separate waisted fan roof. The check-in road, viaduct, canopy islands and planting are decorative. They introduce no colliders or spawn markers.

The five modeled garden centers are 0.39–2.07 m from their mapped centroids. The convex hull of the complete near model clears the four catalog runway edges by at least 487 m. This does not establish clearances to aircraft, local scenery, uneven terrain or dynamic taxi traffic.

The boarding system includes 50 fixed corridor projections from the OSM terminal outline, 17 small junctions and 82 movable bridge paths. Of these, 24 use the actual OSM centerlines to within 0.065 m at their endpoints. The other 58 approximate bridge orientation from nearby surveyed aircraft stand lines. Every root meets a fixed corridor or junction. The model does not claim to reproduce all 104 reported boarding bridges. Positions of the roof seams, intermediate heights, facade openings, planting and the road profile are architectural approximations. The interior is not modeled.

## Roof, glazing and access

The central lantern and eight principal light wells use triangular glazing, with panel edges defined by the three corners of each face. Curved ribs sweep outward from the hexagonal eye and meet the six glazed roof ribbons. The near model adds a second glazing ring and follows the changing bronze panel seams around each well. The curved entrance eave and the adjacent roof surface share the same interpolated edge. The white soffits receive warm indirect light.

Passenger windows line up with the facade mullions and horizontal framing on both sides of each pier. The fixed and mobile boarding galleries have separate, dimmer lighting. The photovoltaic strips on the northern transport building remain unlit. The terminal and station share the same road alignment as before. The shelters now follow the curve of the elevated road, with their supports on the two passenger islands.

## Offline checks

The detailed mesh has 56,448 triangles and the distance mesh has 5,646. Both preserve the original overall bounds and the 45 m lantern apex. Clipping the exported geometry against an 18 m carriageway centered on the elevated road found no intrusion into the first 4.5 m of headroom. The minimum measured headroom was 5.21 m in the detailed model and 8.46 m at distance. The carriageway used for this check is a modelling assumption.

Day and dusk comparisons used Direct3D 11 WARP with the exported geometry and City material functions. In nine near and five far cameras, setting every powered vertex gain to zero matched a separate render with global lighting intensity set to zero, pixel for pixel. The comparison holds the sky and exposure fixed. The offline wrapper uses an approximate lighting model without terrain, changing weather or live reflection probes. The low-detail model simplifies the lantern ribs, shelter details and mobile boarding equipment.

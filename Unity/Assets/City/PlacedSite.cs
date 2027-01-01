using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace ReCivil
{
    [Serializable]
    public sealed class PlacedSite
    {
        public string Id, Label, Asset, Path;
        public double Lat, Lon;
        public float Radius, Scale = 1, Angle, Elevation;
        public bool Level;

        float Shoulder => Level ? Mathf.Clamp(Radius * .18f, 1.2f, 12) : 0;
        float Footprint => Radius + Shoulder;

        static bool Intersects(Vector2 centre, float radius, Vector2 min, Vector2 max)
        {
            float dx = centre.x - Mathf.Clamp(centre.x, min.x, max.x);
            float dz = centre.y - Mathf.Clamp(centre.y, min.y, max.y);
            return dx * dx + dz * dz <= radius * radius;
        }

        public static bool Cleared(Grid g, Vector2 min, Vector2 max)
        {
            if (g.Sites == null) return false;
            foreach (var site in g.Sites)
                if (site != null && site.Radius > 0 &&
                    Intersects(g.Local(site.Lat, site.Lon), site.Footprint, min, max)) return true;
            return false;
        }

        // Return the interior interval of a line segment in the clearing.
        // Project first to preserve precision on long paths crossing a small disk.
        static bool Cut(Vector2 a, Vector2 b, Vector2 centre, float radius, out float enter, out float exit)
        {
            enter = exit = 0;
            if (!Intersects(centre, radius, Vector2.Min(a, b), Vector2.Max(a, b))) return false;
            var delta = b - a;
            double length2 = (double)delta.x * delta.x + (double)delta.y * delta.y;
            if (length2 < 1e-10) return false;
            var v = centre - a;
            double t = (v.x * (double)delta.x + v.y * (double)delta.y) / length2;
            double x = v.x - delta.x * t, z = v.y - delta.y * t;
            double chord2 = radius * (double)radius - x * x - z * z;
            if (chord2 <= 0) return false;
            double half = Math.Sqrt(chord2 / length2);
            enter = (float)Math.Max(0, t - half);
            exit = (float)Math.Min(1, t + half);
            return enter < exit;
        }

        // Keep all original vertices up to the first cut, then split the path
        // at each pair of intersections. An empty list removes the whole road.
        static List<List<Vector2>> Trim(List<List<Vector2>> paths, Vector2 centre, float radius, Grid.Clearance? box=null)
        {
            List<List<Vector2>> result = null;
            for (int p = 0; p < paths.Count; p++)
            {
                var path = paths[p];
                List<Vector2> run = null;
                for (int i = 1; i < path.Count; i++)
                {
                    Vector2 a = path[i - 1], b = path[i];
                    float enter,exit;
                    bool hit=box.HasValue ? box.Value.Cut(a,b,radius,out enter,out exit) :
                        Cut(a,b,centre,radius,out enter,out exit);
                    if (!hit)
                    {
                        if (run != null) run.Add(b);
                        continue;
                    }
                    if (result == null) result = paths.GetRange(0, p);
                    if (run == null) run = path.GetRange(0, i);
                    if (enter > 0) run.Add(Vector2.Lerp(a, b, enter));
                    if (run.Count >= 2) result.Add(run);
                    run = new List<Vector2>();
                    if (exit < 1)
                    {
                        run.Add(Vector2.Lerp(a, b, exit));
                        run.Add(b);
                    }
                    else if (box.HasValue ? !box.Value.Contains(b,radius-.001f) :
                        Vector2.SqrMagnitude(b - centre) >= radius * radius) run.Add(b);
                }
                if (result == null) continue;
                if (run == null) result.Add(path);
                else if (run.Count >= 2) result.Add(run);
            }
            return result ?? paths;
        }

        public static List<Feature> ClearRoads(Grid g,List<Feature> data)=>TrimRoads(g,data,null);
        internal static List<Feature> TrimRoads(Grid g,List<Feature> data,List<RoadFloor> frontages,
            List<RoadFloor> walkways=null,List<RoadFloor> footbridges=null)
        {
            if ((g.Sites == null || g.Sites.Length == 0) && g.RouteExclusions==null &&
                g.FloorSources==null && g.BridgeSources==null && frontages==null && walkways==null && footbridges==null) return data;
            List<RoadFloor> floors=null,bridges=null;
            var result = new List<Feature>(data.Count);
            foreach (var f in data)
            {
                if (f.Layer != "transportation") { result.Add(f); continue; }
                var paths = f.Paths;
                float width = District.Width(f.Class);
                // District.Road extends each end to close cracks at junctions.
                float endCap = District.RoadExtension(width);
                float margin = width * .5f + endCap;
                // Reserve room for the longest vehicles and turning offsets.
                if(g.RouteExclusions!=null)foreach(var zone in g.RouteExclusions){
                    paths=Trim(paths,Vector2.zero,margin+16,zone);
                    if(paths.Count==0)break;
                }
                if(paths.Count>0 && g.FloorSources!=null && f.Level>=0 && f.Bridge!="tunnel"){
                    if(floors==null){
                        floors=new List<RoadFloor>();
                        foreach(var load in g.FloorSources)load(floors);
                    }
                    if(floors.Count>0)paths=RoadFloor.Trim(paths,floors,margin);
                }
                // The departures deck replaces only the mapped viaduct.
                // Below it, surface vehicles and tunnels retain their routes.
                if(paths.Count>0 && g.BridgeSources!=null && f.Bridge=="bridge" && f.Level>=0 && f.Level<=4){
                    if(bridges==null){
                        bridges=new List<RoadFloor>(g.BridgeSources.Count);
                        foreach(var source in g.BridgeSources)bridges.Add(source());
                    }
                    // The two road surfaces meet along the direction of travel.
                    // A half-width setback here would leave a hole at each end.
                    paths=RoadFloor.Trim(paths,bridges,endCap,Math.Max(1,f.Level));
                }
                if(paths.Count>0 && frontages!=null && f.Level==0 && f.Bridge!="bridge" && f.Bridge!="tunnel")
                    paths=RoadFloor.Trim(paths,frontages,margin);
                if(paths.Count>0 && f.Class=="path" && f.Level>=0 && f.Bridge!="tunnel"){
                    if(footbridges!=null && f.Bridge=="bridge" && f.Level<=1)
                        paths=RoadFloor.Trim(paths,footbridges,margin);
                    if(walkways!=null && f.Level==0 && f.Bridge!="bridge")
                        paths=RoadFloor.Trim(paths,walkways,margin);
                }
                if (g.Sites!=null) foreach (var site in g.Sites)
                {
                    if (site == null || !(site.Radius > 0)) continue;
                    paths = Trim(paths, g.Local(site.Lat, site.Lon), site.Footprint + margin);
                    if (paths.Count == 0) break;
                }
                if (paths.Count == 0) continue;
                if (paths == f.Paths) result.Add(f);
                else result.Add(new Feature {
                    Layer = f.Layer, Class = f.Class, Sub = f.Sub, Bridge = f.Bridge,
                    H = f.H, Min = f.Min, Type = f.Type, Year = f.Year, Level = f.Level,
                    Oneway = f.Oneway, Survey = f.Survey, Hide = f.Hide, FromImage = f.FromImage, StreamedRoof=f.StreamedRoof,
                    Paths = paths
                });
            }
            if(bridges!=null && !g.Distant)BridgeGrade.Prepare(g,result,bridges);
            return result;
        }

        // Clip each platform wedge to this tile before sampling the toe of the
        // embankment. During clipping, Y is the blend from platform to ground.
        sealed class Platform
        {
            readonly District district;
            readonly Vector2 centre;
            readonly float elevation, half;
            readonly Vector3[] ring = new Vector3[12], scratch = new Vector3[12];

            public Platform(District district, Vector2 centre, float elevation)
            {
                this.district = district;
                this.centre = centre;
                this.elevation = elevation;
                half = district.G.Size * .5f;
            }

            public float Height(Vector2 p)
            {
                // A common tangent plane at the selected geographic anchor.
                return elevation - (float)((2 * Vector2.Dot(p, centre) - centre.sqrMagnitude) / (2 * Grid.R));
            }

            void Polygon(int count, int color, int style)
            {
                for (int side = 0; side < 4; side++)
                {
                    int n = 0;
                    var a = ring[count - 1];
                    int axis = side < 2 ? 0 : 2;
                    int sign = side % 2 == 0 ? 1 : -1;
                    float edge = sign * a[axis] - half;
                    for (int i = 0; i < count; i++)
                    {
                        var b = ring[i];
                        float next = sign * b[axis] - half;
                        if ((edge > 0) != (next > 0))
                            scratch[n++] = Vector3.Lerp(a, b, edge / (edge - next));
                        if (next <= 0) scratch[n++] = b;
                        a = b;
                        edge = next;
                    }
                    if (n < 3) return;
                    Array.Copy(scratch, ring, n);
                    count = n;
                }
                for (int i = 0; i < count; i++)
                {
                    var p = new Vector2(ring[i].x, ring[i].z);
                    ring[i].y = Mathf.Lerp(Height(p), district.G.H(p) - .35f, ring[i].y);
                }
                for (int i = 2; i < count; i++)
                {
                    var cross = Vector3.Cross(ring[i - 1] - ring[0], ring[i] - ring[0]);
                    if (cross.y > 1e-6f)
                        district.Pads.Tri(ring[0], ring[i - 1], ring[i], color, style);
                }
            }

            public void Build(float radius, float outer)
            {
                int count = Mathf.Clamp(Mathf.CeilToInt(2 * Mathf.PI * outer / 6), 32, 256);
                var previous = Vector2.right;
                for (int i = 1; i <= count; i++)
                {
                    float angle = -2 * Mathf.PI * i / count;
                    var direction = i == count ? Vector2.right : new Vector2(Mathf.Cos(angle), Mathf.Sin(angle));
                    var a = Batch.P(centre + previous * radius, 0);
                    var b = Batch.P(centre + direction * radius, 0);
                    ring[0] = Batch.P(centre, 0);
                    ring[1] = a;
                    ring[2] = b;
                    Polygon(3, 0xaaa79c, 15);
                    ring[0] = a;
                    ring[1] = Batch.P(centre + previous * outer, 1);
                    ring[2] = Batch.P(centre + direction * outer, 1);
                    ring[3] = b;
                    Polygon(4, 0x877c68, 0);
                    previous = direction;
                }
            }
        }

        static void Transform(Batch batch, float scale, Vector3 anchor, float radians)
        {
            float c = Mathf.Cos(radians), s = Mathf.Sin(radians);
            Vector3 Rotate(Vector3 v) => new Vector3(c * v.x - s * v.z, v.y, s * v.x + c * v.z);
            for (int i = 0; i < batch.V.Count; i++)
            {
                batch.V[i] = anchor + Rotate(batch.V[i]) * scale;
                batch.Normals[i] = Rotate(batch.Normals[i]);
            }
        }

        void Place(District d, Vector3 anchor)
        {
            if (string.IsNullOrEmpty(Asset)) return;
            int kind = Asset == "oak" ? 0 : Asset == "pine" ? 1 : Asset == "palm" ? 2 : -1;
            if (kind >= 0)
            {
                d.Plants.Add(new Plant {
                    Position = anchor - Vector3.up * (.22f * Scale),
                    Placed = true, Kind = kind, Size = Scale, Yaw = Mathf.Repeat(-Angle, 360)
                });
                return;
            }
            float radians = Angle * Mathf.Deg2Rad;
            var part = new District.Structure();
            if (Asset == "obj") ModelImport.Load(Path, part.Near, part.Glass, Scale, anchor, radians);
            else
            {
                var mark = Array.Find(Classic.Towers, item => item.Id == Asset);
                if (mark != null)
                {
                    Classic.Tower(part.Near, Vector3.zero, mark, false);
                    Classic.Tower(part.Far, Vector3.zero, mark, true);
                }
                else
                {
                    mark = Array.Find(Landmark.All, item => item.Id == Asset);
                    if (mark == null) throw new InvalidDataException("Unknown landmark " + Asset);
                    new Landmark(part.Near, Vector3.zero, mark, false, part.Glass).Build();
                    new Landmark(part.Far, Vector3.zero, mark, true).Build();
                }
                Transform(part.Near, Scale, anchor, radians);
                Transform(part.Far, Scale, anchor, radians);
                Transform(part.Glass, Scale, anchor, radians);
            }
            d.Register(part, "site-" + Id, anchor.y);
            d.Special++;
        }

        public static void Build(District d)
        {
            var g = d.G;
            if (g.Sites == null) return;
            foreach (var site in g.Sites)
            {
                if (site == null) continue;
                try
                {
                    var p = g.Local(site.Lat, site.Lon);
                    float height = g.H(p);
                    if (site.Radius > 0)
                    {
                        d.Circle(p, site.Footprint, District.Block);
                        if (site.Level)
                        {
                            var pad = new Platform(d, p, site.Elevation);
                            pad.Build(site.Radius, site.Footprint);
                            height = pad.Height(p);
                        }
                    }
                    // The clearing may touch many tiles. Only the owner creates
                    // the object and its damage record.
                    int x = ((int)Grid.TileX(site.Lon) + Grid.N) % Grid.N;
                    if (x == g.X && (int)Grid.TileY(site.Lat) == g.Y)
                        site.Place(d, Batch.P(p, height));
                }
                catch (Exception ex)
                {
                    string message = (site.Label ?? site.Asset) + " · " + ex.Message;
                    if (d.SiteError == null) d.SiteError = message.Substring(0, Math.Min(160, message.Length));
                }
            }
        }
    }
}

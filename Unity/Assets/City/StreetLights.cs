using System;
using System.Collections.Generic;
using UnityEngine;

namespace ReCivil
{
    // One worker-side bake per district. Poles join the road mesh, and its
    // vertex alpha stores the street-level illumination beneath each fixture.
    public sealed class StreetLights : Form
    {
        internal const int MaxLamps = 480;
        const float CellWidth = 22;
        const float Separation = 18;
        readonly District district;
        readonly float half;
        readonly int stride;
        readonly int[] cells;
        readonly Vector3[] heads = new Vector3[MaxLamps];
        readonly int[] next = new int[MaxLamps];
        int count;

        StreetLights(District district) : base(district.Roads, Vector3.zero)
        {
            this.district = district;
            half = district.G.Size * .5f;
            // Border cells cover the whole road ribbon at clipped tile edges.
            stride = Mathf.CeilToInt(district.G.Size / CellWidth) + 4;
            cells = new int[stride * stride];
        }

        public static int Build(District district, List<Feature> features)
        {
            int vertices = district.Roads.V.Count;
            if (vertices == 0) return 0;
            var spans = district.RoadIndex = new RoadSpans(district.G, district.Roads);
            var lights = new StreetLights(district);
            lights.Place(features);
            spans.Bind(district.Roads);
            for (int i = 0; i < vertices; i++) {
                byte gain=lights.Gain(district.Roads.V[i],out int emitter);
                district.Roads.SetLamp(i,gain);
                if(gain>0)district.Roads.RoadEmitter(i,spans.LampId(emitter));
            }
            return lights.count;
        }

        int Cell(float x, float z)
        {
            int col = Mathf.Clamp((int)((x + half + CellWidth * 2) / CellWidth), 1, stride - 2);
            int row = Mathf.Clamp((int)((z + half + CellWidth * 2) / CellWidth), 1, stride - 2);
            return col + row * stride;
        }

        // The same small spatial index serves junction spacing and light falloff.
        float Closest(Vector2 point, float ground, bool checkHeight, out int emitter)
        {
            emitter=-1;
            float best = Separation * Separation;
            int centre = Cell(point.x, point.y);
            for (int row = centre - stride; row <= centre + stride; row += stride)
                for (int col = row - 1; col <= row + 1; col++)
                    for (int k = cells[col] - 1; k >= 0; k = next[k])
                    {
                        Vector3 p = heads[k];
                        if (checkHeight && Mathf.Abs(p.y - ground) > 3) continue;
                        float dx = p.x - point.x, dz = p.z - point.y;
                        float d=dx*dx+dz*dz;
                        if(d<best){best=d;emitter=k;}
                    }
            return best;
        }

        byte Gain(Vector3 vertex, out int emitter)
        {
            emitter=-1;
            if (count == 0) return 0;
            float distance2 = Closest(new Vector2(vertex.x, vertex.z), vertex.y, true, out emitter);
            float weight = Mathf.Max(0, 1 - distance2 / (16 * 16));
            return (byte)(255 * weight * weight);
        }

        void Place(List<Feature> features)
        {
            var grid = district.G;
            var random = new System.Random(grid.X * Grid.N + grid.Y);
            var routes = new List<Feature>();
            foreach (var road in features)
            {
                if (road.Layer != "transportation" || road.Level != 0 || road.Sub == "steps" ||
                    road.Bridge == "bridge" || road.Bridge == "tunnel" || District.Width(road.Class) < 6)
                    continue;
                routes.Add(road);
            }
            // The source often sorts roads by location. Shuffle reproducibly
            // so a dense district cannot spend its budget in just one corner.
            for (int i = routes.Count - 1; i > 0; i--)
            {
                int j = random.Next(i + 1);
                var temp = routes[j];
                routes[j] = routes[i];
                routes[i] = temp;
            }
            foreach (var road in routes)
            {
                float width = District.Width(road.Class);
                float spacing = width >= 10 ? 32 : 39;
                foreach (var path in road.Paths)
                {
                    float offset = spacing * (.2f + .6f * (float)random.NextDouble());
                    int side = random.Next(2) == 0 ? -1 : 1;
                    for (int i = 1; i < path.Count; i++)
                    {
                        Vector2 a = path[i - 1], delta = path[i] - a;
                        float length = delta.magnitude;
                        if (length < .01f) continue;
                        Vector2 forward = delta / length;
                        Vector2 normal = new Vector2(-forward.y, forward.x);
                        for (; offset < length; offset += spacing)
                        {
                            Vector2 centre = a + forward * offset;
                            if (Mathf.Max(Mathf.Abs(centre.x), Mathf.Abs(centre.y)) > half - width) continue;
                            bool urban = ((district.Zone(centre) | district.Zone(centre + normal * 11) |
                                district.Zone(centre - normal * 11)) & District.Urban) != 0;
                            if (!urban && (district.Count < 90 || width < 8)) continue;
                            if (TryPlace(centre, normal * side, width) || TryPlace(centre, normal * -side, width))
                                side = -side;
                            if (count == MaxLamps) return;
                        }
                        offset -= length;
                    }
                }
            }
        }

        bool TryPlace(Vector2 centre, Vector2 outward, float width)
        {
            Vector2 foot = centre + outward * (width * .5f + 1.45f);
            const byte avoid = District.Block | District.Forest | District.Water;
            if ((district.Zone(foot) & avoid) != 0) return false;
            float ground = district.G.H(foot);
            if (Mathf.Abs(ground - district.G.H(centre)) > 1.8f) return false;
            float arm = width >= 10 ? 2.8f : 1.9f;
            Vector2 light = foot - outward * arm;
            if (Closest(light, ground, false, out _) < Separation * Separation) return false;

            int cell = Cell(light.x, light.y);
            heads[count] = Batch.P(light, ground);
            next[count] = cells[cell] - 1;
            cells[cell] = ++count;
            district.Circle(foot, 1.4f, District.Block);

            int first=district.Roads.V.Count;
            origin = Batch.P(foot, ground);
            yaw = Mathf.Atan2(-outward.y, -outward.x);
            float h = width >= 10 ? 9.2f : 6.7f;
            const int steel = 0x697278;
            // Narrow steel post, angled outreach, shallow housing and recessed lens.
            Beam(V(0, -.55f, 0), V(0, h - .55f, 0), .092f, steel, 0, 4);
            Beam(V(0, h - .6f, 0), V(arm - .54f, h, 0), .069f, steel, 0, 3);
            int glow = width >= 10 ? 0xffebc4 : 0xffcc89;
            var rim = Rect(1.22f, .48f, h - .105f, arm);
            var cap = Rect(1.03f, .38f, h + .07f, arm);
            Loft(rim, cap, 0x464d50, 0, false);
            Quad(cap[0], cap[1], cap[2], cap[3], 0x464d50);
            // A slightly curved diffuser stays visible from both sides.
            Vector3 start = V(arm - .61f, h - .215f, 0);
            Vector3 end = V(arm + .61f, h - .215f, 0);
            Quad(rim[1], rim[0], start, end, glow, 5);
            Quad(rim[3], rim[2], end, start, glow, 5);
            district.RoadIndex.Lamp(first,district.Roads.V.Count,origin,
                Batch.P(light,ground+h-.09f),Batch.P(centre,district.G.H(centre)+.35f));
            return true;
        }
    }
}

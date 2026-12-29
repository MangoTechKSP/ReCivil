using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using UnityEngine;

namespace ReCivil
{
    // CPU only. Parse and validate the complete asset before touching either
    // destination batch, so an invalid custom model cannot spoil its district.
    public static class ModelImport
    {
        const int MaxExtent = 2000;
        const int MaxLine = 16384;
        static readonly char[] WhiteSpace = { ' ', '\t' };

        public static void Load(string path, Batch solid, Batch glass, float scale, Vector3 anchor, float radians)
        {
            if (solid == null || glass == null) throw new ArgumentNullException(solid == null ? "solid" : "glass");
            if (!(scale > 0) || !Finite(scale) || !Finite(radians) ||
                !Finite(anchor.x) || !Finite(anchor.y) || !Finite(anchor.z))
                throw new ArgumentException("Invalid OBJ transform.");
            Read(path, scale, true).Append(solid, glass, scale, anchor, radians);
        }

        // Preview and save must reject the same input as an actual import.
        // Keep the material bounds, without allocating a transient mesh.
        public static void Validate(string path, float scale) => Read(path, scale, false);

        static Reader Read(string path, float scale, bool keepFaces)
        {
            if (!(scale > 0) || !Finite(scale)) throw new ArgumentException("Invalid OBJ transform.");
            string file = Path.GetFullPath(path);
            if (file.StartsWith(@"\\", StringComparison.Ordinal) ||
                !string.Equals(Path.GetExtension(file), ".obj", StringComparison.OrdinalIgnoreCase))
                throw new InvalidDataException("Expected a local .obj file.");
            var model = new Reader(keepFaces);
            model.Parse(file);
            model.Measure(scale);
            return model;
        }

        sealed class Surface
        {
            public int Color = 0xc2bdb4;
            public float Opacity = 1;
            public Vector3 Low = Vector3.positiveInfinity, High = Vector3.negativeInfinity;
            public long Count;
            public void Include(Vector3 p)
            {
                Low = Vector3.Min(Low, p);
                High = Vector3.Max(High, p);
            }
        }

        struct Polygon
        {
            public int First, Count, TriangleEnd;
            public Vector3 Normal;
            public Surface Finish;
        }

        struct Corner
        {
            public int Vertex;
            public double X, Y, Depth;
        }

        static bool Finite(float x) => !float.IsNaN(x) && !float.IsInfinity(x);

        static float Number(string value)
        {
            if (!float.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture, out var result) ||
                !Finite(result)) throw new InvalidDataException("Invalid OBJ or MTL number.");
            return result;
        }

        // Parse directly from the face record. Splitting a large outline at
        // every space and slash creates several new strings per corner.
        static int Index(string value, ref int position, int count)
        {
            bool negative = value[position] == '-';
            if (negative || value[position] == '+') position++;
            int index = 0;
            while (position < value.Length)
            {
                int digit = value[position] - '0';
                if ((uint)digit > 9) break;
                if (index > (int.MaxValue - digit) / 10)
                    throw new InvalidDataException("OBJ index overflow.");
                index = index * 10 + digit;
                position++;
            }
            if (index == 0 || index > count)
                throw new InvalidDataException("OBJ face index outside the declared list.");
            return negative ? count - index : index - 1;
        }

        static void ReadFile(string path, ref long budget, Action<string, string> read)
        {
            var attributes = File.GetAttributes(path);
            if ((attributes & (FileAttributes.Directory | FileAttributes.ReparsePoint)) != 0)
                throw new InvalidDataException("Expected an ordinary local model file.");
            using (var file = File.Open(path, FileMode.Open, FileAccess.Read, FileShare.Read))
            {
                if (file.Length > budget) throw new InvalidDataException("OBJ or MTL file exceeds its size limit.");
                budget -= file.Length;
                using (var input = new StreamReader(file, new UTF8Encoding(false, true), true))
                {
                    string line;
                    int number = 0;
                    while ((line = input.ReadLine()) != null)
                    {
                        number++;
                        int comment = line.IndexOf('#');
                        line = (comment < 0 ? line : line.Substring(0, comment)).Trim();
                        if (line.Length == 0) continue;
                        int cut = line.IndexOfAny(WhiteSpace);
                        string key = cut < 0 ? line : line.Substring(0, cut);
                        if (line.Length > MaxLine && (key != "f" || !path.EndsWith(".obj", StringComparison.OrdinalIgnoreCase)))
                            throw new InvalidDataException("Overlong OBJ or MTL directive.");
                        string value = cut < 0 ? "" : line.Substring(cut).Trim();
                        try { read(key, value); }
                        catch (InvalidDataException error)
                        {
                            throw new InvalidDataException(Path.GetFileName(path) + " line " + number + " — " + error.Message, error);
                        }
                    }
                }
            }
        }

        sealed class Reader
        {
            readonly List<Vector3> points = new List<Vector3>();
            readonly List<Polygon> polygons;
            List<int> vertices;
            List<int> triangles;
            readonly Surface standard = new Surface();
            Vector3 origin;
            long opaque, transparent;
            public Reader(bool keepFaces)
            {
                current = standard;
                if (keepFaces)
                {
                    polygons = new List<Polygon>();
                    vertices = new List<int>();
                }
            }
            readonly Dictionary<string, Surface> finishes = new Dictionary<string, Surface>(StringComparer.Ordinal);
            readonly HashSet<string> libraries = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            readonly List<int> ring = new List<int>();
            readonly List<Corner> plane = new List<Corner>();
            Surface current;
            int normals, coords;
            long materialBytes = 1024 * 1024;

            Surface Material(string name)
            {
                if (name.Length == 0 || name.Length > 512) throw new InvalidDataException("Invalid material name.");
                if (!finishes.TryGetValue(name, out var result))
                {
                    if (finishes.Count >= 4096) throw new InvalidDataException("Too many materials.");
                    finishes.Add(name, result = new Surface());
                }
                return result;
            }

            static string[] Parts(string text) => text.Split(WhiteSpace, StringSplitOptions.RemoveEmptyEntries);
            static int Channel(string value) => (int)(Mathf.Clamp01(Number(value)) * 255 + .5f);

            void Library(string folder, string name)
            {
                name = name.Trim().Trim('"');
                if (name.StartsWith("./", StringComparison.Ordinal) || name.StartsWith(@".\", StringComparison.Ordinal))
                    name = name.Substring(2);
                if (name.Length == 0 || name.Length > 255 || name.IndexOfAny(new[] { '/', '\\', ':', '\0' }) >= 0 ||
                    !name.EndsWith(".mtl", StringComparison.OrdinalIgnoreCase))
                    throw new InvalidDataException("Material libraries must be sibling .mtl files.");
                if (!libraries.Add(name)) return;
                if (libraries.Count > 16) throw new InvalidDataException("Too many material libraries.");
                string path = Path.Combine(folder, name);
                // Exporters sometimes leave a stale mtllib directive. Retain
                // default diffuse colours when the optional library is absent.
                if (!File.Exists(path)) return;
                Surface material = null;
                ReadFile(path, ref materialBytes, (key, value) =>
                {
                    if (key == "newmtl") material = Material(value);
                    if (material == null) return;
                    if (key == "Kd")
                    {
                        string[] rgb = Parts(value);
                        if (rgb.Length < 3) throw new InvalidDataException("Expected three Kd channels.");
                        material.Color = Channel(rgb[0]) << 16 | Channel(rgb[1]) << 8 | Channel(rgb[2]);
                    }
                    else if (key == "d" || key == "Tr")
                    {
                        if (value.StartsWith("-halo ", StringComparison.Ordinal)) value = value.Substring(6).Trim();
                        float fraction = Mathf.Clamp01(Number(value));
                        material.Opacity = key == "Tr" ? 1 - fraction : fraction;
                    }
                    // No texture paths, commands or additional assets are followed.
                });
            }

            static double Coordinate(string value)
            {
                if (!double.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture, out var result) ||
                    double.IsNaN(result) || double.IsInfinity(result))
                    throw new InvalidDataException("Invalid OBJ coordinate.");
                return result;
            }

            public void Parse(string path)
            {
                double east = 0, up = 0, north = 0;
                string folder = Path.GetDirectoryName(path);
                long budget = long.MaxValue;
                ReadFile(path, ref budget, (key, value) =>
                {
                    switch (key)
                    {
                        case "v":
                            var xyz = Parts(value);
                            if (xyz.Length < 3) throw new InvalidDataException("Expected an XYZ position.");
                            double x = Coordinate(xyz[0]), y = Coordinate(xyz[1]), z = Coordinate(xyz[2]);
                            if (x*x + y*y + z*z > 1e18) throw new InvalidDataException("Oversized source coordinate.");
                            // Retain centimetre details in projected survey coordinates.
                            // The model is still placed relative to its visible bounds.
                            if (points.Count == 0) { east = x; up = y; north = z; }
                            points.Add(new Vector3((float)(x-east), (float)(y-up), (float)(z-north)));
                            break;
                        case "vt": coords++; break;
                        case "vn": normals++; break;
                        case "mtllib":
                            var names = Parts(value);
                            if (names.Length > 1 && names[0].EndsWith(".mtl", StringComparison.OrdinalIgnoreCase))
                                foreach (string name in names) Library(folder, name);
                            else Library(folder, value);
                            break;
                        case "usemtl": current = Material(value); break;
                        case "f": ReadPolygon(value); break;
                    }
                });
            }

            bool TryTriangle(Corner a, Corner b, Corner c)
            {
                // Projection itself can round a straight edge slightly off-line.
                // Leave the corner in the boundary to try another diagonal.
                Cross(points[a.Vertex], points[b.Vertex], points[c.Vertex], out double x, out double y, out double z);
                if (x == 0 && y == 0 && z == 0) return false;
                if (triangles == null) return true;
                triangles.Add(a.Vertex);
                triangles.Add(b.Vertex);
                triangles.Add(c.Vertex);
                return true;
            }

            static void Cross(Vector3 first, Vector3 a, Vector3 b, out double x, out double y, out double z)
            {
                double ax = (double)a.x - first.x, ay = (double)a.y - first.y, az = (double)a.z - first.z;
                double bx = (double)b.x - first.x, by = (double)b.y - first.y, bz = (double)b.z - first.z;
                x = ay * bz - az * by;
                y = az * bx - ax * bz;
                z = ax * by - ay * bx;
            }

            static double Turn(Corner a, Corner b, Corner c) =>
                (b.X - a.X) * (c.Y - a.Y) - (b.Y - a.Y) * (c.X - a.X);

            // When an almost flat ear rounds out of the face plane, prefer
            // another diagonal. Fall back to any valid ear after a full turn
            // so a non-planar input is never rejected for this preference.
            static bool EdgeOn(Corner a, Corner b, Corner c, double area)
            {
                double u = b.Depth - a.Depth, v = c.Depth - a.Depth;
                return Math.Abs(u * (c.X - a.X) - v * (b.X - a.X)) > area ||
                       Math.Abs(u * (c.Y - a.Y) - v * (b.Y - a.Y)) > area;
            }

            static bool Space(char c) => c == ' ' || c == '\t';

            void ReadPolygon(string value)
            {
                ring.Clear();
                int token = 0, cornersRead = 0;
                while (token < value.Length)
                {
                    while (token < value.Length && Space(value[token])) token++;
                    if (token == value.Length) break;
                    int index = Index(value, ref token, points.Count);
                    for (int field = 1; field <= 2 && token < value.Length && value[token] == '/'; field++)
                    {
                        token++;
                        if (token < value.Length && value[token] != '/' && !Space(value[token]))
                            Index(value, ref token, field == 1 ? coords : normals);
                    }
                    if (token < value.Length && !Space(value[token])) throw new InvalidDataException("Malformed face corner.");
                    cornersRead++;
                    if (ring.Count == 0 || !points[ring[ring.Count - 1]].Equals(points[index])) ring.Add(index);
                }
                if (cornersRead < 3) throw new InvalidDataException("Expected at least three corners per face.");
                if (ring.Count > 1 && points[ring[0]].Equals(points[ring[ring.Count - 1]])) ring.RemoveAt(ring.Count - 1);
                if (ring.Count < 3) return;
                Vector3 first = points[ring[0]];
                double nx = 0, ny = 0, nz = 0;
                for (int i = 2; i < ring.Count; i++)
                {
                    Cross(first, points[ring[i - 1]], points[ring[i]], out double x, out double y, out double z);
                    nx += x; ny += y; nz += z;
                }
                double largest = Math.Max(Math.Abs(nx), Math.Max(Math.Abs(ny), Math.Abs(nz)));
                if (largest == 0) return;
                var normal = new Vector3((float)(nx / largest), (float)(ny / largest), (float)(nz / largest));
                current.Count += ring.Count - 2;
                foreach (int vertex in ring) current.Include(points[vertex]);
                // Validate the same source topology during preview and import,
                // even if a later material library hides this face.
                if (ring.Count > 3) Clip(ring, 0, ring.Count, normal);
                if (polygons == null) return;
                // The bounds (including any late changes to visibility) are
                // needed before the actual placed vertices can be triangulated.
                polygons.Add(new Polygon { First = vertices.Count, Count = ring.Count, Normal = normal, Finish = current });
                vertices.AddRange(ring);
            }

            void Clip(List<int> indices, int first, int count, Vector3 normal)
            {
                plane.Clear();
                int z = Math.Abs(normal.x) > Math.Abs(normal.y) ? 0 : 1;
                if (Math.Abs(normal.z) > Math.Abs(normal[z])) z = 2;
                int x = (z + 1) % 3, y = (z + 2) % 3;
                double nx = normal[x], ny = normal[y], nz = normal[z];
                var start = points[indices[first]];
                for (int i = first; i < first + count; i++)
                {
                    int vertex = indices[i];
                    var p = points[vertex];
                    // Both projection vectors are perpendicular to the face
                    // normal. A turn measures the winding of the actual rounded
                    // mesh positions as seen along that normal, even on slopes.
                    double dx = (double)p[x] - start[x], dy = (double)p[y] - start[y], dz = (double)p[z] - start[z];
                    var corner = new Corner {
                        Vertex = vertex,
                        X = dx * nz - dz * nx, Y = dy * nz - dz * ny,
                        Depth = dx * nx + dy * ny + dz * nz
                    };
                    if (plane.Count == 0 || !points[plane[plane.Count - 1].Vertex].Equals(p)) plane.Add(corner);
                }
                if (plane.Count > 1 && points[plane[plane.Count - 1].Vertex].Equals(start)) plane.RemoveAt(plane.Count - 1);
                double area = 0;
                for (int i = 2; i < plane.Count; i++) area += Turn(plane[0], plane[i - 1], plane[i]);
                if (area == 0) return;
                int sign = Math.Sign(area);
                // Small faces use the reusable list directly. Larger outlines
                // use the same projection and winding with a spatial index.
                if (plane.Count > 48)
                {
                    new Outline(this, sign).Clip();
                    return;
                }
                int cursor = 0, misses = 0;
                bool fallback = false;
                while (plane.Count > 3)
                {
                    int size = plane.Count;
                    var a = plane[(cursor + size - 1) % size]; var b = plane[cursor]; var c = plane[(cursor + 1) % size];
                    // A straight boundary sample can still form a real triangle
                    // once a neighbouring corner has been removed.
                    double turn = sign * Turn(a, b, c);
                    bool ear = turn > 0 && (fallback || !EdgeOn(a, b, c, turn));
                    if (ear)
                    {
                        foreach (var t in plane)
                        {
                            if (t.Vertex == a.Vertex || t.Vertex == b.Vertex || t.Vertex == c.Vertex) continue;
                            if (sign * Turn(a, b, t) < 0 || sign * Turn(b, c, t) < 0 ||
                                sign * Turn(c, a, t) < 0) continue;
                            ear = false;
                            break;
                        }
                    }
                    if (ear && TryTriangle(a, b, c))
                    {
                        plane.RemoveAt(cursor);
                        cursor %= plane.Count;
                        misses = 0;
                        fallback = false;
                    }
                    else
                    {
                        if (++misses == size)
                        {
                            if (fallback) throw new InvalidDataException("Invalid or self-intersecting polygon.");
                            misses = 0;
                            fallback = true;
                        }
                        cursor = (cursor + 1) % size;
                    }
                }
                if (sign * Turn(plane[0], plane[1], plane[2]) <= 0 || !TryTriangle(plane[0], plane[1], plane[2]))
                    throw new InvalidDataException("Invalid or self-intersecting polygon.");
            }

            // Hierarchy over consecutive ring spans. Removing a corner only
            // changes the bounds on one path. Long faces avoid both repeated
            // array shifts and scans across the far side of the same polygon.
            sealed class Outline
            {
                const int Block = 12;
                struct Bounds
                {
                    public double Left, Right, Bottom, Top;
                    public int Live;
                }
                readonly Reader source;
                readonly Corner[] corners;
                readonly int[] prior, next;
                readonly Bounds[] nodes;
                readonly int sign, leaves;

                public Outline(Reader reader, int winding)
                {
                    source = reader;
                    sign = winding;
                    int n = reader.plane.Count;
                    prior = new int[n];
                    next = new int[n];
                    corners = reader.plane.ToArray();
                    for (int i = 0; i < n; i++)
                    {
                        prior[i] = i == 0 ? n - 1 : i - 1;
                        next[i] = i == n - 1 ? 0 : i + 1;
                    }
                    leaves = 1;
                    while (leaves <= (n - 1) / Block) leaves *= 2;
                    nodes = new Bounds[leaves * 2];
                    for (int i = (n - 1) / Block; i >= 0; i--) Refresh(i);
                    for (int i = leaves - 1; i > 0; i--) Merge(i);
                }

                void Refresh(int block)
                {
                    Bounds box = default;
                    int start = block * Block;
                    int end = start + Math.Min(Block, corners.Length - start);
                    for (int i = start; i < end; i++)
                    {
                        if (next[i] < 0) continue;
                        var p = corners[i];
                        if (box.Live++ == 0)
                        {
                            box.Left = box.Right = p.X;
                            box.Bottom = box.Top = p.Y;
                        }
                        else
                        {
                            box.Left = Math.Min(box.Left, p.X);
                            box.Right = Math.Max(box.Right, p.X);
                            box.Bottom = Math.Min(box.Bottom, p.Y);
                            box.Top = Math.Max(box.Top, p.Y);
                        }
                    }
                    nodes[leaves + block] = box;
                }

                void Merge(int node)
                {
                    var a = nodes[node * 2];
                    var b = nodes[node * 2 + 1];
                    if (a.Live == 0) { nodes[node] = b; return; }
                    if (b.Live == 0) { nodes[node] = a; return; }
                    nodes[node] = new Bounds
                    {
                        Left = Math.Min(a.Left, b.Left), Right = Math.Max(a.Right, b.Right),
                        Bottom = Math.Min(a.Bottom, b.Bottom), Top = Math.Max(a.Top, b.Top),
                        Live = a.Live + b.Live
                    };
                }

                // The rectangle corner farthest inside each directed edge
                // rejects an entire subtree when it still lies outside the ear.
                bool Outside(Corner from, Corner to, Bounds box)
                {
                    double dx = sign * (to.X - from.X);
                    double dy = sign * (to.Y - from.Y);
                    double u = dy > 0 ? box.Left : box.Right;
                    double v = dx > 0 ? box.Top : box.Bottom;
                    return dx * (v - from.Y) < dy * (u - from.X);
                }

                bool Occupied(int node, int a, int b, int c)
                {
                    var box = nodes[node];
                    if (box.Live == 0) return false;
                    var p = corners[a]; var q = corners[b]; var r = corners[c];
                    if (Outside(p, q, box) || Outside(q, r, box) || Outside(r, p, box)) return false;
                    if (node < leaves)
                        return Occupied(2 * node, a, b, c) || Occupied(2 * node + 1, a, b, c);

                    int start = (node - leaves) * Block;
                    int end = start + Math.Min(Block, corners.Length - start);
                    for (int i = start; i < end; i++)
                    {
                        if (next[i] < 0 || i == a || i == b || i == c) continue;
                        var t = corners[i];
                        if (sign * Turn(p, q, t) >= 0 && sign * Turn(q, r, t) >= 0 &&
                            sign * Turn(r, p, t) >= 0) return true;
                    }
                    return false;
                }

                public void Clip()
                {
                    int remaining = corners.Length, b = 0, misses = 0;
                    bool fallback = false;
                    while (remaining >= 3)
                    {
                        int a = prior[b], c = next[b];
                        double turn = sign * Turn(corners[a], corners[b], corners[c]);
                        if (turn <= 0 || (remaining > 3 &&
                            ((!fallback && EdgeOn(corners[a], corners[b], corners[c], turn)) || Occupied(1, a, b, c))) ||
                            !source.TryTriangle(corners[a], corners[b], corners[c]))
                        {
                            if (++misses == remaining)
                            {
                                if (fallback) throw new InvalidDataException("Invalid or self-intersecting polygon.");
                                misses = 0;
                                fallback = true;
                            }
                            b = c;
                            continue;
                        }
                        if (--remaining < 3) break;
                        next[a] = c;
                        prior[c] = a;
                        next[b] = -1;
                        int block = b / Block;
                        Refresh(block);
                        for (int node = (leaves + block) / 2; node > 0; node /= 2) Merge(node);
                        b = next[c];
                        misses = 0;
                        fallback = false;
                    }
                }
            }

            public void Measure(float scale)
            {
                var min = Vector3.positiveInfinity;
                var max = Vector3.negativeInfinity;
                // A late mtllib can still hide or reclassify earlier faces.
                void Include(Surface material)
                {
                    if (material.Opacity <= 0 || material.Count == 0) return;
                    min = Vector3.Min(min, material.Low);
                    max = Vector3.Max(max, material.High);
                    if (material.Opacity < .999f) transparent += material.Count;
                    else opaque += material.Count;
                }
                Include(standard);
                foreach (var material in finishes.Values) Include(material);
                if (max.x < min.x) throw new InvalidDataException("OBJ has no visible faces.");
                var size = (max - min) * scale;
                if (!(size.x <= MaxExtent && size.y <= MaxExtent && size.z <= MaxExtent))
                    throw new InvalidDataException("Scaled OBJ exceeds 2000 metres.");
                origin = new Vector3((min.x + max.x) * .5f, min.y, (min.z + max.z) * .5f);
            }

            public void Append(Batch solid, Batch glass, float scale, Vector3 anchor, float radians)
            {
                float cos = Mathf.Cos(radians), sin = Mathf.Sin(radians);
                for (int i = 0; i < points.Count; i++)
                {
                    var p = (points[i] - origin) * scale;
                    // OBJ is right handed. Reflect Z and reverse face winding
                    // before applying the same east/north yaw as Form.Rotate.
                    points[i] = anchor + new Vector3(cos * p.x + sin * p.z, p.y, sin * p.x - cos * p.z);
                }
                // Stage all triangles before reserving or changing either batch.
                triangles = new List<int>(checked((int)(3L * (opaque + transparent))));
                for (int i = 0; i < polygons.Count; i++)
                {
                    var face = polygons[i];
                    if (face.Finish.Opacity > 0)
                    {
                        var n = face.Normal;
                        var normal = new Vector3(cos * n.x + sin * n.z, n.y, sin * n.x - cos * n.z);
                        Clip(vertices, face.First, face.Count, normal);
                    }
                    face.TriangleEnd = triangles.Count;
                    polygons[i] = face;
                }
                vertices = null;
                if (triangles.Count == 0) throw new InvalidDataException("OBJ has no visible faces after placement.");
                if (solid == glass) solid.ReserveTriangles(opaque + transparent);
                else
                {
                    solid.ReserveTriangles(opaque);
                    glass.ReserveTriangles(transparent);
                }
                int j = 0;
                foreach (var face in polygons)
                {
                    Batch target = face.Finish.Opacity < .999f ? glass : solid;
                    for (; j < face.TriangleEnd; j += 3)
                    {
                        var a = points[triangles[j]]; var b = points[triangles[j + 2]]; var c = points[triangles[j + 1]];
                        int first = target.Normals.Count;
                        target.Tri(a, b, c, face.Finish.Color);
                        if (target.Normals[first].sqrMagnitude != 0) continue;
                        // Even distinct, non-collinear positions can yield two
                        // parallel float edges. Retry the subtractions in double.
                        Cross(a, b, c, out double x, out double y, out double z);
                        double length = Math.Sqrt(x * x + y * y + z * z);
                        // TryTriangle already checked this cross for zero.
                        target.Normals[first] = target.Normals[first + 1] = target.Normals[first + 2] =
                            new Vector3((float)(x / length), (float)(y / length), (float)(z / length));
                    }
                }
            }
        }
    }

    public sealed partial class Batch
    {
        internal void ReserveTriangles(long triangles)
        {
            if (triangles == 0) return;
            int vertices = checked((int)(V.Count + 3L * triangles));
            int elements = checked((int)(indices.Count + 3L * triangles));
            if (V.Capacity < vertices) V.Capacity = vertices;
            if (Normals.Capacity < vertices) Normals.Capacity = vertices;
            if (uv.Capacity < vertices) uv.Capacity = vertices;
            if (paramsUV.Capacity < vertices) paramsUV.Capacity = vertices;
            if (colours.Capacity < vertices) colours.Capacity = vertices;
            if (indices.Capacity < elements) indices.Capacity = elements;
        }
    }
}

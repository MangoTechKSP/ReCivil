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

        struct Face
        {
            public int A, B, C;
            public Surface Finish;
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
            readonly List<Face> faces;
            readonly Surface standard = new Surface();
            Vector3 origin;
            long opaque, transparent;
            public Reader(bool keepFaces)
            {
                current = standard;
                if (keepFaces) faces = new List<Face>();
            }
            readonly Dictionary<string, Surface> finishes = new Dictionary<string, Surface>(StringComparer.Ordinal);
            readonly HashSet<string> libraries = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            readonly List<int> ring = new List<int>();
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
                        case "f": Polygon(value); break;
                    }
                });
            }

            void Triangle(int a, int b, int c)
            {
                current.Count++;
                current.Include(points[a]);
                current.Include(points[b]);
                current.Include(points[c]);
                faces?.Add(new Face { A = a, B = b, C = c, Finish = current });
            }

            // Project along the dominant component of the polygon normal.
            // Ear clipping preserves concave outlines and either OBJ winding.
            static double Turn(Vector3 a, Vector3 b, Vector3 c, int axis)
            {
                int x = (axis + 1) % 3, y = (axis + 2) % 3;
                return ((double)b[x] - a[x]) * ((double)c[y] - a[y]) - ((double)b[y] - a[y]) * ((double)c[x] - a[x]);
            }

            static bool Space(char c) => c == ' ' || c == '\t';

            void Polygon(string value)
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
                Vector3 first = points[ring[0]], normal = Vector3.zero;
                for (int i = 2; i < ring.Count; i++)
                    normal += Vector3.Cross(points[ring[i - 1]] - first, points[ring[i]] - first);
                int axis = Mathf.Abs(normal.x) > Mathf.Abs(normal.y) ? 0 : 1;
                if (Mathf.Abs(normal.z) > Mathf.Abs(normal[axis])) axis = 2;
                if (normal[axis] == 0) return;
                int sign = Math.Sign(normal[axis]);
                // Small faces use the reusable list directly. Larger outlines
                // use the same projection and winding with a spatial index.
                if (ring.Count > 48)
                {
                    new Outline(this, axis, sign).Clip();
                    return;
                }
                int cursor = 0, misses = 0;
                while (ring.Count > 3)
                {
                    int size = ring.Count;
                    int a = ring[(cursor + size - 1) % size], b = ring[cursor], c = ring[(cursor + 1) % size];
                    var p = points[a]; var q = points[b]; var r = points[c];
                    double turn = sign * Turn(p, q, r, axis);
                    bool ear = turn >= 0;
                    if (turn > 0)
                    {
                        foreach (int other in ring)
                        {
                            if (other == a || other == b || other == c) continue;
                            var t = points[other];
                            if (sign * Turn(p, q, t, axis) < 0 || sign * Turn(q, r, t, axis) < 0 ||
                                sign * Turn(r, p, t, axis) < 0) continue;
                            ear = false;
                            break;
                        }
                    }
                    if (ear)
                    {
                        if (turn > 0) Triangle(a, b, c);
                        ring.RemoveAt(cursor);
                        cursor %= ring.Count;
                        misses = 0;
                    }
                    else
                    {
                        if (++misses == size) throw new InvalidDataException("Invalid or self-intersecting polygon.");
                        cursor = (cursor + 1) % size;
                    }
                }
                Triangle(ring[0], ring[1], ring[2]);
            }

            // Hierarchy over consecutive ring spans. Removing a corner only
            // changes the bounds on one path. Long faces avoid both repeated
            // array shifts and scans across the far side of the same polygon.
            sealed class Outline
            {
                const int Block = 12;
                struct Bounds
                {
                    public float Left, Right, Bottom, Top;
                    public int Live;
                }
                readonly Reader source;
                readonly Vector3[] corners;
                readonly int[] prior, next;
                readonly Bounds[] nodes;
                readonly int axis, sign, x, y, leaves;

                public Outline(Reader reader, int projection, int winding)
                {
                    source = reader;
                    axis = projection;
                    sign = winding;
                    x = (axis + 1) % 3;
                    y = (axis + 2) % 3;
                    int n = reader.ring.Count;
                    prior = new int[n];
                    next = new int[n];
                    corners = new Vector3[n];
                    for (int i = 0; i < n; i++)
                    {
                        corners[i] = reader.points[reader.ring[i]];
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
                            box.Left = box.Right = p[x];
                            box.Bottom = box.Top = p[y];
                        }
                        else
                        {
                            box.Left = Math.Min(box.Left, p[x]);
                            box.Right = Math.Max(box.Right, p[x]);
                            box.Bottom = Math.Min(box.Bottom, p[y]);
                            box.Top = Math.Max(box.Top, p[y]);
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
                bool Outside(Vector3 from, Vector3 to, Bounds box)
                {
                    double dx = sign * ((double)to[x] - from[x]);
                    double dy = sign * ((double)to[y] - from[y]);
                    double u = dy > 0 ? box.Left : box.Right;
                    double v = dx > 0 ? box.Top : box.Bottom;
                    return dx * (v - from[y]) < dy * (u - from[x]);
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
                        if (sign * Turn(p, q, t, axis) >= 0 && sign * Turn(q, r, t, axis) >= 0 &&
                            sign * Turn(r, p, t, axis) >= 0) return true;
                    }
                    return false;
                }

                public void Clip()
                {
                    int remaining = corners.Length, b = 0, misses = 0;
                    while (remaining >= 3)
                    {
                        int a = prior[b], c = next[b];
                        double turn = sign * Turn(corners[a], corners[b], corners[c], axis);
                        if (turn < 0 || (turn > 0 && remaining > 3 && Occupied(1, a, b, c)))
                        {
                            if (++misses == remaining)
                                throw new InvalidDataException("Invalid or self-intersecting polygon.");
                            b = c;
                            continue;
                        }
                        if (turn > 0) source.Triangle(source.ring[a], source.ring[b], source.ring[c]);
                        if (--remaining < 3) break;
                        next[a] = c;
                        prior[c] = a;
                        next[b] = -1;
                        int block = b / Block;
                        Refresh(block);
                        for (int node = (leaves + block) / 2; node > 0; node /= 2) Merge(node);
                        // On a shallow arc, skipping ahead cuts a row of
                        // equally thin ears. A shift to the placement origin
                        // can round their three points onto a single line.
                        // Extend this chord until its height exceeds 0.2%
                        // of its length, then resume alternating corners.
                        double dx = (double)corners[a][x] - corners[c][x];
                        double dy = (double)corners[a][y] - corners[c][y];
                        b = turn <= .002 * (dx * dx + dy * dy) ? c : next[c];
                        misses = 0;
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
                if (solid == glass) solid.ReserveTriangles(opaque + transparent);
                else
                {
                    solid.ReserveTriangles(opaque);
                    glass.ReserveTriangles(transparent);
                }
                float cos = Mathf.Cos(radians), sin = Mathf.Sin(radians);
                for (int i = 0; i < points.Count; i++)
                {
                    var p = (points[i] - origin) * scale;
                    // OBJ is right handed. Reflect Z and reverse face winding
                    // before applying the same east/north yaw as Form.Rotate.
                    points[i] = anchor + new Vector3(cos * p.x + sin * p.z, p.y, sin * p.x - cos * p.z);
                }
                foreach (var face in faces)
                {
                    if (face.Finish.Opacity <= 0) continue;
                    Batch target = face.Finish.Opacity < .999f ? glass : solid;
                    target.Tri(points[face.A], points[face.C], points[face.B], face.Finish.Color);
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

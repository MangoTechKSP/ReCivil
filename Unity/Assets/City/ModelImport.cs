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
        const int MaxVertices = 120000;
        const int MaxTriangles = 100000;
        const int MaxFace = 256;
        const int MaxExtent = 2000;
        const int MaxLine = 16384;
        static readonly char[] WhiteSpace = { ' ', '\t' };

        public static void Load(string path, Batch solid, Batch glass, float scale, Vector3 anchor, float radians)
        {
            if (solid == null || glass == null) throw new ArgumentNullException(solid == null ? "solid" : "glass");
            if (!(scale > 0) || !Finite(scale) || !Finite(radians) ||
                !Finite(anchor.x) || !Finite(anchor.y) || !Finite(anchor.z))
                throw new ArgumentException("Invalid OBJ transform.");
            string file = Path.GetFullPath(path);
            if (file.StartsWith(@"\\", StringComparison.Ordinal) ||
                !string.Equals(Path.GetExtension(file), ".obj", StringComparison.OrdinalIgnoreCase))
                throw new InvalidDataException("Expected a local .obj file.");
            var model = new Reader();
            model.Parse(file);
            model.Append(solid, glass, scale, anchor, radians);
        }

        sealed class Surface
        {
            public int Color = 0xc2bdb4;
            public float Opacity = 1;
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

        static int Index(string value, int count)
        {
            if (!int.TryParse(value, NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out var index) ||
                index == 0 || index > count || index < -count)
                throw new InvalidDataException("OBJ face index outside the declared list.");
            return index > 0 ? index - 1 : count + index;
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
                        if (line.Length > MaxLine) throw new InvalidDataException("Overlong OBJ or MTL line.");
                        int comment = line.IndexOf('#');
                        line = (comment < 0 ? line : line.Substring(0, comment)).Trim();
                        if (line.Length == 0) continue;
                        int cut = line.IndexOfAny(WhiteSpace);
                        string key = cut < 0 ? line : line.Substring(0, cut);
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
            readonly List<Face> faces = new List<Face>();
            readonly Dictionary<string, Surface> finishes = new Dictionary<string, Surface>(StringComparer.Ordinal);
            readonly HashSet<string> libraries = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            readonly List<int> ring = new List<int>();
            Surface current = new Surface();
            int normals, coords;
            long materialBytes = 1024 * 1024;
            int checks = 16000000;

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

            public void Parse(string path)
            {
                string folder = Path.GetDirectoryName(path);
                long budget = 12 * 1024 * 1024;
                ReadFile(path, ref budget, (key, value) =>
                {
                    switch (key)
                    {
                        case "v":
                            if (points.Count == MaxVertices) throw new InvalidDataException("Too many OBJ vertices.");
                            var xyz = Parts(value);
                            if (xyz.Length < 3) throw new InvalidDataException("Expected an XYZ position.");
                            var point = new Vector3(Number(xyz[0]), Number(xyz[1]), Number(xyz[2]));
                            if (point.sqrMagnitude > 1e18f) throw new InvalidDataException("Oversized source coordinate.");
                            points.Add(point);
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
                        case "f": Polygon(Parts(value)); break;
                    }
                });
            }

            void Triangle(int a, int b, int c)
            {
                if (faces.Count >= MaxTriangles) throw new InvalidDataException("Too many OBJ triangles.");
                faces.Add(new Face { A = a, B = b, C = c, Finish = current });
            }

            // Project along the dominant component of the polygon normal.
            // Ear clipping preserves concave outlines and either OBJ winding.
            static double Turn(Vector3 a, Vector3 b, Vector3 c, int axis)
            {
                int x = (axis + 1) % 3, y = (axis + 2) % 3;
                return ((double)b[x] - a[x]) * (c[y] - a[y]) - ((double)b[y] - a[y]) * (c[x] - a[x]);
            }

            void Polygon(string[] tokens)
            {
                if (tokens.Length < 3 || tokens.Length > MaxFace)
                    throw new InvalidDataException("Expected 3 to 256 corners per face.");
                ring.Clear();
                foreach (string token in tokens)
                {
                    var fields = token.Split('/');
                    int index = Index(fields[0], points.Count);
                    if (fields.Length > 3) throw new InvalidDataException("Malformed face corner.");
                    if (fields.Length > 1 && fields[1].Length != 0) Index(fields[1], coords);
                    if (fields.Length > 2 && fields[2].Length != 0) Index(fields[2], normals);
                    if (ring.Count == 0 || !points[ring[ring.Count - 1]].Equals(points[index])) ring.Add(index);
                }
                if (ring.Count > 1 && points[ring[0]].Equals(points[ring[ring.Count - 1]])) ring.RemoveAt(ring.Count - 1);
                if (ring.Count < 3) return;
                Vector3 first = points[ring[0]], normal = Vector3.zero;
                for (int i = 2; i < ring.Count; i++)
                    normal += Vector3.Cross(points[ring[i - 1]] - first, points[ring[i]] - first);
                int axis = Mathf.Abs(normal.x) > Mathf.Abs(normal.y) ? 0 : 1;
                if (Mathf.Abs(normal.z) > Mathf.Abs(normal[axis])) axis = 2;
                if (normal[axis] == 0) return;
                int sign = Math.Sign(normal[axis]);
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
                            if (--checks < 0) throw new InvalidDataException("OBJ polygon complexity exceeded.");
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

            public void Append(Batch solid, Batch glass, float scale, Vector3 anchor, float radians)
            {
                var min = Vector3.positiveInfinity;
                var max = Vector3.negativeInfinity;
                foreach (var face in faces)
                {
                    if (face.Finish.Opacity <= 0) continue;
                    var a = points[face.A]; var b = points[face.B]; var c = points[face.C];
                    min = Vector3.Min(min, Vector3.Min(a, Vector3.Min(b, c)));
                    max = Vector3.Max(max, Vector3.Max(a, Vector3.Max(b, c)));
                }
                if (max.x < min.x) throw new InvalidDataException("OBJ has no visible faces.");
                var size = (max - min) * scale;
                if (!(size.x <= MaxExtent && size.y <= MaxExtent && size.z <= MaxExtent))
                    throw new InvalidDataException("Scaled OBJ exceeds 2000 metres.");
                var origin = new Vector3((min.x + max.x) * .5f, min.y, (min.z + max.z) * .5f);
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
}

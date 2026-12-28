using UnityEngine;

namespace ReCivil
{
    // The dust renderer draws all particle families in one transparent batch.
    // Billboard centres stay in the local frame of the streamed district.
    public static class FirePlume
    {
        public const float Duration = 23f;
        const int Smoke = 3, Flame = 4, Ember = 5;

        // Select exposed, nearly horizontal surfaces left behind by a breach.
        // Never attach the continuing burn to a free-falling panel.
        internal static Vector3 Support(Batch mesh, bool[] moving, Vector3 hit, Vector3 ground)
        {
            var root = ground;
            float best = (ground-hit).sqrMagnitude;
            for (int k = 0; k < mesh.Triangles*3; k += 3)
            {
                int ia = mesh.Index(k), ib = mesh.Index(k+1), ic = mesh.Index(k+2);
                if (moving[ia] || moving[ib] || moving[ic]) continue;
                var a = mesh.V[ia];
                var b = mesh.V[ib];
                var c = mesh.V[ic];
                var n = Vector3.Cross(b-a,c-a);
                if (Mathf.Abs(n.y)<.75f || n.y*n.y<.98f*n.sqrMagnitude) continue;
                var centre = (a+b+c)/3;
                if (centre.y > hit.y+.2f || centre.y <= ground.y) continue;
                // Interior projection for broad decks, otherwise test each edge.
                var projected = hit+Vector3.up*(Vector3.Dot(n,a-hit)/n.y);
                if (Vector3.Cross(b-a,projected-a).y*n.y>=0 &&
                    Vector3.Cross(c-b,projected-b).y*n.y>=0 &&
                    Vector3.Cross(a-c,projected-c).y*n.y>=0)
                {
                    float distance = (hit-projected).sqrMagnitude;
                    if (distance < best) { root = projected; best = distance; }
                    continue;
                }
                for (int j=0;j<3;j++)
                {
                    var edge = b-a;
                    var p = a+edge*Mathf.Clamp01(Vector3.Dot(hit-a,edge)/edge.sqrMagnitude);
                    p += Vector3.ClampMagnitude(centre-p,.48f);
                    float score = (hit-p).sqrMagnitude;
                    if (score < best) { root = p; best = score; }
                    var next = a; a = b; b = c; c = next;
                }
            }
            return root;
        }

        public static void Add(Batch puff, Vector3 impact, Vector3 ground, bool full, int quality)
        {
            int level = Mathf.Clamp(quality, 0, 2);
            // Draw one layer of entrained soot over the luminous fronts.
            for (int layer = 0; layer < 4; layer++)
            {
                int kind = layer == 3 ? Ember : layer == 1 ? Flame : Smoke;
                int count = kind == Smoke ? 5 + level * 3 : kind == Flame ? 3 + level * 2 : 5 + level * 6;
                if (layer == 2) count = count/2+1;
                int offset = layer == 2 ? 300 : 0;
                Emit(puff, impact, kind, count/2+1, offset, .55f);
                Emit(puff, ground, kind, count, (full ? 1000 : 2000)+offset, full ? 2.6f : .46f);
            }
        }

        static void Emit(Batch puff, Vector3 centre, int kind, int count, int family, float spread)
        {
            float turn = Mathf.Repeat(centre.x * .61f + centre.z * .17f, Mathf.PI * 2);
            var x = Vector3.right * .018f;
            var y = Vector3.up * .018f;
            for (int i = 0; i < count; i++)
            {
                float angle = turn + i * 2.399963f;
                float r = spread * Mathf.Sqrt((i + .25f) / count);
                Vector3 p = centre + new Vector3(Mathf.Cos(angle) * r, .015f, Mathf.Sin(angle) * r);
                puff.Seed = family + 31 * kind + i + turn * .12f;
                puff.Face(p - x - y, p + x - y, p + x + y, p - x + y, 0xffffff, kind, 1, 1);
            }
        }
    }
}

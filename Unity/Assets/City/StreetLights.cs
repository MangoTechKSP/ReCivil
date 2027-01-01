using System;
using System.Collections.Generic;
using UnityEngine;

namespace ReCivil
{
    // Placement, light falloff and replay IDs are identical on both render paths.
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

        public static Batch Preview(bool broad,int level){
            var mesh=new Batch();
            new StreetLantern(mesh,Vector3.zero,0).Build(broad,level);
            return mesh;
        }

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
            if(district.InstanceLamps)spans.InstancedCount=lights.count;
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
            if(!district.InstanceLamps)
                new StreetLantern(m,origin,yaw).Build(width>=10,0);
            district.RoadIndex.Lamp(first,district.Roads.V.Count,origin,
                Batch.P(light,ground+h-.09f),Batch.P(centre,district.G.H(centre)+.35f));
            return true;
        }
    }

    // Local +X points from the kerb over the road. The three meshes share
    // the same optical centre so changes in resolution never move the light.
    internal sealed class StreetLantern : Form
    {
        const int SteelGrey=0x505b62, Collar=0x36434b, Case=0x41494f, Trim=0x242e35;
        internal StreetLantern(Batch target,Vector3 foot,float facing) : base(target,foot,facing) {}
        internal static float Rise(bool broad)=>broad?.59f:.47f;
        internal static float Tail(bool broad)=>broad?.43f:.31f;
        internal static float HalfHead(bool broad)=>broad?.423f:.328f;
        internal static float ArmY(float t)=>t*t*(3-2*t);
        internal void Build(bool broad,int level)
        {
            bool close=level==2,far=level==0;
            float h=broad?9.2f:6.7f, x=broad?2.8f:1.9f;
            float rise=Rise(broad), joint=h-rise, finial=joint+.81f;
            float len=HalfHead(broad), reach=x-len;
            int glow=broad?0xffebc4:0xffcc89;
            // A stepped galvanised foot blends into a drawn tapered mast.
            int mast=close?16:far?4:7;
            void Round(Vector3 left,Vector3 right,Vector3 nextRight,Vector3 nextLeft){
                if(!close)return;
                int v=m.V.Count-4;
                m.Normals[v]=Rotate(left.normalized,yaw);
                m.Normals[v+1]=Rotate(right.normalized,yaw);
                m.Normals[v+2]=Rotate(nextRight.normalized,yaw);
                m.Normals[v+3]=Rotate(nextLeft.normalized,yaw);
            }
            void Post(float bottom,float top,float r,float s,int colour){
                for(int i=0;i<mast;i++){
                    float a=2*Mathf.PI*i/mast,b=2*Mathf.PI*(i+1)/mast;
                    Quad(Polar(r,bottom,b),Polar(r,bottom,a),Polar(s,top,a),Polar(s,top,b),colour);
                    if(close && top>bottom){
                        float tilt=(r-s)/(top-bottom);
                        var first=Polar(1,tilt,b);
                        var last=Polar(1,tilt,a);
                        Round(first,last,last,first);
                    }
                }
            }
            if(far)Post(-.55f,finial,.136f,.077f,SteelGrey);
            else{
                Post(-.55f,2.62f,.157f,.136f,SteelGrey);
                Post(2.62f,2.76f,.136f,.105f,SteelGrey);
                Post(2.76f,finial,.105f,.073f,SteelGrey);
                Post(joint-.09f,joint+.09f,.125f,.125f,Collar);
                Post(joint-.09f,joint-.09f,.084f,.125f,Collar);
                Post(joint+.09f,joint+.09f,.125f,.084f,Collar);
                Post(finial,finial,.073f,.098f,Collar);
                Post(finial,finial+.04f,.098f,.098f,Collar);
                for(int j=0;j<mast;j++)
                    m.Tri(World(V(0,finial+.055f,0)),World(Polar(.098f,finial+.04f,2*Mathf.PI*(j+1)/mast)),
                          World(Polar(.098f,finial+.04f,2*Mathf.PI*j/mast)),SteelGrey);
            }
            if(close){
                Post(-.04f,.056f,.232f,.232f,Collar);
                Post(.056f,.099f,.232f,.174f,SteelGrey);
                Post(.099f,.36f,.174f,.158f,SteelGrey);
                Post(2.59f,2.634f,.14f,.14f,Collar);
                // Access hatch and two captive fasteners face the pavement.
                for(int i=-2;i<2;i++){
                    float a=Mathf.PI+i*.26f,b=a+.26f;
                    Quad(Polar(.162f,.74f,b),Polar(.162f,.74f,a),Polar(.159f,1.26f,a),Polar(.159f,1.26f,b),Collar);
                }
                for(int i=0;i<2;i++){
                    float y=.773f+.45f*i;
                    Beam(V(-.157f,y,0),V(-.175f,y,0),.013f,SteelGrey,0,6);
                    float band=joint-.104f+.19f*i;
                    Post(band,band+.023f,.127f,.127f,SteelGrey);
                }
                for(int i=0;i<6;i++){
                    var p=Polar(.201f,.056f,Mathf.PI*i/3);
                    Beam(p,p+Vector3.up*.032f,.016f,Dark,0,6);
                }
                for(int i=-1;i<=1;i+=2){
                    Beam(V(0,joint,.12f*i),V(0,joint,.14f*i),.045f,Trim,0,12);
                    Beam(V(0,joint,.14f*i),V(0,joint,.16f*i),.032f,SteelGrey,0,6);
                    for(int k=0;k<6;k++){
                        var p=V(0,joint,.16f*i);
                        Vector3 Bolt(int k0)=>p+V(.032f*Mathf.Cos(k0*Mathf.PI/3),.032f*Mathf.Sin(k0*Mathf.PI/3),0);
                        m.Tri(World(p),World(Bolt(k)),World(Bolt(k+i)),SteelGrey);
                    }
                }
            }
            // Transport the tube section along the tangent. The collars and
            // tail are straight, with horizontal tangents at both shoulders.
            int steps=close?22:far?4:8,sides=close?10:far?3:5;
            float start=reach*.083f;
            Vector3 Ring(int i,int j,bool normal=false){
                float t=i<=0?0:i/(float)steps;
                float slope=rise*6*t*(1-t)/(reach-start);
                float a=j*(2*Mathf.PI/sides);
                float r=(far?.049f:.042f)-t*.006f;
                float y=r*Mathf.Cos(a)/Mathf.Sqrt(1+slope*slope);
                var offset=V(-y*slope,y,r*Mathf.Sin(a));
                return normal?offset:V(i<0?-Tail(broad):start+(reach-start)*t,joint+rise*ArmY(t),0)+offset;
            }
            for(int i=-1;i<steps;i++)for(int j=0;j<sides;j++){
                Quad(Ring(i,j),Ring(i,j+1),Ring(i+1,j+1),Ring(i+1,j),SteelGrey);
                if(close)Round(Ring(i,j,true),Ring(i,j+1,true),Ring(i+1,j+1,true),Ring(i+1,j,true));
            }
            if(close){
                float tail=-Tail(broad);
                Beam(V(tail-.01f,joint,0),V(tail+.052f,joint,0),.048f,Trim,0,10);
                Beam(V(reach-.088f,h,0),V(reach+.042f,h,0),.055f,Collar,0,10);
                for(int i=0;i<10;i++)
                    m.Tri(World(V(tail-.01f,joint,0)),World(Ring(-1,i+1)),World(Ring(-1,i)),Trim);
            }
            // Cast driver hump at the heel, flat optical tray, rolled nose.
            // Each section is a bevelled octagon in the YZ plane.
            float width=broad?.159f:.133f;
            if(far){
                Quad(V(x-len,h+.058f,0),V(x+len,h+.029f,0),V(x+len,h-.074f,0),V(x-len,h-.093f,0),Case);
                Quad(V(x-len,h,-width),V(x+len,h,-width),V(x+len,h,width),V(x-len,h,width),Case);
                Quad(V(x-len,h-.095f,-width),V(x+len,h-.095f,-width),V(x+len,h-.095f,width),V(x-len,h-.095f,width),glow,5);
                return;
            }
            Vector3 Section(float u,float w,float top,float low,int i){
                int k=i&7;
                float y=k==0 || k==7?top:k==1 || k==6?top-.026f:k==2 || k==5?low+.019f:low;
                float z=w*width*((k==0 || k==3 || k==4 || k==7)?.75f:1);
                return V(x+len*u,h+y,k<4?z:-z);
            }
            float a0=-1.025f,w0=.38f,t0=.058f,b0=-.066f;
            void Slice(float a,float w,float top,float bottom){
                for(int i=0;i<8;i++)
                    Quad(Section(a0,w0,t0,b0,i),Section(a0,w0,t0,b0,i+1),Section(a,w,top,bottom,i+1),
                        Section(a,w,top,bottom,i),i==3?Trim:Case);
                a0=a;w0=w;t0=top;b0=bottom;
            }
            void CloseEnd(){
                for(int i=0;i<8;i++)
                    m.Tri(World(V(x+len*a0,h+(t0+b0)*.5f,0)),World(Section(a0,w0,t0,b0,a0<0?i+1:i)),
                        World(Section(a0,w0,t0,b0,a0<0?i:i+1)),Case);
            }
            CloseEnd();
            Slice(-.83f,.78f,.104f,-.10f);
            if(close)Slice(-.63f,.84f,.109f,-.105f);
            Slice(-.32f,.97f,.047f,-.106f);
            Slice(.78f,1,.04f,-.106f);
            if(close)Slice(.96f,.84f,.043f,-.076f);
            Slice(1.02f,.57f,.04f,-.037f);
            CloseEnd();
            int banks=close?3:1;
            for(int i=0;i<banks;i++){
                float a=x+len*(-.31f+1.08f*i/banks),b=a+len*1.08f/banks-.009f,z=width*.72f;
                Quad(V(a,h-.108f,-z),V(b,h-.108f,-z),V(b,h-.126f,0),V(a,h-.126f,0),glow,5);
                Quad(V(a,h-.126f,0),V(b,h-.126f,0),V(b,h-.108f,z),V(a,h-.108f,z),glow,5);
            }
            if(close){
                for(int i=0;i<9;i++){
                    float a=x+len*(-.21f+.108f*i);
                    Beam(V(a,h+.042f,-width*.66f),V(a,h+.042f,width*.66f),.009f,Collar,0,4);
                }
            }
        }
    }
}

using UnityEngine;

namespace ReCivil
{
    // The local X axis runs along the model, positive yaw from east towards north.
    internal sealed class HelsinkiSite : Mark
    {
        internal readonly Vector2 Size;
        internal HelsinkiSite(string id,string name,double lat,double lon,float halfWidth,float halfDepth,float height,float degrees=0)
            :base(id,name,lat,lon,Mathf.Sqrt(halfWidth*halfWidth+halfDepth*halfDepth),height,degrees){
            Size=new Vector2(halfWidth,halfDepth);
        }

        // The pier and pool models include their own piles or edges below the waterline.
        internal bool Waterline=>Id=="HELAllas" || Id=="HELSeurasaari" || Id=="HELKingsGate";
        internal float Ground(Grid g,Vector2 p){
            if(Waterline)return 0;
            if(Id=="HELLoyly")return Mathf.Clamp(g.H(p),1,2);
            // Survey both ends of the stone stair from the same point. The
            // raised cathedral terrace is already part of the model.
            if(Id=="HELCathedral" || Id=="HELSenate")return g.H(g.Local(60.1695118,24.9522713));
            return g.H(p);
        }

        RoadFloor Plan(Vector2 origin,Vector2[] plan,int[] faces){
            float c=Mathf.Cos(Angle),s=Mathf.Sin(Angle);
            for(int i=0;i<plan.Length;i++){
                var v=plan[i];
                plan[i]=new Vector2(c*v.x-s*v.y,s*v.x+c*v.y);
            }
            return new RoadFloor(origin,plan,faces);
        }
        static readonly int[] Quad={0,1,2,0,2,3};
        RoadFloor Rect(Vector2 p,float left,float right,float south,float north){
            return Plan(p,new[]{new Vector2(left,south),new Vector2(right,south),
                new Vector2(right,north),new Vector2(left,north)},Quad);
        }

        // Only the pedestrian bridge records at the same mapped crossing
        // should yield to the timber decks. Roads and tunnels keep their grade.
        internal RoadFloor Footbridge(Vector2 p){
            switch(Id){
                case "HELSeurasaari":return Rect(p,2,10,-79,134);
                case "HELAlppi":return Rect(p,-36,-15,9,17);
                case "HELKingsGate":return Rect(p,-3,3,-4,3);
                default:return null;
            }
        }

        // Keep the harbour service lanes alongside the stands, and the public
        // streets through park boundaries. The plazas include their own paths.
        internal RoadFloor Frontage(Vector2 p,out bool pathsOnly){
            pathsOnly=false;
            switch(Id){
                case "HELMarket":case "HELSenate":case "HELSeurasaari":
                case "HELAlppi":case "HELEsplanadi":case "HELSibelius":
                case "HELKaivopuisto":case "HELKaisaniemi":case "HELHesperia":
                    pathsOnly=true;
                    break;
                // The western wall follows the tramway at Mannerheimintie.
                case "HELStockmann":
                    return Plan(p,new[]{new Vector2(-44.83f,30.95f),new Vector2(-14.72f,51.12f),
                        new Vector2(.8f,55),new Vector2(44.85f,55),new Vector2(44.85f,-54.98f),
                        new Vector2(12.22f,-54.98f)},new[]{0,1,2,0,2,3,0,3,4,0,4,5});
                // Protect the concourse and the platform shed independently
                // of the service lane skirting the north-east corner.
                case "HELStation":
                    return Plan(p,new[]{new Vector2(-56,-118),new Vector2(56,-118),new Vector2(56,14),
                        new Vector2(36,14),new Vector2(36,118),new Vector2(-36,118),
                        new Vector2(-36,14),new Vector2(-56,14)},new[]{0,1,2,0,2,7,3,4,5,3,5,6});
                case "HELCathedral":return Rect(p,-63,63,-57,42.5f);
                case "HELOlympia":return Rect(p,-43,43,-30,18);
                case "HELAllas":return Rect(p,-44,44,-44,25);
                case "HELMusic":return Rect(p,-40,39,-42,34);
                case "HELKamppi":return Rect(p,-12,12,-8,8);
                case "HELUspenski":return Rect(p,-19,19,-19,19);
                case "HELKallio":return Rect(p,-14,14,-28,28);
                case "HELStadium":return Rect(p,-78,78,-100,116);
            }
            float x=Size.x-1.5f,z=Size.y-1.5f;
            return Rect(p,-x,x,-z,z);
        }
    }

    // Ground lighting is computed only when making the two versions of a mesh.
    // A source belongs to one deck. It never leaks through a wall into another lot.
    sealed class HelsinkiPaving : Form
    {
        readonly float spacing;
        readonly System.Collections.Generic.List<Vector3> lights=new System.Collections.Generic.List<Vector3>(16);
        readonly System.Collections.Generic.List<Vector2Int> spans=new System.Collections.Generic.List<Vector2Int>();

        internal HelsinkiPaving(Batch mesh,Vector3 at,float angle,bool near):base(mesh,at,angle){
            spacing=near?2.25f:5.5f;
        }

        internal void Light(Vector3 point,float level=1){
            var p=World(point);
            lights.Add(new Vector3(p.x,level,p.z));
        }

        internal void Deck(float w,float d,float low,float high,int colour,int style,float x=0,float z=0){
            var rim=Rect(w,d,high,x,z);
            Loft(Rect(w,d,low,x,z),rim,colour,style,false);
            Surface(rim[0],rim[1],rim[2],rim[3],colour);
        }

        internal void Surface(Vector3 a,Vector3 b,Vector3 c,Vector3 d,int colour){
            int start=m.V.Count;
            int along=Mathf.Max(1,Mathf.CeilToInt(Mathf.Max((b-a).magnitude,(c-d).magnitude)/spacing));
            int across=Mathf.Max(1,Mathf.CeilToInt(Mathf.Max((d-a).magnitude,(c-b).magnitude)/spacing));
            for(int i=0;i<along;i++){
                float t=i/(float)along,u=(i+1)/(float)along;
                var a0=Vector3.Lerp(a,b,t);var a1=Vector3.Lerp(a,b,u);
                var b0=Vector3.Lerp(d,c,t);var b1=Vector3.Lerp(d,c,u);
                var l=a0;var r=a1;
                for(int j=1;j<=across;j++){
                    var v=Vector3.Lerp(a0,b0,j/(float)across);
                    var w=Vector3.Lerp(a1,b1,j/(float)across);
                    Quad(l,r,w,v,colour,31);
                    l=v;r=w;
                }
            }
            spans.Add(new Vector2Int(start,m.V.Count));
        }

        internal void Bake(){
            foreach(var span in spans)for(int i=span.x;i<span.y;i++){
                var p=m.V[i];
                float sum=0;
                foreach(var source in lights){
                    float x=p.x-source.x,z=p.z-source.z;
                    float d=x*x+z*z;
                    if(d>=169)continue;
                    float edge=1-d*(1f/169);
                    sum+=source.y*edge*edge/(1+.073f*d);
                }
                m.SetLamp(i,(byte)Mathf.Clamp(Mathf.RoundToInt(165*sum/(1+.25f*sum)),0,180));
            }
        }
    }

    public sealed partial class Batch
    {
        // Bake the wash into the existing dimmable limestone circuit once at
        // model construction. No scene lights, material clones or frame work.
        // The material choice is constant across a face. Only gain varies.
        internal void HelsinkiLighting(string id,Vector3 anchor,float angle,int start){
            switch(id){
                case "HELCathedral":case "HELSenate":case "HELStation":
                case "HELUspenski":case "HELKallio":case "HELStJohn":
                case "HELUniversity":case "HELGovernment":case "HELLibrary":
                case "HELMarket":
                    break;
                default:return;
            }
            float c=Mathf.Cos(angle),s=Mathf.Sin(angle);
            for(int i=start;i<V.Count;i++){
                int k=Surface(i);
                if(k!=0 && (k<34 || k>43))continue;
                var p=V[i]-anchor;
                var n=Normals[i];
                int rgb=Tint(i);
                float h=p.y,gain;
                switch(id){
                    case "HELCathedral":
                        if(rgb==0xedece4 || rgb==0xd6d6d1){
                            // White neoclassical porticos and the lanterns.
                            // Side chapels have their own smaller luminaires.
                            float main=Mathf.Abs(p.x)>48?.52f:1;
                            float lamp=.62f+.33f*Mathf.Clamp01((h-9)*.113f);
                            float face=.18f+.82f*Mathf.Clamp01(.65f-.54f*n.z+.23f*n.x);
                            gain=lamp*face*main*(rgb==0xedece4?243:169);
                        }else if(rgb==0x547c72)
                            gain=27+Mathf.Clamp01((h-30)*.09f)*(41+38*Mathf.Max(0,-n.z));
                        else if(rgb==0xdaa849)gain=152;
                        else if(rgb==0xc1b38d)gain=176;
                        else if(rgb==0x767f7c)gain=99;
                        else if(rgb==0xa39690){
                            // At a low viewing angle the projected tread can be
                            // much narrower than a pixel. Keep the silhouette
                            // and soften the contrast between successive faces.
                            var average=new Vector3(s*.413f,.911f,-c*.413f);
                            Normals[i]=Vector3.Lerp(n,average,.79f).normalized;
                            float x=Mathf.Abs(p.x*c+p.z*s);
                            gain=27+Mathf.Max(0,1-x*.035f)*(18+5.3f*h);
                        }
                        else if(rgb==0x95877f || rgb==0x978e87)gain=12+1.9f*Mathf.Clamp(h,0,9);
                        else continue;
                        break;
                    case "HELSenate":
                        if(rgb==0x40594d)gain=(81+147*Mathf.Clamp01(h*.16f))*(.76f-.24f*n.z);
                        else if(rgb==0x985e4c || rgb==0xaa7059)gain=65;
                        else if(rgb==0xaaa097 || rgb==0xa39d97 || rgb==0x948780){
                            // Six three-head lamps at the perimeter and four at
                            // the statue. Fade across individual paving stones.
                            float x=Mathf.Abs(c*p.x+s*p.z),z=Mathf.Abs(c*p.z-s*p.x);
                            float dx=63-x,dz=Mathf.Min(z,Mathf.Abs(33-z));
                            float sx=x-6.09f,sz=z-6.09f;
                            float edge=1/(1+.046f*(dx*dx+dz*dz));
                            float centre=1/(1+.065f*(sx*sx+sz*sz));
                            gain=7+edge*141+centre*136;
                        }else continue;
                        break;
                    case "HELMarket":
                        if(rgb==0xeaba57 || rgb==0xb68742)gain=162;
                        else if(rgb==0x956e60 || rgb==0xb49080 || rgb==0xa57d6a)
                            gain=(.78f+.22f*n.x)*(56+94*Mathf.Clamp01(h*.123f));
                        else continue;
                        break;
                    case "HELStation":
                        if(rgb==0xece1c3)gain=235;
                        else if(rgb==0x538272)gain=72;
                        else if(rgb==0xaa7969 || rgb==0xc38e7c || rgb==0xb48877)
                            gain=40+Mathf.Clamp01((h-12)*.045f)*107;
                        else if(rgb==0x996f63 || rgb==0xa66e54 || rgb==0xb68a7b)
                            gain=23+Mathf.Max(0,-n.z)*Mathf.Clamp01((-p.z-60)/32)*87;
                        else continue;
                        break;
                    case "HELUspenski":case "HELStJohn":
                        if(rgb==0xdaa849)gain=184;
                        else if(rgb==0x51796e || rgb==0x47796e)gain=33;
                        else if(rgb==0x9c4e3e || rgb==0xbe7258 || rgb==0xc77453 || rgb==0x9c493b)
                            gain=(.68f+.32f*n.x)*(75+137*Mathf.Clamp01((h-3)*.057f));
                        else continue;
                        break;
                    case "HELKallio":
                        if(rgb!=0xa8a198 && rgb!=0x857f78 && rgb!=0xbab4ab)continue;
                        gain=(.79f-.21f*n.z)*(42+110*Mathf.Clamp01((h-10)*.04f));
                        break;
                    default:
                        if(rgb!=0xf2ead8 && rgb!=0xe6dfcd && rgb!=0xcfc3ac)continue;
                        gain=(rgb==0xe6dfcd?98:56)*(.4f+.6f*Mathf.Clamp01((h-1)*.16f));
                        break;
                }
                var v=paramsUV[i];
                v.x=31;paramsUV[i]=v;
                bool riser=id=="HELCathedral" && rgb==0xa39690;
                float exposure=riser?(n.y>.55f?.76f:1.23f):n.y>.55f?.54f:n.y<-.55f?.22f:1;
                SetLamp(i,(byte)Mathf.Clamp(Mathf.RoundToInt(gain*exposure),0,255));
            }
        }
    }
}

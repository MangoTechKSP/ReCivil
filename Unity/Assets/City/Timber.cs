using UnityEngine;

namespace ReCivil {
    // No per-tree colliders. Test a moving part's swept bounds against the
    // trunk and canopy separately, so a wing can catch a low branch.
    public struct Timber {
        public float Time,Duration,Angle;
        Vector3 pivot,axis,drift;
        public static bool Contact(Canopy.Tree tree,Vector3 from,Vector3 to,Vector3 extents){
            float scale=tree.Local.m11;
            var root=tree.Centre-Vector3.up*(scale*6);
            // A lower, wider scaffold catches a different sweep than a narrow
            // spire. Keep the analytic trunk and crown, without extra colliders.
            float centre=8,radius=3.45f,rise=3.56f,wood=.35f;
            switch(tree.Variety){
                case 1:centre=8.82f;radius=2.65f;rise=4.7f;wood=.23f;break; // birch
                case 2:centre=7.2f;radius=1.31f;rise=6.62f;break; // cypress
                case 3:centre=6.05f;radius=5.25f;rise=1.48f;break; // acacia
                case 4:centre=6.31f;radius=4.16f;rise=3.67f;break; // willow
                case 5:centre=10.06f;radius=3.48f;rise=3.05f;break; // gum
                case 6:centre=6.38f;radius=4.05f;rise=3.29f;break; // maple
                case 7:centre=8.02f;radius=2.51f;rise=5.64f;break; // cedar
                case 8:centre=6.78f;radius=3.44f;rise=2.59f;break; // mangrove
                case 9:centre=8.58f;radius=4.45f;rise=4.22f;wood=.44f;break; // sycamore
                case 10:centre=7.12f;radius=5.25f;rise=2.47f;break; // jacaranda
                case 11:centre=11.4f;radius=5.37f;rise=2.58f;wood=.48f;break; // kapok
                default:
                    if(tree.Type==1){radius=2.05f;rise=4.9f;}
                    else if(tree.Type==2){centre=9;radius=3.55f;rise=1.4f;}
                    break;
            }
            float top=tree.Type==1?12:centre;
            Vector3 half=extents+new Vector3(wood,top*.5f,wood)*scale;
            var mid=root+Vector3.up*(scale*top*.5f);
            if(Swept(from-mid,to-mid,half))return true;
            var r=new Vector3(radius,rise,radius)*scale+extents;
            var c=root+Vector3.up*(scale*centre);
            var a=from-c;var v=to-from;
            a=new Vector3(a.x/r.x,a.y/r.y,a.z/r.z);
            v=new Vector3(v.x/r.x,v.y/r.y,v.z/r.z);
            return (a+v*Mathf.Clamp01(-Vector3.Dot(a,v)/Mathf.Max(.00001f,v.sqrMagnitude))).sqrMagnitude<=1;
        }
        static bool Swept(Vector3 a,Vector3 b,Vector3 r){
            float lo=0,hi=1;
            for(int i=0;i<3;i++){
                float d=b[i]-a[i];
                if(Mathf.Abs(d)<.00001f){if(Mathf.Abs(a[i])>r[i])return false;continue;}
                float u=(-r[i]-a[i])/d,v=(r[i]-a[i])/d;
                lo=Mathf.Max(lo,Mathf.Min(u,v));hi=Mathf.Min(hi,Mathf.Max(u,v));
                if(hi<lo)return false;
            }
            return true;
        }
        public static Timber Snap(Canopy.Tree tree,float time,Vector3 velocity,float slope){
            var dir=Vector3.ProjectOnPlane(velocity,Vector3.up);
            if(dir.sqrMagnitude<.0001f)dir=tree.Local.MultiplyVector(Vector3.forward);
            dir.Normalize();
            float scale=tree.Local.m11;
            return new Timber{Time=time,Duration=Mathf.Clamp(1.15f*Mathf.Sqrt(scale),.62f,1.9f),
                pivot=tree.Local.MultiplyPoint3x4(Vector3.up*.79f),axis=Vector3.Cross(Vector3.up,dir),
                Angle=Mathf.Clamp((tree.Type==1?79:74)-slope,43,103),drift=dir*(.45f*scale)};
        }
        public Matrix4x4 Pose(Matrix4x4 upright,float time){
            float t=Mathf.Max(0,(time-Time)/Duration);
            float x=Mathf.Min(1,t),bounce=t>1 && t<1.58f?.058f*Mathf.Sin((t-1)*5.416f):0;
            float angle=Angle*(.27f*x+.73f*x*x-bounce);
            var turn=Quaternion.AngleAxis(angle,axis);
            return Matrix4x4.TRS(pivot-turn*pivot+drift*x,turn,Vector3.one)*upright;
        }
        public static Batch Model(int id){
            var b=new Batch();
            if(id==3){
                for(int i=0;i<8;i++){
                    float a=i*Mathf.PI*.25f,d=a+Mathf.PI*.25f;
                    var v=new Vector3(Mathf.Cos(a),0,Mathf.Sin(a));
                    var w=new Vector3(Mathf.Cos(d),0,Mathf.Sin(d));
                    var p=v*.31f+Vector3.up*(.82f+.13f*Mathf.Sin(i*2.35619449f));
                    var q=w*.31f+Vector3.up*(.82f+.13f*Mathf.Sin((i+1)*2.35619449f));
                    b.Face(v*.404f-Vector3.up*.33f,p,q,w*.404f-Vector3.up*.33f,0x74533b,10);
                    b.Tri(q,p,Vector3.up*.72f,0xcdab78);
                }
            }else{
                new Foliage(b).Model(id);
                for(int i=0;i<b.V.Count;i++){
                    var p=b.V[i];
                    if(p.y<.8f){p.y=.8f;b.V[i]=p;}
                }
            }
            return b;
        }
    }
}

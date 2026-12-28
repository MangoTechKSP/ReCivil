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
            float top=tree.Type==1?12:tree.Type==2?9:8;
            Vector3 half=extents+new Vector3(.35f,top*.5f,.35f)*scale;
            var mid=root+Vector3.up*(scale*top*.5f);
            if(Swept(from-mid,to-mid,half))return true;
            Vector3 r=tree.Type==1?new Vector3(2.05f,4.9f,2.05f):tree.Type==2?
                new Vector3(3.55f,1.4f,3.55f):new Vector3(3.45f,3.56f,3.45f);
            r=r*scale+extents;
            var c=root+Vector3.up*(scale*(tree.Type==2?9:8));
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

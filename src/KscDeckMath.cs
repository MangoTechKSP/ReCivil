using System;
using UnityEngine;

namespace ReCivil
{
    // All horizontal measurements in the local tangent plane at the active
    // KSC. A probe reports vertical displacement relative to the spawn, in m.
    internal static class KscDeckMath
    {
        internal delegate bool Probe(Vector2 offset,out double height);

        internal const float Lift=3;

        // Work from the original local datum, never from the last raised height.
        internal static float Raised(float original,float units)=>original+Lift/units;

        // The three stock levels have a ~25 m deep embankment. Leave the
        // irregular dirt surface, paint and upper shoulders rigid. Stretch
        // only the lower slope, including the shared collision mesh.
        internal static bool ExtendBase(Vector3[] vertices,Bounds bounds,float units){
            if(!(units>0 && bounds.size.y*units>18 && bounds.size.y*units<35 &&
                bounds.size.x>120 && bounds.size.z>300))return false;
            float bottom=bounds.min.y,shoulder=bounds.max.y-5.5f/units;
            bool changed=false;
            for(int i=0;i<vertices.Length;i++){
                float depth=shoulder-vertices[i].y;
                if(!(depth>0))continue;
                vertices[i].y-=Lift/units*Math.Min(1,depth/(shoulder-bottom));
                changed=true;
            }
            return changed;
        }

        // The first level's uneven dirt can break a flat ray transect. The
        // one-piece stock collider still contains the entire running surface.
        internal static bool Crown(Vector3[] vertices,float top,out Bounds crown){
            var lo=new Vector3(float.MaxValue,float.MaxValue,float.MaxValue);
            var hi=new Vector3(float.MinValue,float.MinValue,float.MinValue);
            foreach(var p in vertices){
                if(p.y<top-.65f)continue;
                lo=Vector3.Min(lo,p);hi=Vector3.Max(hi,p);
            }
            crown=new Bounds((hi+lo)*.5f,hi-lo);
            return crown.size.z>=2200 && crown.size.z<=2800 && crown.size.x>=60 && crown.size.x<=82;
        }

        internal struct Deck
        {
            internal Vector2 Centre,Along;
            internal float HalfLength,HalfWidth;
            internal double Plane;
            internal bool Valid=>HalfLength>0 && HalfWidth>0 && Plane>0;
            internal Grid.Clearance Local(Vector2 offset) {
                var mid=Centre+offset;
                return new Grid.Clearance(mid-Along*HalfLength,mid+Along*HalfLength,2*HalfWidth);
            }
            // Called from worker jobs too. No Unity object access or allocation.
            internal double Limit(double east,double north,double cosine,double radius){
                if(!Valid)return radius;
                double x=east-Centre.x,y=north-Centre.y;
                double a=HalfLength-Math.Abs(x*Along.x+y*Along.y);
                double b=HalfWidth-Math.Abs(x*Along.y-y*Along.x);
                double edge=Math.Min(a,b);
                if(!(edge>0))return radius;
                double cut=radius-(Plane-.72)/cosine;
                // Leave a gross disagreement untouched. It may be a bad venue,
                // stale datum or unresolved archive tile. Never raise terrain.
                if(!(cut>0 && cut<6.0))return radius;
                double fade=Math.Min(1,edge/2.0);
                return radius-cut*(fade*fade*(3-2*fade));
            }
        }

        internal sealed class Survey
        {
            internal readonly Deck Runway,Pad;
            internal readonly Vector3d Up,East,North;
            internal readonly double Radius;
            internal Survey(Deck runway,Deck pad,Vector3d up,Vector3d east,Vector3d north,double radius){
                Runway=runway;Pad=pad;Up=up;East=east;North=north;Radius=radius;
            }
            internal bool Footprints(Vector3d reference,out Grid.Clearance runway,out Grid.Clearance pad){
                runway=pad=default;
                var delta=(Up-reference)*Radius;
                if(!Runway.Valid || !Pad.Valid || !(delta.sqrMagnitude<64))return false;
                var offset=new Vector2((float)Dot(delta,East),(float)Dot(delta,North));
                runway=Runway.Local(offset);pad=Pad.Local(offset);return true;
            }
            internal double Limit(Vector3d dir,double radius){
                double cos=Dot(dir,Up);
                if(!(cos>.99999960 && cos<=1.0000001))return radius;
                // Evaluate on the tangent deck. Earth drops ~0.49 m over 2.5 km.
                double e=Dot(dir,East),n=Dot(dir,North);
                double f=Runway.Plane/cos;
                double h=Runway.Limit(f*e,f*n,cos,radius);
                f=Pad.Plane/cos;
                return Pad.Limit(f*e,f*n,cos,h);
            }
        }

        internal static double Dot(Vector3d a,Vector3d b)=>a.x*b.x+a.y*b.y+a.z*b.z;
        static Vector2 Across(Vector2 a)=>new Vector2(-a.y,a.x);
        static bool Supported(Probe probe,Vector2 p,double refY){
            return probe(p,out double y) && Math.Abs(y-refY)<.46;
        }

        // Follow a connected strip, stopping at the first unsupported station.
        // The final bisection returns the last confirmed point on solid pavement.
        static float Edge(Probe probe,Vector2 start,Vector2 step,float stride,float limit,double y){
            if(!Supported(probe,start,y))return 0;
            float lo=0;
            for(float hi=stride;hi<=limit+stride;hi+=stride){
                if(Supported(probe,start+step*hi,y)){lo=hi;continue;}
                for(int i=0;i<9;i++){
                    float mid=.5f*(lo+hi);
                    if(Supported(probe,start+step*mid,y))lo=mid;else hi=mid;
                }
                return lo;
            }
            return limit+stride;
        }

        internal static Deck Runway(Probe probe,Vector2 origin,Vector2 heading,double spawnPlane){
            if(!probe(Vector2.zero,out double y) || !(y>=-30 && y<=1.2))return default;
            if(!(heading.sqrMagnitude>.98f && heading.sqrMagnitude<1.02f))return default;
            heading.Normalize();
            var side=Across(heading);
            // SPH spawns may face along either local horizontal axis. A runway
            // must have a long, continuous surface along exactly one of them.
            bool forward=Supported(probe,heading*430,y)||Supported(probe,-heading*430,y);
            bool right=Supported(probe,side*430,y)||Supported(probe,-side*430,y);
            if(right==forward)return default;
            if(right){heading=side;side=Across(heading);}
            float back=Edge(probe,Vector2.zero,-heading,32,3300,y);
            float front=Edge(probe,Vector2.zero,heading,32,3300,y);
            float span=front+back;
            if(!(span>=1300 && span<=3150))return default;
            float centre=(front-back)*.5f;
            float minWidth=float.MaxValue,maxWidth=0,minMid=float.MaxValue,maxMid=float.MinValue;
            double lowest=y;
            for(int k=-2;k<=2;k++){
                var p=heading*(centre+span*.197f*k);
                float a=Edge(probe,p,-side,4,130,y),b=Edge(probe,p,side,4,130,y);
                if(!(a>5 && b>5 && a<130 && b<130))return default;
                float width=a+b,mid=(b-a)*.5f;
                minWidth=Math.Min(minWidth,width);maxWidth=Math.Max(maxWidth,width);
                minMid=Math.Min(minMid,mid);maxMid=Math.Max(maxMid,mid);
                if(!probe(p,out double h) || !(Math.Abs(h-y)<.46))return default;
                lowest=Math.Min(lowest,h);
            }
            if(!(minWidth>=19 && maxWidth<=185 && minWidth>=.84f*maxWidth && maxMid-minMid<3))return default;
            return new Deck{Along=heading,Centre=origin+heading*centre+side*((minMid+maxMid)*.5f),
                HalfLength=.5f*span,HalfWidth=.5f*(minWidth-(maxMid-minMid)),Plane=spawnPlane+lowest};
        }

        internal static Deck Pad(Probe probe,Vector2 origin,Vector2 heading,double spawnPlane){
            if(!(heading.sqrMagnitude>.98f && heading.sqrMagnitude<1.02f))return default;
            heading.Normalize();
            var side=Across(heading);
            // A pad may have an open flame trench on its centreline. Start on
            // the hard standing around it and require all four sides to agree.
            var samples=new double[8];int count=0;
            for(int i=-1;i<=1;i++)for(int j=-1;j<=1;j++){
                if(i==0 && j==0)continue;
                if(probe((heading*i+side*j)*8,out double h) && h>=-30 && h<=1.2)samples[count++]=h;
            }
            if(count<6)return default;
            Array.Sort(samples,0,count);
            double y=samples[count/2],lowest=y;int good=0;
            for(int i=0;i<count;i++)if(Math.Abs(samples[i]-y)<.42){
                lowest=Math.Min(lowest,samples[i]);good++;
            }
            if(good<6)return default;
            var extent=new float[4];
            for(int k=0;k<4;k++){
                var u=k==0?heading:k==1?-heading:k==2?side:-side;
                var v=Across(u);float lo=float.MaxValue,hi=0;
                for(int j=-1;j<=1;j+=2){
                    var start=u*8+v*(8*j);
                    if(!Supported(probe,start,y))return default;
                    float e=8+Edge(probe,start,u,2,118,y);
                    lo=Math.Min(lo,e);hi=Math.Max(hi,e);
                }
                if(!(lo>=10 && hi<120 && hi-lo<Math.Max(8,lo*.3f)))return default;
                extent[k]=lo;
            }
            float length=extent[0]+extent[1],width=extent[2]+extent[3];
            if(!(length<185 && width<185 && length<2.6f*width && width<2.6f*length))return default;
            var mid=heading*((extent[0]-extent[1])*.5f)+side*((extent[2]-extent[3])*.5f);
            // Inscribe a supported rectangle when the shoulders are chamfered.
            for(int cut=0;cut<4;cut++){
                float w=.5f*width-cut*2,l=.5f*length-cut*2;
                if(w<10 || l<10)return default;
                bool ok=true;
                for(int i=-1;i<=1;i+=2)for(int j=-1;j<=1;j+=2)
                    ok&=Supported(probe,mid+heading*((l-.35f)*i)+side*((w-.35f)*j),y);
                if(ok)return new Deck{Along=heading,Centre=origin+mid,HalfLength=l,HalfWidth=w,Plane=spawnPlane+lowest};
            }
            return default;
        }
    }
}

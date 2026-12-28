using UnityEngine;

namespace ReCivil {
    public sealed partial class Landmark {
        bool BuildUSReview(SurveyMark b){
            switch(b.Id){
                case "OSM330879260":NorthRiverside(b);break;
                case "OSM230613007":ChicagoChase(b);break;
                case "OSM64388609":ChicagoAon(b);break;
                case "OSM1021580375":HudsonSpiral(b);break;
                default:return false;
            }
            return true;
        }

        // Use the surveyed roof triangles at the notches in the Chicago plans.
        void USRoof(SurveyMark b,float height,int tint){
            Vector3 At(int i)=>World(Batch.P(b.Plan[b.Cap[i]],height));
            for(int i=0;i<b.Cap.Length;i+=3)m.Tri(At(i),At(i+1),At(i+2),tint);
        }

        void NorthRiverside(SurveyMark b){
            // Preserve the north-south spine and squeeze only the east-west
            // dimension. Every cross section follows the skew of the tracks.
            const int silver=0xb0c1c9,shadow=0x334e60;
            const float lobby=7.2f,transfer=34.4f;
            float h=b.Height;
            Vector3 Spine(Vector3 p)=>V(-.025f*p.z,0,p.z);
            Vector3 Foot(Vector3 p)=>Vector3.Lerp(Spine(p),p,.30f);
            for(int i=0;i<b.Plan.Length;i++){
                var a=Batch.P(b.Plan[i],0);var c=Batch.P(b.Plan[(i+1)%b.Plan.Length],0);
                var u=Foot(a);var v=Foot(c);
                var normal=Vector3.Cross(c-a,Vector3.up).normalized;
                var up=Vector3.up;
                Quad(u-up*4,v-up*4,v+up*lobby,u+up*lobby,shadow,9);
                Quad(u+up*lobby,v+up*lobby,c+up*transfer,a+up*transfer,0x54748a,4,lobby);
                Quad(a+up*transfer,c+up*transfer,c+up*(h-5.2f),a+up*(h-5.2f),0x6c93a9,3,transfer);
                Quad(a+up*(h-5.2f),c+up*(h-5.2f),c+up*(h-.58f),a+up*(h-.58f),0x506b7c,16);
                Quad(a+up*(h-.58f),c+up*(h-.58f),c+up*h,a+up*h,silver);
                var d=normal*.14f;
                Quad(a+d+up*transfer,c+d+up*transfer,c+d+up*(transfer+.84f),a+d+up*(transfer+.84f),silver);
                float width=(c-a).magnitude;
                if(width<2)continue;
                if(Mathf.Abs(normal.x)>.92f){
                    // A row of inclined struts fans out from each side of the
                    // concrete spine. Tie their heads into the floor-eight belt.
                    int bays=Mathf.Max(1,Mathf.RoundToInt(width/7.5f));
                    for(int j=0;j<=bays;j++){
                        var p=Vector3.Lerp(a,c,j/(float)bays);
                        var seat=Foot(p)+d+up*lobby;
                        var head=p+d+up*transfer;
                        Beam(seat,head,.57f,silver,0,4);
                        Beam(Foot(p)+d,seat,.48f,0x8399a2,0,4);
                        if(far || j==bays)continue;
                        var other=Vector3.Lerp(a,c,(j+1f)/bays);
                        var joint=Vector3.Lerp(seat,head,.5f);
                        Beam(joint,other+d+up*transfer,.22f,0x859ca7,0,4);
                        Beam(joint,Foot(other)+d+up*lobby,.22f,0x859ca7,0,4);
                    }
                }
                if(far)continue;
                int ribs=Mathf.Max(1,Mathf.RoundToInt(width/2.98f));
                for(int j=0;j<ribs;j++){
                    var p=Vector3.Lerp(a,c,j/(float)ribs)+normal*.08f;
                    Beam(p+up*transfer,p+up*(h-.57f),j==0?.21f:.089f,silver,0,4);
                }
                foreach(float y in new[]{h*.49f,h*.77f,h-5.2f})
                    Quad(a+d+up*y,c+d+up*y,c+d+up*(y+.39f),a+d+up*(y+.39f),shadow);
            }
            USRoof(b,h,0x9caaaf);
        }

        void ChicagoChase(SurveyMark b){
            // Allow for the two projecting service cores when converting
            // the published 55,000 / 29,000 ft² plates to facade depths.
            const float span=86.4f,core=5.25f,depth=20.8f;
            const int granite=0xb9b3a9,shadow=0x394956;
            float h=b.Height,initial=yaw;
            yaw+=.014f;
            float HalfDepth(float t){
                float area=(29000+26000*Mathf.Pow(1-t,4))*.09290304f;
                return (area-2*core*depth)/(2*span);
            }
            int sections=far?10:24;
            Loft(Rect(span,2*HalfDepth(0),-4),Rect(span,2*HalfDepth(0),0),granite,0,false);
            for(int i=0;i<sections;i++){
                float t=i/(float)sections,next=(i+1f)/sections;
                float lo=t*h,hi=next*h;
                float r=HalfDepth(t),q=HalfDepth(next);
                var a=Rect(span,2*r,lo);var c=Rect(span,2*q,hi);
                Loft(a,c,i==0?0x465661:shadow,4,false,lo);
                // Explicit front and return facets keep the granite ribs
                // continuous through the curve, including the distant LOD.
                for(int s=-1;s<=1;s+=2){
                    for(int j=0;j<=24;j++){
                        float x=(j-12)*span/24,w=j%6==0?.66f:.46f;
                        var p=V(x,lo,s*r);var v=V(x,hi,s*q);
                        var arm=Vector3.right*(s*w);var outwards=Vector3.forward*(s*.46f);
                        Quad(p-arm+outwards,p+arm+outwards,v+arm+outwards,v-arm+outwards,granite);
                        if(far)continue;
                        Quad(p-arm,p-arm+outwards,v-arm+outwards,v-arm,0x96938e);
                        Quad(p+arm+outwards,p+arm,v+arm,v+arm+outwards,0x99958f);
                    }
                    if(far)continue;
                    for(int j=1;j<=3;j++){
                        var p=V(s*43.31f,lo,s*(depth*.5f+(r-depth*.5f)*j/4));
                        var v=V(p.x,hi,s*(depth*.5f+(q-depth*.5f)*j/4));
                        Beam(p,v,.31f,granite,0,4);
                        Beam(V(p.x,lo,-p.z),V(v.x,hi,-v.z),.31f,granite,0,4);
                    }
                }
            }
            for(int s=-1;s<=1;s+=2){
                float x=s*(span+core)/2;
                Box(core,depth,-4,h,granite,0,x);
                Box(.39f,6.7f,1,h-.6f,0x7f807b,16,s*(span*.5f+core));
                if(far)continue;
                for(int k=-1;k<=1;k+=2){
                    Box(.53f,1.45f,0,h,0xd3cdc0,0,s*(span*.5f+core),k*9.63f);
                    Box(.39f,.77f,1,h-.6f,shadow,0,s*(span*.5f+core),k*3.68f);
                }
            }
            Box(span+1.3f,2*HalfDepth(1)+1.16f,h-6.9f,h-.65f,0x828681,16);
            Box(span+1.62f,2*HalfDepth(1)+1.44f,h-.65f,h,granite);
            yaw=initial;
        }

        void ChicagoAon(SurveyMark b){
            const int white=0xe2e2db,shade=0xc3c6c3,glass=0x344653;
            float h=b.Height;
            for(int i=0;i<b.Plan.Length;i++){
                var a=Batch.P(b.Plan[i],0);var c=Batch.P(b.Plan[(i+1)%b.Plan.Length],0);
                var up=Vector3.up;var along=(c-a).normalized;
                var n=Vector3.Cross(along,up);
                void Face(Vector3 left,Vector3 right,float lo,float hi,int colour,int kind=0){
                    Quad(left+up*lo,right+up*lo,right+up*hi,left+up*hi,colour,kind,lo);
                }
                // Four broad faces between the folded corner pylons. The V
                // ridges cast real shade on a separate, recessed window plane.
                if((c-a).magnitude<20){
                    Face(a,c,-4,h,white);
                    continue;
                }
                var u=a-n*1.19f;var v=c-n*1.19f;
                Face(a,u,-4,h-.8f,shade);Face(v,c,-4,h-.8f,shade);
                Face(u,v,-4,10,0x263941,9);Face(u,v,10,h-.8f,glass,4);
                Face(a,c,h-.8f,h,white);
                int bays=Mathf.RoundToInt((c-a).magnitude/3.048f);
                for(int j=0;j<bays;j++){
                    var nose=Vector3.Lerp(a,c,(j+.5f)/bays);
                    var heel=nose-n*1.19f;
                    var left=heel-along*1.06f;var right=heel+along*1.06f;
                    Face(left,nose,-4,h-.8f,white);
                    Face(nose,right,-4,h-.8f,shade);
                }
                if(!far)for(float y=10;y<h-1;y+=4.05f)
                    Face(u+n*.056f,v+n*.056f,y,y+.17f,0x73818b);
                foreach(float y in new[]{10,h*.32f,h*.65f,h-6.5f})
                    Face(u+n*.16f,v+n*.16f,y,y+3.25f,0x7b8689,16);
            }
            USRoof(b,h,0xbfc3c2);
        }

        void HudsonSpiral(SurveyMark b){
            const int curtain=0x7596a9,atrium=0x405f71,metal=0xb5c3ca;
            const float podium=26.4f;
            var up=Vector3.up;
            var corners=new Vector3[4];
            for(int i=0;i<4;i++)corners[i]=Batch.P(b.Plan[i],0);
            TradeSkin(corners,-4,10.8f,atrium,9,.983f,true,false);
            TradeSkin(corners,10.8f,11.4f,metal,0,1,false,false);
            TradeSkin(corners,11.4f,podium,curtain,3,1,true,false);
            // Walk the surveyed quadrilateral. Each terrace removes one
            // strip of the previous floor. When a side is complete, its new
            // endpoints become the starting corners for the next two sides.
            int[] bays={7,4,7,4,6,4,6,4,6,3,6,3};
            int floor=0;
            float rise=(b.Height-podium-5.2f)/60;
            for(int side=0;side<bays.Length;side++){
                int i=side%4,j=(side+1)%4;
                var a=corners[i];var c=corners[j];
                var next=corners[(side+2)%4];var prev=corners[(side+3)%4];
                var along=(c-a).normalized;
                var inward=Vector3.Cross(up,along);
                float angle=Mathf.Atan2(along.z,along.x);
                float depth=i%2==0?3.2f:5.42f;
                var start=a+(prev-a)*(depth/Vector3.Dot(prev-a,inward));
                var end=c+(next-c)*(depth/Vector3.Dot(next-c,inward));
                int count=bays[side];
                for(int k=0;k<count;k++,floor++){
                    float y=podium+floor*rise;
                    var low=up*y;var high=up*(y+rise);
                    float s=k/(float)count,t=(k+1f)/count;
                    var u=Vector3.Lerp(a,c,s);var v=Vector3.Lerp(a,c,t);
                    var inner=Vector3.Lerp(start,end,s);var farEnd=Vector3.Lerp(start,end,t);
                    void Pane(Vector3 p,Vector3 q,bool lobby=false){
                        int style=floor==27 || floor==28?16:3;
                        m.Face(World(p+low),World(q+low),World(q+high),World(p+high),
                               lobby?atrium:curtain,style,-1,3.9f);
                        if(far)return;
                        var normal=Vector3.Cross(q-p,up).normalized*.052f;
                        var trim=high+normal;
                        Quad(p+trim-up*.14f,q+trim-up*.14f,q+trim,p+trim,lobby?0xffdfae:0x506979,lobby?5:0);
                    }
                    if(k>0)Pane(start,inner);
                    Pane(inner,farEnd,true);
                    if(k+1<count){
                        Pane(farEnd,v,true);Pane(v,c);Pane(c,next);
                    }else Pane(end,next);
                    Pane(next,prev);Pane(prev,start);
                    Quad(u+low,v+low,farEnd+low,inner+low,0xc2beb1);
                    float width=(v-u).magnitude;
                    var edge=(u+v)*.5f+inward*.54f;
                    Box(width,.96f,y,y+.79f,metal,0,edge.x,edge.z,angle);
                    Box(width*.91f,1.09f,y+.78f,y+1.46f,0x4b7045,0,edge.x,edge.z,angle);
                    if(far)continue;
                    var rail=low+up*1.37f-inward*.035f;
                    Beam(u+rail,v+rail,.055f,metal,0,4);
                    for(int n=0;n<3;n++){
                        var p=Vector3.Lerp(u,v,.2f+n*.31f)+inward*.63f;
                        float h=1.83f+((floor+n)%3)*.29f;
                        Drum(5,1.02f,.66f,y+1.3f,y+h,n==1?0x77904f:0x64854e,0,p.x,p.z);
                    }
                    var tree=Vector3.Lerp(u,v,floor%2==0?.24f:.76f)+inward*1.14f;
                    Drum(5,.12f,.084f,y+.3f,y+2.33f,0x63584b,0,tree.x,tree.z);
                    Drum(7,.47f,1.29f,y+1.92f,y+2.94f,0x597945,0,tree.x,tree.z);
                    Drum(7,1.29f,.43f,y+2.94f,y+3.95f,0x789654,0,tree.x,tree.z);
                }
                corners[i]=start;corners[j]=end;
            }
            TradeSkin(corners,b.Height-5.2f,b.Height-.57f,0x5a7180,16,1,false,false);
            TradeSkin(corners,b.Height-.57f,b.Height,metal,0);
        }
    }
}

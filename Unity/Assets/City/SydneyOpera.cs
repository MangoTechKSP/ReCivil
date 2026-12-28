using UnityEngine;

namespace ReCivil {
    public sealed partial class Landmark {
        // Bennelong Point. The z14 land and roof outlines are in metres east
        // and north of the mapped landmark, including the angle of each hall.
        const float SoFloor=14.2f;
        const int SoGranite=0xbf9f88,SoEdge=0xe7ded0,SoRib=0xc6bdb0,SoBronze=0x51483d;
        void SydneyOpera(){
            SoPodium();
            SoHall(V(-29,0,0),-2.3f,0);
            SoHall(V(27,0,0),-23,1);
            SoHall(V(-55,0,-76),-13.2f,2);
        }

        void SoPodium(){
            // Paired edges along the peninsula. The upper terrace forks into
            // two smaller promontories under the northern glass walls.
            var west=new[]{V(-74,0,-82),V(-64,0,-38),V(-56,0,-4),V(-59,0,11),V(-55,0,30),V(-59,0,32),V(-55,0,49),V(-38,0,53)};
            var east=new[]{V(17,0,-105),V(31,0,-47),V(38,0,-24),V(47,0,-11),V(54,0,17),V(43,0,26),V(33,0,30),V(20,0,32)};
            var mid=new[]{V(-28.5f,0,-93.5f),V(-14,0,-44),V(-5,0,-14),V(2,0,13),V(0,0,14),V(2,0,29),V(-1,0,47),V(-19,0,53)};
            for(int i=0;i<7;i++){
                SoPave(west[i],west[i+1],mid[i+1],mid[i]);
                SoWall(west[i],west[i+1]);
            }
            SoWall(west[7],mid[7]);
            for(int i=7;i>3;i--)SoWall(mid[i],mid[i-1]);
            for(int i=0;i<3;i++)SoPave(mid[i],mid[i+1],east[i+1],east[i]);
            Vector3 corner=V(5,0,13);
            SoWall(mid[3],corner);
            SoWall(corner,east[7]);
            // Use the interior diagonal from the re-entrant corner.
            SoPave(east[3],mid[3],corner,east[4]);
            for(int i=7;i>0;i--){
                SoWall(east[i],east[i-1]);
                if(i>4)m.Tri(World(corner+Vector3.up*SoFloor),World(east[i]+Vector3.up*SoFloor),World(east[i-1]+Vector3.up*SoFloor),SoGranite,15);
            }
            var delta=east[0]-west[0]; float angle=Mathf.Atan2(delta.z,delta.x);
            var split=west[0]+delta.normalized*36;
            var landing=Rotate(V(0,0,-24),angle);
            SoPave(west[0]+landing,west[0],split,split+landing);
            SoWall(west[0]+landing,west[0]);
            SoWall(split+landing,west[0]+landing);
            SoWall(split,split+landing);
            SoWall(east[0],split);
            // The monumental stair is stepped in the near mesh and a
            // single inclined slab in the distance. Two granite cheek walls.
            Vector3 top=(split+east[0])*.5f;
            float span=(east[0]-split).magnitude*.5f;
            int steps=far?1:44;
            for(int i=0;i<steps;i++){
                float t=i/(float)steps,s=(i+1)/(float)steps;
                Vector3 a=top+Rotate(V(-span,SoFloor*t,-24*(1-t)),angle);
                Vector3 b=top+Rotate(V(-span,SoFloor*s,-24*(1-s)),angle);
                Vector3 w=delta.normalized*(span*2);
                if(far)Quad(a,b,b+w,a+w,SoGranite,15);
                else{
                    Vector3 c=a+V(0,b.y-a.y,0);
                    Quad(a,c,c+w,a+w,0x907361);
                    Quad(c,b,b+w,c+w,SoGranite,15);
                }
            }
            foreach(int sign in new[]{-1,1}){
                var a=top+Rotate(V(sign*span,0,-24),angle);
                var b=top+Rotate(V(sign*span,SoFloor,0),angle);
                m.Tri(World(a),World(b),World(b-Vector3.up*SoFloor),SoGranite);
                Beam(a,b,.32f,SoEdge,0,4);
            }
        }
        void SoPave(Vector3 a,Vector3 b,Vector3 c,Vector3 d){
            var lift=Vector3.up*SoFloor;
            Quad(a+lift,b+lift,c+lift,d+lift,SoGranite,15);
        }
        void SoWall(Vector3 a,Vector3 b){
            Vector3 up=Vector3.up;
            Quad(a-up*5,b-up*5,b+up*4.1f,a+up*4.1f,0x947c6f,15);
            Quad(a+up*4.1f,b+up*4.1f,b+up*10.8f,a+up*10.8f,0x493d34,9);
            Quad(a+up*10.8f,b+up*10.8f,b+up*SoFloor,a+up*SoFloor,SoGranite,15);
            if(far)return;
            int count=Mathf.Max(1,Mathf.RoundToInt((b-a).magnitude/5));
            Vector3 width=(b-a).normalized*.48f;
            Vector3 outer=Vector3.Cross(width,up)*.3f;
            Quad(a+outer+up*10.46f,b+outer+up*10.46f,b+outer+up*10.76f,a+outer+up*10.76f,0xe5d0ae,31);
            Quad(a+outer+up*6.8f,b+outer+up*6.8f,b+outer+up*7.02f,a+outer+up*7.02f,SoBronze,16);
            for(int i=0;i<count;i++){
                Vector3 p=Vector3.Lerp(a,b,(i+.5f)/count)+outer;
                Quad(p-width+up*4,p+width+up*4,p+width*1.9f+up*10.9f,p-width*1.9f+up*10.9f,SoGranite,15);
                var joint=Vector3.Lerp(a,b,i/(float)count)+outer*.43f;
                Quad(joint-width*.15f+up*4,joint+width*.15f+up*4,joint+width*.15f+up*10.55f,joint-width*.15f+up*10.55f,SoBronze,16);
            }
            Beam(a+up*SoFloor,b+up*SoFloor,.18f,SoEdge,0,4);
        }

        void SoHall(Vector3 center,float angle,int hall){
            Vector3 old=origin;
            float previous=yaw;
            origin=World(center);
            yaw+=angle*Mathf.Deg2Rad;
            if(hall==2){
                SoPair(-8,11.7f,-27,23,1,31,9);
                SoPair(5,11,0,24,15,27,8);
                SoJoin(-8,11.7f,5,11,23);
            }else if(hall==0){
                SoPair(-58,15.2f,-74,29,-38,43,10);
                SoPair(-9,24.1f,-35,46,9,65,16);
                SoPair(11,27,3,39,27,54,13);
                SoPair(32,24,23,31,50,40,11);
                SoJoin(-58,15.2f,-9,24.1f,38);
                SoJoin(-9,24.1f,11,27,34);
                SoJoin(11,27,32,24,29);
            }else{
                SoPair(-54,11.7f,-67,25,-41,34,9);
                SoPair(-17,19,-38,37,-4,53.8f,13);
                SoPair(-1,20.8f,-7,32,10,45,10);
                SoPair(14,18.3f,10,25,28,34,9);
                SoJoin(-54,11.7f,-17,19,32);
                SoJoin(-17,19,-1,20.8f,28);
                SoJoin(-1,20.8f,14,18.3f,24);
            }
            origin=old;yaw=previous;
        }
        // A family of circular concrete ribs converging at each spring.
        // The shared 75 m radius is Utzon's spherical solution. Surveyed
        // ridges are interpolated independently to fit the two hall spans.
        static Vector3 SoArch(Vector3 spring,Vector3 end,float t){
            if(t<=0)return spring;
            if(t>=1)return end;
            const float r=75.2f;
            Vector3 d=end-spring;
            Vector3 outward=new Vector3(d.y,-d.x,0).normalized*Mathf.Sign(spring.x);
            Vector3 center=(spring+end)*.5f-outward*Mathf.Sqrt(r*r-d.sqrMagnitude*.25f);
            return center+(spring+d*t-center).normalized*r;
        }
        static Vector3 SoRidge(Vector3 a,Vector3 b,float t){
            return Vector3.Lerp(a,b,t)+V(0,t*(1-t)*(b.z-a.z)*.23f,0);
        }
        void SoFace(Vector3 a,Vector3 b,Vector3 c,Vector3 d,int tint,int style,bool flip){
            if(flip)Quad(a,d,c,b,tint,style);
            else Quad(a,b,c,d,tint,style);
        }
        void SoEnd(Batch target,Vector3 a,Vector3 b,Vector3 c,int tint,int style,bool flip){
            target.Tri(World(a),World(flip?c:b),World(flip?b:c),tint,style);
        }
        void SoPair(float z,float width,float back,float tail,float front,float peak,int ribs){
            Vector3 a=V(0,tail,back),b=V(0,peak,front);
            int n=far?5:ribs,segments=far?4:8;
            foreach(int sign in new[]{-1,1}){
                Vector3 spring=V(sign*width,SoFloor,z);
                for(int k=0;k<n;k++){
                    var left=SoRidge(a,b,k/(float)n);
                    var right=SoRidge(a,b,(k+1)/(float)n);
                    var seam=SoRidge(a,b,(k+.959f)/n);
                    Vector3 prev=spring,last=spring,edge=spring;
                    for(int j=1;j<=segments;j++){
                        float t=j/(float)segments;
                        var p=SoArch(spring,left,t);
                        var q=SoArch(spring,right,t);
                        var s=far?q:SoArch(spring,seam,t);
                        int tint=k%3==1?0xf4f0e7:0xfaf9f4;
                        if(j==1){
                            if(sign>0)m.Tri(World(spring),World(p),World(s),tint,8);
                            else m.Tri(World(spring),World(s),World(p),tint,8);
                            if(!far)m.Tri(World(spring),World(sign>0?s:q),World(sign>0?q:s),SoRib,8);
                        }else{
                            SoFace(prev,p,s,last,tint,8,sign<0);
                            if(!far)SoFace(last,s,q,edge,SoRib,8,sign<0);
                        }
                        prev=p;last=s;edge=q;
                    }
                    if(!far && sign==1){
                        Vector3 down=V(0,-.46f,0);
                        Quad(left,right,right+down,left+down,SoEdge,31);
                    }
                }
                SoCurtain(spring,a,-1,sign,segments);
                SoCurtain(spring,b,1,sign,segments);
            }
        }

        // Folded bronze glass slopes in below the shell edges. The dark
        // inner lining keeps the second auditorium out of sight through it.
        void SoCurtain(Vector3 spring,Vector3 tip,int facing,int sign,int slices){
            var drop=Vector3.up*.94f;
            Vector3 p=spring;
            Vector3 bottom=V(spring.x,SoFloor-.94f,spring.z);
            int columns=slices;
            Vector3 depth=V(0,0,-facing*.52f);
            for(int k=1;k<=columns;k++){
                float t=k/(float)columns;
                Vector3 q=SoArch(spring,tip,t);
                Vector3 next=V(q.x*.99f,SoFloor-.94f,Mathf.Lerp(spring.z,tip.z-.25f*facing,t*.81f));
                bool reverse=sign*facing<0;
                SoFace(p,q,q-drop,p-drop,SoEdge,31,reverse);
                Vector3 a=p-drop,b=q-drop;
                if(far){
                    if(k==1)SoEnd(m,bottom,b,next,0x493c33,9,reverse);
                    else SoFace(bottom,a,b,next,0x493c33,9,reverse);
                }else{
                    Vector3 recess=depth*Mathf.Min(1,(k-1)*.48f);
                    Vector3 recessB=depth*Mathf.Min(1,k*.48f);
                    Vector3 lowerB=Vector3.Lerp(next,b,.38f)+depth*.55f;
                    if(k==1){
                        // The lining and both glass folds taper to the spring.
                        // A full-depth fold here would turn a pane inside out.
                        SoEnd(m,bottom,b+recessB,next+recessB,0x473b2e,9,!reverse);
                        SoEnd(glass??m,bottom,lowerB,next,0xa08767,glass==null?3:0,reverse);
                        SoEnd(glass??m,bottom,b,lowerB,0xa08767,glass==null?3:0,reverse);
                    }else{
                        SoFace(bottom+recess,a+recess,b+recessB,next+recessB,0x473b2e,9,!reverse);
                        Vector3 lower=Vector3.Lerp(bottom,a,.38f)+depth*.55f;
                        SoPane(bottom,lower,lowerB,next,reverse);
                        SoPane(lower,a,b,lowerB,reverse);
                    }
                    // Broad bronze fins rather than cylindrical per-pane tubes.
                    var bar=Vector3.up*.22f;
                    var mullion=Vector3.right*.11f;
                    for(int j=1;j<=4;j++){
                        Vector3 x=Vector3.Lerp(bottom,a,j*.2f)-depth*.15f;
                        Vector3 y=Vector3.Lerp(next,b,j*.2f)-depth*.15f;
                        Quad(x-bar,y-bar,y,x,SoBronze,16);
                    }
                    Quad(next-mullion-depth*.1f,next+mullion-depth*.1f,b+mullion-depth*.1f,b-mullion-depth*.1f,SoBronze,16);
                }
                p=q;bottom=next;
            }
        }
        void SoPane(Vector3 a,Vector3 b,Vector3 c,Vector3 d,bool flip){
            if(flip)GlassQuad(a,d,c,b,0xa08767);
            else GlassQuad(a,b,c,d,0xa08767);
        }
        // Lower lateral shells join the diverging main pairs above the foyers.
        void SoJoin(float za,float wa,float zb,float wb,float height){
            foreach(int sign in new[]{-1,1}){
                Vector3 a=V(wa*sign,SoFloor,za),b=V(wb*sign,SoFloor,zb);
                Vector3 high=V((wa+wb)*.285f*sign,height,(za+zb)*.5f);
                Vector3 front=Vector3.Lerp(a,b,.5f)+V(0,(height-SoFloor)*.57f,0);
                Vector3 last=a;
                int n=far?4:8;
                for(int j=1;j<=n;j++){
                    float t=j/(float)n;
                    Vector3 p=Vector3.Lerp(a,b,t)+V(0,4*t*(1-t)*(front.y-SoFloor),0);
                    m.Tri(World(last),World(sign<0?p:high),World(sign<0?high:p),j%2==0?0xe7e2da:0xece8de,8);
                    Vector3 lowA=V(last.x,SoFloor,last.z),lowB=V(p.x,SoFloor,p.z);
                    if(j==1)SoEnd(m,lowA,p,lowB,0x57473c,9,sign<0);
                    else if(j==n)SoEnd(m,lowA,last,p,0x57473c,9,sign<0);
                    else SoFace(lowA,last,p,lowB,0x57473c,9,sign<0);
                    if(!far){
                        Beam(last,p,.22f,SoEdge,8,3);
                        if(j<n)Beam(lowB,p,.085f,SoBronze,16,3);
                    }
                    last=p;
                }
            }
        }
    }
}

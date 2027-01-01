using System.Collections.Generic;
using UnityEngine;

namespace ReCivil {
    public sealed partial class Landmark {
        void GrandGateway(){
            var site=new GatewayForm(m,glass,origin,yaw,far,l.Id=="SHGateway1");
            if(l.Id=="SHGateway66")site.Mall();else site.Tower();
        }
        sealed class GatewayForm:Form {
            readonly Batch clear;
            readonly bool far,mirror;
            const float Pi=Mathf.PI;
            const int Alu=0xbbc8cc,Frame=0x556d7c,SteelBlue=0x7895a1,DarkBlue=0x263e4b;
            const int Limestone=0xc6bda8,Paving=0xb8ada0,Bronze=0xbb995f,GoldLight=0xffdc94;
            static readonly Vector3 U=Vector3.up;
            public GatewayForm(Batch b,Batch glazing,Vector3 p,float a,bool distant,bool flip):base(b,p,a){
                clear=glazing;far=distant;mirror=flip;
            }
            static Vector3 Y(Vector3 p,float y){p.y=y;return p;}
            Vector3 T(float x,float y,float z)=>mirror?V(-z,y,-x):V(x,y,z);
            void Lamp(int start,int gain){
                for(int i=start;i<m.V.Count;i++)m.SetLamp(i,(byte)gain);
            }
            void Strip(Vector3 a,Vector3 b,float r,int colour,int gain){
                int i=m.V.Count;Beam(a,b,r,colour,5,3);Lamp(i,gain);
            }
            void Glow(Vector3 a,Vector3 b,Vector3 c,Vector3 d,int colour,int gain){
                int i=m.V.Count;Quad(a,b,c,d,colour,5);Lamp(i,gain);
            }
            void Pane(Vector3 a,Vector3 b,Vector3 c,Vector3 d,int colour){
                if(!far && clear!=null)clear.Face(World(a),World(b),World(c),World(d),colour,18);
                else Quad(a,b,c,d,colour,18);
            }
            void Flat(Vector3[] path,int tint,bool down=false,Vector3? centre=null){
                Vector3 p=Vector3.zero;
                foreach(var x in path)p+=x;
                p=centre ?? p/path.Length;
                for(int i=0;i<path.Length;i++){
                    int k=(i+1)%path.Length;
                    var a=path[i];var b=path[k];
                    if((Vector3.Cross(a-p,b-p).y<0)!=down){var q=a;a=b;b=q;}
                    m.Tri(World(p),World(a),World(b),tint,41);
                }
            }
            // The narrow, projecting glazed nose continues to the pavement.
            // Reflect the whole plan across the axis of the rotunda for tower 1.
            Vector3[] Plan(){
                var rim=new List<Vector3>();
                void P(float x,float z){rim.Add(T(x,0,z));}
                P(-11.4f,18.65f);P(10.5f,18.65f);P(17.8f,11.35f);
                P(17.8f,-9.45f);P(18.4f,-9.45f);P(18.4f,-10.3f);
                P(19.62f,-10.3f);P(19.62f,-15.8f);
                int steps=far?3:7;
                for(int i=1;i<=steps;i++){
                    float t=.5f*Pi*i/steps;P(15.96f+3.66f*Mathf.Cos(t),-15.8f-3.66f*Mathf.Sin(t));
                }
                P(10.7f,-19.46f);P(10.7f,-18.3f);P(9.85f,-18.3f);P(9.85f,-17.72f);
                P(-11.4f,-17.72f);
                for(int i=1;i<=steps;i++){
                    float t=.5f*Pi*i/steps;P(-11.4f-6.1f*Mathf.Sin(t),-11.62f-6.1f*Mathf.Cos(t));
                }
                P(-17.5f,12.55f);
                for(int i=1;i<steps;i++){
                    float t=.5f*Pi*i/steps;P(-11.4f-6.1f*Mathf.Cos(t),12.55f+6.1f*Mathf.Sin(t));
                }
                if(mirror)rim.Reverse();
                return rim.ToArray();
            }
            static Vector3[] Level(Vector3[] rim,float y,float scale=1){
                var q=new Vector3[rim.Length];
                for(int i=0;i<q.Length;i++)q[i]=Y(rim[i]*scale,y);
                return q;
            }
            void Zone(Vector3[] rim,float lo,float hi,float scale,int tint,int style){
                for(int i=0;i<rim.Length;i++){
                    var a=rim[i]*scale;var b=rim[(i+1)%rim.Length]*scale;
                    Quad(Y(a,lo),Y(b,lo),Y(b,hi),Y(a,hi),tint,style);
                }
            }
            void Gallery(Vector3[] rim,float lo,float hi,int floor,int levels,int tint,bool lobby=false){
                float distance=0;
                for(int i=0;i<rim.Length;i++)distance+=(rim[i]-rim[(i+1)%rim.Length]).magnitude;
                float along=0;
                int first=m.V.Count;
                for(int i=0;i<rim.Length;i++){
                    var a=rim[i];var b=rim[(i+1)%rim.Length];
                    float end=along+84*(a-b).magnitude/distance;
                    float w=(end-along)*1.65f;
                    m.Face(World(Y(a,lo)),World(Y(b,lo)),World(Y(b,hi)),World(Y(a,hi)),tint,3,w,
                        levels*3.9f,floor*3.9f,(along+(mirror?113:0))*1.65f);
                    along=end;
                }
                Lamp(first,lobby?169:228);
            }
            void Beacon(Vector3 p,float y){
                var outward=p.normalized;
                var stem=p+outward*.21f;
                Beam(Y(p*.996f,y),Y(stem,y),.085f,Frame,41,4);
                Drum(8,.175f,.175f,y-.15f,y+.23f,0x71221d,0,stem.x,stem.z);
                m.ObstructionHead(World(Y(stem,y+.04f)));
            }
            public void Tower(){
                var rim=Plan();
                Zone(rim,-4,.48f,1,0x747c80,34);
                Zone(rim,.48f,9.2f,.955f,0x354d56,18);
                if(!far)for(int i=0;i<rim.Length;i++){
                    var p=rim[i];var q=rim[(i+1)%rim.Length];
                    Pane(Y(p,.48f),Y(q,.48f),Y(q,9.2f),Y(p,9.2f),0x7fa0ac);
                }
                Gallery(rim,9.2f,39.5f,1,6,0x466773,true);
                Zone(rim,39.5f,42.4f,1,0x627b85,41);
                const float pitch=(224.9f-42.4f)/43;
                // Two visible plant floors interrupt the continuous office grid.
                for(int row=0;row<43;){
                    int count=1;
                    bool vent=row==14 || row==30;
                    if(!vent && far)while(count<4 && row+count<43 && row+count!=14 && row+count!=30)count++;
                    float lo=42.4f+row*pitch,hi=42.4f+(row+count)*pitch;
                    if(vent)Zone(rim,lo,hi,1,0x364955,40);
                    else Gallery(rim,lo,hi,row+7,count,0x597e94);
                    if(!far){
                        Zone(rim,lo,lo+.138f,1.003f,0x829ca8,41);
                        if(vent)for(int i=1;i<=5;i++)Zone(rim,lo+i*.68f,lo+i*.68f+.075f,1.004f,Frame,41);
                    }
                    row+=count;
                }
                for(int i=0;i<rim.Length;i++){
                    var p=rim[i];var q=rim[(i+1)%rim.Length];
                    float len=(p-q).magnitude;
                    int n=Mathf.Max(1,Mathf.RoundToInt(len/1.48f));
                    for(int j=0;j<n;j++){
                        if(far && (j>0 || len<6))continue;
                        var at=Vector3.Lerp(p,q,j/(float)n);
                        var a=at.normalized;
                        if(!far){
                            Beam(Y(at+a*.05f,.41f),Y(at+a*.05f,42.4f),j%3==0?.135f:.072f,Alu,41,4);
                            var side=(q-p).normalized*.046f;
                            var v=at+a*.072f;
                            Quad(Y(v-side,42.4f),Y(v+side,42.4f),Y(v+side,224.9f),Y(v-side,224.9f),0x9fb2bb,41);
                        }
                        if(len>19 && j%3==0)
                            Beam(Y(at+a*.09f,41.9f),Y(at+a*.09f,225.16f),.104f,0x9eb1bc,41,3);
                    }
                }
                var lights=new[]{T(17.8f,0,11.35f),T(19.62f,0,-15.8f),T(-17.5f,0,-11.62f),T(-11.4f,0,18.65f)};
                foreach(float y in new[]{42.4f+14.5f*pitch,42.4f+30.5f*pitch,224.86f})
                    foreach(var p in lights)Beacon(p,y);
                // Chamfered vertical ribs and the two recessed grooves beside
                // the glazed corner pier are legible at both mesh distances.
                foreach(var p in new[]{T(18.4f,0,-10.3f),T(10.7f,0,-18.3f)}){
                    Beam(Y(p,.42f),Y(p,225.2f),.197f,0x98adb7,41,4);
                }
                if(!far){
                    for(int i=0;i<50;i++){
                        float f=i<7?.63f+i*5.97f:42.4f+(i-7)*pitch;
                        var a=T(19.73f,f,-10.3f);var b=T(19.73f,f,-15.8f);
                        var c=T(15.96f,f,-19.56f);var d=T(10.7f,f,-19.56f);
                        Beam(a,b,.077f,Alu,41,3);Beam(c,d,.077f,Alu,41,3);
                    }
                }
                // The average vertex lies outside the visibility kernel at the
                // two stepped returns. Fan from the inside of the glazed nose.
                Flat(Level(rim,224.9f),0x667779,false,T(14,224.9f,-13));
                Zone(rim,224.9f,225.25f,1,Alu,41);
                // Cool pencil lights sit between the broad curtain bays.
                for(int i=-2;i<=2;i++){
                    var p=T(17.98f,0,i*2.96f+.74f);
                    for(int j=0;j<3;j++){
                        float y=j==0?48.85f:j==1?108.14f:176.1f;
                        float h=j==0?99.1f:j==1?167.55f:220.66f;
                        Strip(Y(p,y),Y(p,h),.067f,0x8acedf,94);
                    }
                }
                int start=m.V.Count;
                Zone(rim,8.94f,9.21f,1.004f,GoldLight,5);Lamp(start,119);
                for(int k=0;k<2;k++){
                    var c=k==0?T(0,0,-17.11f):T(17.13f,0,.5f);
                    var side=k==0?T(6.5f,0,0):T(0,0,6.5f);
                    Glow(c-side+U*.72f,c+side+U*.72f,c+side+U*7.47f,c-side+U*7.47f,0xffdb96,84);
                    if(!far)for(int i=-3;i<=3;i++)Beam(c+side*(i/3f)+U*.33f,c+side*(i/3f)+U*7.95f,.081f,Alu,41,4);
                }
                Head();
            }
            // The two round lanterns rise towards each other. The highest
            // point is inside the circular plan, not on the perimeter.
            void Head(){
                var along=T(.70710678f,0,.70710678f);
                var face=T(.70710678f,0,-.70710678f);
                var centre=along*(-.92f)-face*5.08f;
                const float baseY=224.9f, radius=12.58f, spring=245.36f, lift=16.4f;
                const float cosine=.866025404f;
                int n=far?24:48, courses=far?6:12;
                // Tilting the spring line and rounding the section separately
                // gives a steep low shoulder and a convex end-on silhouette.
                // Both meshes sample the true crest at 30 degrees of latitude.
                var directions=new Vector3[n];
                for(int i=0;i<n;i++){
                    float a=(mirror?-2:2)*Pi*i/n;
                    directions[i]=along*Mathf.Cos(a)+face*Mathf.Sin(a);
                }
                Vector3 Dome(int i,int j){
                    if(j==courses)return Y(centre,spring+.5f*lift);
                    float angle=.5f*Pi*j/courses;
                    var radial=directions[i]*Mathf.Cos(angle);
                    float slope=cosine*Vector3.Dot(radial,along)+.5f*Mathf.Sin(angle);
                    return Y(centre+radial*radius,spring+lift*slope);
                }
                var datum=Y(centre,spring);
                Vector3 Liner(Vector3 p)=>datum+(p-datum)*.986f;
                var rim=new Vector3[n];
                var foot=new Vector3[n];
                for(int i=0;i<n;i++){
                    rim[i]=Dome(i,0);
                    foot[i]=Y(rim[i],baseY);
                }
                // The warm diffusing screen sits behind a continuous clear
                // weather skin. Style 30 keeps its blue-grey daylight finish
                // and carries the disconnectable night circuit at both LODs.
                const int screen=0x56869a, pane=0x9bbdca, rib=0x476371;
                int power=far?184:232;
                for(int i=0;i<n;i++){
                    int k=(i+1)%n;
                    var a=foot[i];var b=foot[k];var c=rim[k];var d=rim[i];
                    var x=Liner(d);var z=Liner(c);
                    int start=m.V.Count;
                    Quad(Y(x,baseY),Y(z,baseY),z,x,screen,30);
                    Lamp(start,power);
                    m.SetLamp(start,(byte)(power*3/4));
                    m.SetLamp(start+1,(byte)(power*3/4));
                    if(!far && clear!=null)Pane(a,b,c,d,pane);
                    // Posts meet a closed transfer ring on the office slab.
                    // Shape the top and bottom collars right through the cavity.
                    Quad(a,b,b+U*.35f,a+U*.35f,Frame,41);
                    Quad(a+U*.35f,b+U*.35f,Y(z,baseY+.35f),Y(x,baseY+.35f),Alu,41);
                    Quad(d,c,z,x,rib,41);
                    Beam(a,d,far?.104f:.083f,rib,41,far?3:4);
                    Beam(d,c,.096f,Frame,41,4);
                    if(!far){
                        // Trim the last transom to the inclined spring line.
                        for(float h=227.35f;h<Mathf.Max(c.y,d.y)-.15f;h+=2.36f){
                            float u=0,v=1,level=h+.13f;
                            if(d.y<level)u=(level-d.y)/(c.y-d.y);
                            if(c.y<level)v=(level-d.y)/(c.y-d.y);
                            if(v-u<.04f)continue;
                            var p=Y(Vector3.Lerp(a,b,u),h);
                            var q=Y(Vector3.Lerp(a,b,v),h);
                            var bias=(directions[i]+directions[k])*.012f;
                            Quad(p+bias,q+bias,q+bias+U*.085f,p+bias+U*.085f,rib,41);
                            if(h+1.15f<Mathf.Min(c.y,d.y))
                                Glow(p-bias*3+U*.09f,q-bias*3+U*.09f,q-bias*3+U*.24f,p-bias*3+U*.24f,0xffcc65,161);
                        }
                    }
                }
                // Latitude rings share their edges with the cylindrical wall.
                // The final band closes with real triangles at a single pole.
                var previous=rim;
                var next=new Vector3[n];
                for(int row=1;row<=courses;row++){
                    for(int i=0;i<n;i++)next[i]=Dome(i,row);
                    for(int i=0;i<n;i++){
                        int k=(i+1)%n;
                        var a=previous[i];var b=previous[k];var c=next[k];var d=next[i];
                        int start=m.V.Count;
                        if(row==courses){
                            m.Tri(World(Liner(a)),World(Liner(b)),World(Liner(d)),screen,30);
                            if(!far && clear!=null)clear.Tri(World(a),World(b),World(d),pane,18);
                        }else{
                            Quad(Liner(a),Liner(b),Liner(c),Liner(d),screen,30);
                            if(!far && clear!=null)Pane(a,b,c,d,pane);
                        }
                        Lamp(start,power);
                        if(!far && row<courses)Beam(d,c,.047f,rib,41,3);
                        if(i%(far || row<=courses-3?2:4)==0)
                            Beam(a,d,far?.072f:.056f,Alu,41,3);
                    }
                    var swap=previous;previous=next;next=swap;
                }
                var high=Dome(0,courses/3);
                // A short lantern socket closes the gap to the outer purlin.
                // The centre of the socket cap keeps the 262 m model datum.
                Drum(8,.28f,.17f,261.38f,262,0x6b4841,41,high.x,high.z);
                m.ObstructionHead(World(Y(high,262.16f)));

                // Curved blue mechanical wing. Its rear wall follows the
                // round lantern with an inspection gap all the way round.
                int spans=far?12:24;
                const float inner=13.08f,outer=20.25f,deck=237.15f;
                Vector3 Branch(int i,float r){
                    float a=(mirror?1:-1)*(.257f*Pi)*(i*2f/spans-1);
                    return centre+(face*Mathf.Cos(a)+along*Mathf.Sin(a))*r;
                }
                for(int i=0;i<spans;i++){
                    var a=Branch(i,outer);var b=Branch(i+1,outer);
                    var c=Branch(i+1,inner);var d=Branch(i,inner);
                    void Wall(Vector3 p,Vector3 q){
                        Quad(Y(p,baseY),Y(q,baseY),Y(q,deck),Y(p,deck),0x456a85,18);
                        Quad(Y(p,deck),Y(q,deck),Y(q,deck+.34f),Y(p,deck+.34f),SteelBlue,41);
                        if(!far)Beam(Y(p,baseY),Y(p,deck+.34f),.058f,Alu,41,3);
                    }
                    Wall(a,b);Wall(c,d);
                    if(i==0)Wall(d,a);
                    if(i+1==spans)Wall(b,c);
                    Quad(Y(a,deck),Y(b,deck),Y(c,deck),Y(d,deck),0x64757e,41);
                    if(!far)for(int j=1;j<=4;j++){
                        var u=Y(a+(a-centre)*.002f,baseY+2.42f*j);
                        var v=Y(b+(b-centre)*.002f,u.y);
                        Quad(u,v,v+U*.079f,u+U*.079f,Frame,41);
                    }
                }
                if(far)return;
                for(int j=0;j<4;j++){
                    var p=Branch(3+6*j,16.65f);
                    Drum(12,1.65f,1.65f,deck,deck+.51f,Frame,41,p.x,p.z);
                    Drum(12,1.34f,1.34f,deck+.51f,deck+.60f,DarkBlue,41,p.x,p.z);
                    for(int i=-3;i<=3;i++)Beam(Y(p+along*.29f*i-face*.92f,deck+.65f),Y(p+along*.29f*i+face*.92f,deck+.65f),.052f,Alu,41,3);
                }
            }

            const float Front=-.25f*Pi;
            static Vector3 Rad(float r,float y,float a)=>Polar(r,y,Front+a);
            void Arc(float from,float to,float r0,float r1,float lo,float hi,int count,int col,int style,int gain=255){
                for(int i=0;i<count;i++){
                    float a=Mathf.Lerp(from,to,i/(float)count),b=Mathf.Lerp(from,to,(i+1f)/count);
                    var p=Rad(r0,lo,b);var q=Rad(r0,lo,a);
                    var u=Rad(r1,hi,a);var v=Rad(r1,hi,b);
                    if(style==5)Glow(p,q,u,v,col,gain);
                    else if(style==18)Pane(p,q,u,v,col);
                    else Quad(p,q,u,v,col,style);
                }
            }
            // Lay out each opening in metres along the actual radial frontage.
            // The ceramic blades project in front of the warm diffusing glass.
            void Screen(float r,float bottom,float top,float a,float b,int blades,int gain){
                int spans=far?Mathf.Max(4,blades/8):Mathf.Max(5,blades/3);
                int start=m.V.Count;
                Arc(a,b,r-.32f,r-.32f,bottom,top,spans,0xffdfa3,5,gain);
                for(int i=start;i<m.V.Count;i++){
                    bool lower=(i-start)%4<2;
                    float power=lower?1.67f:.81f;
                    m.SetLamp(i,(byte)Mathf.RoundToInt(gain*power*(far?.74f:1)));
                }
                Arc(a,b,r+.08f,r+.08f,bottom,bottom+.23f,spans,0xbfa87d,41);
                Arc(a,b,r+.03f,r+.03f,top-.22f,top,spans,0xc8b993,41);
                if(far){
                    for(int j=0;j<blades;j+=3){
                        float t=Mathf.Lerp(a,b,j/(float)blades);
                        var side=Rad(.118f,0,t+Pi*.5f);
                        var p=Rad(r,bottom+.1f,t);
                        Quad(p+side,p-side,Y(p-side,top-.1f),Y(p+side,top-.1f),0xbfa774,41);
                    }
                    return;
                }
                for(int j=0;j<=blades;j++){
                    float t=Mathf.Lerp(a,b,j/(float)blades);
                    var side=Rad(.122f,0,t+Pi*.5f);
                    var p=Rad(r+.06f,bottom+.11f,t);
                    var back=Rad(r-.31f,bottom+.11f,t);
                    var up=U*(top-bottom-.24f);
                    Quad(p+side,p-side,p-side+up,p+side+up,j%4==0?0xd3c29b:0xbfa469,41);
                    Quad(back+side,p+side,p+side+up,back+side+up,0x9f824d,41);
                    Quad(p-side,back-side,back-side+up,p-side+up,0xc7aa6f,41);
                }
            }
            void Apartments(float x,float z,float w,float depth,float height,int first){
                var plate=Rect(w,depth,0,x,z);
                Retail(plate,height,first,true);
                Flat(Level(plate,height),0x898f8b);
            }
            void Retail(Vector3[] plate,float height,int first,bool suites){
                float lo=suites?first<88?32.8f:55.6f:7.8f;
                int rows=suites?Mathf.RoundToInt((height-lo)/3.68f):5;
                for(int k=0;k<plate.Length;k++){
                    var a=plate[k];var b=plate[(k+1)%plate.Length];
                    if(!suites && (k==3 || k==8)){
                        // Recess the expansion joints. Mullions here would enter
                        // the neighbouring tower's independent collision shell.
                        Quad(Y(a,-3),Y(b,-3),Y(b,height),Y(a,height),Frame,41);
                        continue;
                    }
                    float len=(b-a).magnitude;
                    var side=(b-a).normalized;var face=Vector3.Cross(side,U);
                    if(!suites){
                        Quad(Y(a,-3),Y(b,-3),Y(b,lo),Y(a,lo),0x394f59,18);
                        if(!far)for(int j=0;j<len/7;j++){
                            var p=a+side*(j*7+.22f)+face*.3f;
                            Beam(Y(p,.1f),Y(p,lo),.34f,Limestone,41,4);
                            if(j*7+5.5f<len)Strip(Y(p,lo-.78f),Y(p,lo-.78f)+side*5.5f,.094f,GoldLight,139);
                        }
                    }
                    int start=m.V.Count;
                    int count=Mathf.Max(2,Mathf.RoundToInt(len/(suites?2.28f:2.05f)));
                    m.Face(World(Y(a,lo)),World(Y(b,lo)),World(Y(b,height-.74f)),World(Y(a,height-.74f)),
                        suites?0x71838d:0x627883,suites?4:3,1.65f*count,3.9f*rows,first*3.9f,65*1.65f*k);
                    Lamp(start,suites?164:142);
                    Quad(Y(a,height-.74f),Y(b,height-.74f),Y(b,height),Y(a,height),Limestone,41);
                    if(far)continue;
                    for(int j=0;j<count;j+=suites?3:2){
                        var u=Vector3.Lerp(a,b,j/(float)count)+face*.22f;
                        Beam(Y(u,lo),Y(u,height-.18f),suites?.13f:.21f,Limestone,41,4);
                    }
                    for(int j=0;j<rows;j++){
                        var y=Mathf.Lerp(lo,height-.74f,j/(float)rows);
                        var p=Y(a,y)+face*.18f;var q=Y(b,y)+face*.18f;
                        Quad(p,q,q+U*.44f,p+U*.44f,Limestone,41);
                        if(suites){
                            // No ledge on the base slab or in the narrow return
                            // between the north and west residential wings.
                            if(j==0 || (k==3 && (first==77 || first==94)))continue;
                            if(k==1 && (first==71 || first==88))p.z=first==71?78.26f:78.91f;
                            Quad(p+face*.81f,q+face*.81f,q,p,0xbcb5a7,41);
                            Beam(p+face*.8f+U*.91f,q+face*.8f+U*.91f,.061f,Alu,41,3);
                        }
                    }
                }
            }
            void Rotunda(){
                int count=far?36:96;
                // A recessed glazed threshold spans between the cascade wings.
                var under=Ring(count,28.65f,-3);
                var above=Ring(count,28.65f,8.25f);
                Loft(under,above,0x3b5056,18,true);
                Arc(-.31f,.31f,28.74f,28.74f,2.21f,7.86f,far?4:16,0xffd59e,5,96);
                if(!far){
                    Arc(-.34f,.34f,29.2f,29.2f,2.18f,7.95f,18,0x91b2ba,18);
                    for(int i=-6;i<=6;i++){
                        var p=Rad(29.28f,2.22f,i*.05f);
                        Beam(p,Y(p,8.19f),.085f,Frame,41,4);
                        if(i%3==0)Strip(Y(p,6.8f),Rad(29.28f,6.8f,(i+.94f)*.05f),.069f,GoldLight,140);
                    }
                }
                for(int side=-1;side<=1;side+=2){
                    float a=side<0?-Pi:.31f,b=side<0?-.31f:Pi;
                    Screen(29.6f,.05f,8.3f,a,b,72,70);
                }
                float[] h={8.3f,14.75f,21.5f,28.25f,34.7f,40.8f};
                float[] radius={30.3f,30.55f,30.15f,27.83f,24.9f};
                for(int i=0;i<5;i++){
                    float r=radius[i];
                    Screen(r,h[i],h[i+1],-Pi,Pi,Mathf.RoundToInt(2*Pi*r/1.11f),i==4?112:91);
                    float next=i==4?21.89f:radius[i+1];
                    Arc(-Pi,Pi,r+.1f,next-.32f,h[i+1],h[i+1],count,0x9f9176,41);
                    if(!far)Arc(-Pi,Pi,r+.12f,r+.12f,h[i]+.19f,h[i]+.31f,count,0xffdfaa,5,149);
                }
                // Glazed cap and thin radial steel rafters. The ceiling of
                // the atrium remains below the transparent outer skylight.
                int bands=far?5:12;
                for(int j=0;j<bands;j++){
                    float a=j*1.511f/bands,b=(j+1)*1.511f/bands;
                    float r=21.9f*Mathf.Cos(a),t=21.9f*Mathf.Cos(b);
                    float y=40.8f+9.15f*Mathf.Sin(a),v=40.8f+9.15f*Mathf.Sin(b);
                    if(far){
                        // Retain the skylight's luminous underside in the
                        // single-pass model without inserting occupied rooms.
                        int pane=j<2?0xc2b384:0x5e8587;
                        int first=m.V.Count;
                        Arc(-Pi,Pi,r,t,y,v,count,pane,5,56);
                        for(int k=first;k<m.V.Count;k++){
                            float elevation=(k-first)%4<2?a:b;
                            float gain=43+65*Mathf.Exp(-2.3f*elevation*elevation);
                            m.SetLamp(k,(byte)Mathf.RoundToInt(gain));
                        }
                        Arc(-Pi,Pi,r+.04f,r+.04f,y,y+.16f,count,Frame,41);
                        for(int k=0;k<12;k++){
                            float angle=Pi*k/6;
                            var p=Rad(r+.07f,y+.08f,angle);
                            var q=Rad(t+.07f,v+.08f,angle);
                            var d=Rad(.078f,0,angle+Pi*.5f);
                            Quad(p-d,p+d,q+d,q-d,Frame,41);
                        }
                        continue;
                    }
                    Arc(-Pi,Pi,r,t,y,v,count,0x54938f,18);
                    for(int i=0;i<count;i+=2){
                        float angle=2*Pi*i/count;
                        var p=Rad(r,y,angle);var q=Rad(t,v,angle);
                        Beam(p,q,.089f,0x446970,41,3);
                        if(j%2==0)Beam(p,Rad(r,y,angle+4*Pi/count),.063f,Frame,41,3);
                    }
                }
                Drum(far?12:24,1.34f,1.29f,49.9f,50.22f,Frame,41);
                if(!far){
                    int first=m.V.Count;
                    Drum(48,22.3f,20.9f,35.8f,36.3f,0x5e8587,5);
                    Lamp(first,54);
                    Arc(-Pi,Pi,20.61f,17.24f,36.46f,36.46f,48,0xc6b888,5,119);
                    for(int i=0;i<24;i++){
                        float a=i*Pi/12;
                        Beam(Rad(21.8f,40.8f,a),Rad(1.3f,47.6f,a),.112f,0x6b8588,41,3);
                        Strip(Rad(18,37.2f,a),Rad(18,37.2f,a+.217f),.22f,0xdef6d9,124);
                    }
                }
            }
            void Forecourt(){
                // The central cascade opens towards the Hongqiao/Huashan junction.
                int n=far?12:36;
                for(int j=0;j<12;j++){
                    float r=66.8f-1.055f*j,y=.185f*(j+1);
                    Arc(-.365f,.365f,r,r,y-.186f,y,n,Paving,34);
                    Arc(-.365f,.365f,r,r-1.055f,y,y,n,Limestone,34);
                    if(j%3==1)Arc(-.32f,.32f,r+.09f,r+.09f,y-.055f,y,n,GoldLight,5,145);
                }
                Arc(-.365f,.365f,54.14f,27.9f,2.22f,2.22f,n,0xccbfa9,34);
                for(int sign=-1;sign<=1;sign+=2){
                    for(int j=0;j<2;j++){
                        float r=j==0?42.1f:47.5f;
                        float hi=j==0?12.5f:7.6f;
                        float a=j==0?.236f:.323f,b=j==0?.811f:.699f;
                        float l=sign<0?-b:a,t=sign<0?-a:b;
                        Screen(r,.07f,hi,l,t,j==0?25:16,82);
                        Arc(l,t,r+.12f,r-6.7f,hi,hi,n,0xb8b299,34);
                        Arc(l,t,r-6.7f,r-6.7f,1.8f,hi,n,0x778478,41);
                        foreach(float x in new[]{l,t}){
                            var p=Rad(r,0,x);var q=Rad(r-6.7f,0,x);
                            Quad(p,q,Y(q,hi),Y(p,hi),0xb4b3a1,41);
                        }
                    }
                    if(far)continue;
                    for(int i=0;i<4;i++){
                        float a=sign*(.36f+i*.108f);
                        var p=Rad(39.7f,12.53f,a);
                        Drum(8,1.33f,1.39f,p.y,p.y+.63f,Limestone,41,p.x,p.z);
                        Beam(p,p+U*2.24f,.105f,0x624c35,0,4);
                        Ball(p.x,p.y+2.73f,p.z,1.49f,1.55f,0x4d6845,0,5);
                    }
                    for(int j=0;j<9;j++){
                        float r=42.05f+j*.97f,h=7.1f-j*.55f;
                        float a=sign<0?-.34f:.245f,b=sign<0?-.245f:.34f;
                        Arc(a,b,r,r+.99f,h,h,6,0x769ba1,18);
                        Arc(a,b,r+.99f,r+.99f,h-.56f,h,6,0x83a7ad,18);
                        Strip(Rad(r+.96f,h,a),Rad(r+.96f,h,b),.05f,GoldLight,117);
                    }
                    for(int i=0;i<7;i++){
                        var p=Rad(58f,0,sign*(.43f+i*.041f));
                        Drum(8,.114f,.105f,0,.95f,Frame,41,p.x,p.z);
                    }
                }
            }
            public void Mall(){
                // WGS84 point of interest to surveyed centre of the 30 m atrium.
                origin=World(V(32.56652f,0,-21.84998f));
                // One continuous podium perimeter. The two tower faces
                // start at approximately x=19.37 and z=-23.37 in this frame.
                Vector3 P(float x,float z)=>V(x,0,z);
                var rim=new[]{
                    P(-108.43f,103.05f),P(50.21f,103.05f),P(50.21f,55.25f),
                    P(19.14f,55.25f),P(19.14f,15.9f),P(14.8f,15.9f),
                    P(14.8f,-19.6f),P(-18.8f,-19.6f),P(-18.8f,-23.14f),
                    P(-56.03f,-23.14f),P(-56.03f,-48.65f),P(-108.43f,-48.65f)
                };
                Retail(rim,32.8f,0,false);
                // The four returns and the central slab share edges, with no
                // internal shopfronts or coplanar overlap at the roof level.
                void Slab(float west,float east,float south,float north){
                    Quad(V(west,32.8f,north),V(east,32.8f,north),V(east,32.8f,south),V(west,32.8f,south),0x898f8b,41);
                }
                Slab(-108.43f,-56.03f,-48.65f,103.05f);
                Slab(-56.03f,50.21f,55.25f,103.05f);
                Slab(-56.03f,14.8f,-19.6f,55.25f);
                Slab(-56.03f,-18.8f,-23.14f,-19.6f);
                Slab(14.8f,19.14f,15.9f,55.25f);
                // The stepped serviced apartment wing borders a roof garden.
                Apartments(-94.2f,55.7f,23.1f,90.5f,55.6f,71);
                Apartments(-43.5f,90.1f,78,21.5f,55.6f,77);
                Apartments(-94.15f,69.9f,21.9f,57.8f,75.5f,88);
                Apartments(-64,90.2f,37.5f,20.4f,75.5f,94);
                Box(13,24,75.5f,76.5f,Frame,41,-94.3f,72);
                Rotunda();
                Forecourt();
                Arcade();
                Garden();
            }

            void Garden(){
                // Barrels cover the north and west shopping arcades. Leave
                // uninterrupted walkways around the planted residential terrace.
                for(int axis=0;axis<2;axis++){
                    bool north=axis==0;
                    Vector3 P(float x,float y,float z)=>north?V(x,y,z):V(-z,y,-x);
                    for(int j=0;j<3;j++){
                        float x=1.5f+14.8f*j;
                        var c=P(x,0,83);
                        Box(north?12.3f:22,north?22:12.3f,32.81f,33.27f,0x53646b,41,c.x,c.z);
                        int count=far?4:10;
                        for(int k=0;k<count;k++){
                            Vector3 Edge(float t,float d)=>P(x+5.95f*Mathf.Cos(t),33.29f+2.6f*Mathf.Sin(t),83+d);
                            float a=Pi*k/count,b=Pi*(k+1)/count;
                            var p=Edge(a,-10.6f);var q=Edge(a,10.6f);
                            var r=Edge(b,10.6f);var s=Edge(b,-10.6f);
                            if(north)Pane(p,s,r,q,0x78a5ad);else Pane(p,q,r,s,0x78a5ad);
                            if(far)continue;
                            Beam(p,q,.079f,Frame,41,3);
                            for(int i=-2;i<=2;i++)Beam(Edge(a,i*4.8f),Edge(b,i*4.8f),.087f,Alu,41,3);
                        }
                    }
                }
                Box(45,33,32.81f,33.44f,0xa89c84,34,-42,53);
                Drum(far?16:40,13.5f,13.5f,33.44f,33.66f,0x76947a,34,-42,53,.65f);
                if(far)return;
                for(int i=0;i<20;i++){
                    float a=i*Pi/10;
                    float x=-42+18.5f*Mathf.Cos(a),z=53+12.6f*Mathf.Sin(a);
                    Drum(8,1.41f,1.58f,33.44f,34.14f,Limestone,41,x,z);
                    Beam(V(x,34.1f,z),V(x,36.7f,z),.134f,0x786247,0,4);
                    Ball(x,37.16f,z,1.73f,1.8f,0x475f41,0,5);
                }
            }
            void Arcade(){
                // A paved fan connects the store entrances to the stepped plaza.
                int n=far?18:55;
                Arc(-.824f,.824f,58.5f,23.8f,.12f,.12f,n,0xb1a695,34);
                Arc(-.824f,-.365f,62.5f,57.9f,.1f,.1f,n,Paving,34);
                Arc(.365f,.824f,62.5f,57.9f,.1f,.1f,n,Paving,34);
                for(int s=-1;s<=1;s+=2){
                    float a=s<0?-.94f:.366f,b=s<0?-.366f:.94f;
                    Arc(a,b,41.75f,28.2f,2.18f,2.18f,n,Limestone,34);
                    Arc(a,b,41.75f,41.75f,0,2.18f,n,Paving,34);
                    Arc(a,b,35.8f,28.16f,9.23f,9.23f,n,0xa89b84,41);
                    Arc(a,b,35.8f,35.8f,2.18f,9.23f,n,0x5a7479,18);
                    if(far)continue;
                    for(int i=0;i<4;i++){
                        var p=Rad(54.42f,.13f,s*(.54f+.076f*i));
                        Drum(12,1.7f,1.7f,.12f,.77f,Limestone,41,p.x,p.z);
                        Beam(p,p+U*3.3f,.16f,0x685033,0,5);
                        Ball(p.x,3.98f,p.z,2.35f,2.9f,0x41583a,0,6);
                        Ball(p.x+.75f,4.64f,p.z+.26f,1.95f,1.79f,0x55764e,0,5);
                    }
                    // Sloped translucent transit entrance roofs on either side.
                    for(int i=0;i<8;i++){
                        float t=i/8f,v=(i+1)/8f;
                        Vector3 End(float u,float r)=>Rad(r,1.78f+3.25f*u,s*(.68f+u*.25f));
                        var p=End(t,55);var q=End(t,61);var u0=End(v,55);var v0=End(v,61);
                        if(s>0)Pane(p,u0,v0,q,0x8eadbc);else Pane(p,q,v0,u0,0x8eadbc);
                        Beam(p,q,.122f,Alu,41,4);Beam(p,u0,.115f,Frame,41,4);
                        Beam(q,v0,.115f,Frame,41,4);Beam(q,Y(q,.12f),.091f,Frame,41,3);
                    }
                }
                for(int j=0;j<3;j++){
                    float t=(j-1)*.172f;
                    var p=Rad(30.66f,2.24f,t);
                    if(far){
                        Drum(8,1.63f,1.63f,5.77f,6.02f,Alu,41,p.x,p.z);
                        continue;
                    }
                    Drum(16,1.56f,1.56f,2.22f,2.31f,Frame,41,p.x,p.z);
                    Drum(16,1.66f,1.66f,5.77f,6.02f,Alu,41,p.x,p.z);
                    Beam(p,Y(p,5.78f),.08f,Frame,41,4);
                    for(int i=0;i<4;i++){
                        var q=p+Rad(1.53f,0,t+.4f+Pi*i*.5f);
                        Pane(p,q,Y(q,5.78f),Y(p,5.78f),0x92b2ba);
                        Pane(q,p,Y(p,5.78f),Y(q,5.78f),0x92b2ba);
                        Beam(q,Y(q,5.78f),.046f,Alu,41,4);
                    }
                }
                if(far)return;
                // Two open metal numerals above the principal entrance.
                for(int j=-1;j<=1;j+=2){
                    var c=Rad(30.5f,9.24f,0)+Rad(.78f,0,Pi*.5f)*j;
                    Vector3 Point(float h)=>c+Rad(.66f*Mathf.Cos(h),.66f*Mathf.Sin(h),Pi*.5f);
                    for(int i=0;i<16;i++)Strip(Point(i*Pi/8),Point((i+1)*Pi/8),.073f,0xfff6d9,206);
                    Strip(Point(Pi),c+Rad(.12f,1.66f,Pi*.5f),.073f,0xfff6d9,206);
                }
            }
        }
    }
}

using UnityEngine;

namespace ReCivil {
    public sealed partial class District {
        // Upper ward and Palas stand six metres above the entrance. Sample
        // each bench separately so a ridge under the west end does not lift
        // the lower court another full storey. Footings continues the scarps.
        internal static float SwanRidgeDatum(Grid g,Vector2 centre) {
            float ridge=float.NegativeInfinity;
            var east=new Vector2(.917755f,.397148f);
            var north=new Vector2(-east.y,east.x);
            for(int i=-7;i<=7;i++)for(int j=-2;j<=2;j++){
                int width=i<-1?8:11;
                float level=i<=3?5.55f:0;
                ridge=Mathf.Max(ridge,g.H(centre+east*(i*10)+north*(j*width))-level);
            }
            return ridge;
        }
    }

    public sealed partial class Landmark {
        void BavarianCastle() {
            new SwanCastle(m,World(V(24.5f,0,0)),yaw,factor,far,glass).Draw();
        }

        // Local X follows the main court. Outline and part heights follow
        // OpenStreetMap contributors, castle 221601969, Palas 221599090,
        // gateway 221599096, wards 221599101 / 221599099 (ODbL).
        sealed class SwanCastle : Form {
            readonly bool far;
            readonly Batch glazing;
            const int Lime=0xf0e8d6, Ivory=0xfff7e7, Ashlar=0xcac0ae, Course=0xaea796,
                Base=0xb2aa98, Lip=0xd9cdb5, Roof=0x465668, Rib=0x728190, Eave=0x323b44,
                Shade=0x544c47, Window=0x33404a, Slate=0x52606a, Gilt=0xe5b66a,
                Brick=0xcb6951, BrickShade=0xa74e3b, Paving=0xd2c5ad;

            internal SwanCastle(Batch mesh,Vector3 centre,float angle,float scale,bool distant,Batch glass)
                :base(mesh,centre,angle) { factor=scale; far=distant; glazing=glass; }

            static Vector3 P(float x,float z)=>V(x,0,z);
            static Vector3 Y(Vector3 p,float h){p.y=h;return p;}
            static Vector3 Out(Vector3 a,Vector3 b)=>Vector3.Cross(b-a,Vector3.up).normalized;
            static int Finish(int tone){
                switch(tone){
                    case Lime:case Ivory:return 35;
                    case Slate:case Roof:case Rib:case Eave:return 36;
                    case Brick:case BrickShade:return 37;
                    case Base:return 38;
                    case Gilt:return 39;
                    case Shade:case Window:case 0x50616c:case 0x485967:return 0;
                    default:return 34;
                }
            }
            void Tri(Vector3 a,Vector3 b,Vector3 c,int tone) => m.Tri(World(a),World(b),World(c),tone,Finish(tone));
            void Quad(Vector3 a,Vector3 b,Vector3 c,Vector3 d,int tone) =>
                base.Quad(a,b,c,d,tone,Finish(tone));
            void Face(Vector3 a,Vector3 b,float lo,float hi,int tone) =>
                Quad(Y(a,lo),Y(b,lo),Y(b,hi),Y(a,hi),tone);
            void Block(float x0,float x1,float z0,float z1,float lo,float hi,int tone) {
                var r=Rect(x1-x0,z1-z0,lo,(x0+x1)*.5f,(z0+z1)*.5f);
                for(int i=0;i<4;i++)Face(r[i],r[(i+1)%4],lo,hi,tone);
                Quad(Y(r[0],hi),Y(r[1],hi),Y(r[2],hi),Y(r[3],hi),tone);
            }
            void Strip(Vector3 a,Vector3 b,float y,float h,float depth,int tone){
                var d=Out(a,b)*depth;
                Face(a+d,b+d,y,y+h,tone);
                Quad(Y(a,y+h),Y(a+d,y+h),Y(b+d,y+h),Y(b,y+h),tone);
            }
            void Arch(Vector3 start,Vector3 end,float y,float h,int tone,bool pane=false) {
                float spring=y+h-Mathf.Min((end-start).magnitude*.5f,h*.55f);
                var a=Y(start,y);var b=Y(end,y);var c=Y(end,spring);var d=Y(start,spring);
                if(pane && !far && glazing!=null)glazing.Face(World(a),World(b),World(c),World(d),tone);
                else Quad(a,b,c,d,tone);
                var u=Y(Vector3.Lerp(start,end,.145f),Mathf.Lerp(spring,y+h,.71f));
                var v=Y(Vector3.Lerp(start,end,.855f),u.y);
                Quad(d,c,v,u,tone);
                Tri(u,v,Y((start+end)*.5f,y+h),tone);
            }
            // The upper loggias have paired round heads on a single sill.
            // The window pitch is independent on each straight run of wall.
            void Row(Vector3 a,Vector3 b,int count,float y,float h,float w,bool paired=false,bool ledge=false) {
                var axis=(b-a).normalized;var n=Out(a,b);
                var side=axis*(w*.5f);
                for(int i=0;i<count;i++) {
                    var p=Vector3.Lerp(a,b,(i+.5f)/count)+n*.075f;
                    int tone=i%5==2?0x50616c:Window;
                    if(paired && !far) {
                        Arch(p-side,p-axis*.085f,y,h,tone,true);
                        Arch(p+axis*.085f,p+side,y,h,tone,true);
                    } else if(far)Face(p-side,p+side,y,y+h,tone);
                    else Arch(p-side,p+side,y,h,tone,true);
                    if(!far && (h>=2.58f || !paired && h>=2.4f) && w>=.85f){
                        if(paired){
                            Hood(p-side,p-axis*.085f,y,h,true);
                            Hood(p+axis*.085f,p+side,y,h,true);
                        }else Hood(p-side,p+side,y,h,false);
                    }
                    if(ledge&&!far)Strip(p-side*1.15f,p+side*1.15f,y-.21f,.22f,.15f,Lip);
                }
            }

            // Two individually mitred pitches. Points start on the north-west
            // eave and turn clockwise. The throne wing has a skewed east end.
            void Saddle(Vector3[] p,float baseY,float top,int wall,int seams=0,float hip=0) {
                var a=Y(p[0],baseY);var b=Y(p[1],baseY);var c=Y(p[2],baseY);var d=Y(p[3],baseY);
                var left=Y((a+d)*.5f,top);var right=Y((b+c)*.5f,top);
                var run=(right-left).normalized;
                left+=run*hip;right-=run*hip;
                Quad(a,b,right,left,Roof);Quad(c,d,left,right,Slate);
                Tri(b,c,right,hip>0?Roof:wall);Tri(d,a,left,hip>0?Slate:wall);
                if(far)return;
                Strip(a,b,baseY-.33f,.33f,.23f,Eave);Strip(c,d,baseY-.33f,.33f,.23f,Eave);
                Beam(left,right,.15f,Rib,0,4);
                for(int k=1;k<seams;k++) {
                    var up=Vector3.up*.069f;float t=(float)k/seams;
                    var r=Vector3.Lerp(left,right,t)+up;var s=run*.052f;
                    var f=Vector3.Lerp(a,b,t)+up;var g=Vector3.Lerp(d,c,t)+up;
                    Quad(f-s,f+s,r+s,r-s,Rib);Quad(g+s,g-s,r-s,r+s,Rib);
                }
                if(hip==0){
                    Beam(a,left,.19f,Ashlar,0,4);Beam(d,left,.19f,Ashlar,0,4);
                    Beam(b,right,.19f,Ashlar,0,4);Beam(c,right,.19f,Ashlar,0,4);
                }
            }
            void Hall(float x0,float x1,float z0,float z1,float lo,float eave,float crest,int wall,
                      bool across=false,float hip=0) {
                Block(x0,x1,z0,z1,lo,eave,wall);
                var p=Rect(x1-x0,z1-z0,eave,(x0+x1)*.5f,(z0+z1)*.5f);
                if(across)p=new[]{p[3],p[0],p[1],p[2]};
                Saddle(p,eave,crest,wall,Mathf.CeilToInt((p[1]-p[0]).magnitude*.65f),hip);
            }
            void Tent(Vector3[] ring,Vector3 tip,int tone){
                for(int k=0;k<ring.Length;k++)
                    Tri(ring[k],ring[(k+1)%ring.Length],tip,k%3==1&&tone==Roof?Slate:tone);
            }
            void CourseRing(Vector3 p,int n,float lo,float hi,float r0,float r1,int tone,bool cap=false,float angle=0) {
                Loft(Ring(n,r0,lo,angle,1,p.x,p.z),Ring(n,r1,hi,angle,1,p.x,p.z),tone,Finish(tone),cap);
            }
            void Pinnacle(Vector3 p,float start,float end,float r) {
                if(far){Tent(Ring(5,r,start,0,1,p.x,p.z),Y(p,end),Gilt);return;}
                float middle=Mathf.Lerp(start,end,.42f);
                CourseRing(p,6,start,middle,r*.65f,r,Gilt);
                Tent(Ring(6,r,middle,0,1,p.x,p.z),Y(p,end),Gilt);
            }
            void Conical(Vector3 p,int n,float r,float baseY,float tip) {
                float knee=Mathf.Lerp(baseY,tip,.17f), peak=tip-(tip-baseY)*.095f;
                CourseRing(p,n,baseY-.25f,baseY,r*.95f,r,Eave,true);
                CourseRing(p,n,baseY,knee,r,r*.73f,Roof);
                if(!far && r>=2.5f)CourseRing(p,n,baseY-.43f,baseY-.23f,r*.89f,r*1.02f,Lip);
                Tent(Ring(n,r*.73f,knee,0,1,p.x,p.z),Y(p,peak),Roof);
                if(!far&&r>2.5f)for(int j=0;j<n;j+=2) {
                    var u=Polar(1,0,-j*2*Mathf.PI/n);
                    var v=Vector3.Cross(u,Vector3.up)*.048f;
                    var foot=Y(p+u*(r*.73f+.035f),knee);
                    Tri(foot+v,foot-v,Y(p,peak)+u*.04f,Rib);
                }
                Pinnacle(p,peak-.22f,tip,r*.065f);
            }
            void DrumWindows(Vector3 p,int n,float r,float y,float h,float w,int stride=1,float angle=0) {
                var ring=Ring(n,r,0,angle,1,p.x,p.z);
                for(int i=0;i<n;i+=stride)Row(ring[i],ring[(i+1)%n],1,y,h,w);
            }
            void Battlements(Vector3 a,Vector3 b,int count,float y,float rise,float depth,int tone) {
                float w=(b-a).magnitude/count*.54f;
                float angle=Mathf.Atan2(b.z-a.z,b.x-a.x);
                for(int i=0;i<count;i++){
                    var p=Vector3.Lerp(a,b,(i+.5f)/count);
                    Box(w,depth,y-.08f,y+rise,tone,Finish(tone),p.x,p.z,angle);
                }
            }

            // The plane behind the arcade is set back from the masonry. Each
            // opening has two jamb returns, a sloped sill, a curved soffit and
            // a separate course of radial stones under the spandrel.
            void Arcade(Vector3 a,Vector3 b,int bays,int lights,float bottom,float top,
                        float sill,float height,float aperture,float depth,int wall=Lime){
                if(far){Row(a,b,bays,sill,height*.84f,aperture*.82f,lights>1);return;}
                var axis=(b-a).normalized;var n=Out(a,b);
                float pitch=(b-a).magnitude/bays;
                float radius=Mathf.Min(aperture*.5f,pitch*.416f);
                float outer=radius+Mathf.Min(.18f,pitch*.064f);
                float spring=sill+height-radius;
                var lip=n*depth;
                Face(a+lip,b+lip,bottom,sill,Lip);
                Face(a,a+lip,bottom,top,wall);Face(b+lip,b,bottom,top,wall);
                Quad(Y(a+lip,top),Y(b+lip,top),Y(b,top),Y(a,top),Ivory);
                for(int j=0;j<bays;j++){
                    var c=a+axis*((j+.5f)*pitch);var front=c+lip;
                    var left=front-axis*radius;var right=front+axis*radius;
                    var ll=front-axis*outer;var rr=front+axis*outer;
                    Face(front-axis*(pitch*.5f),ll,sill,top,wall);
                    Face(rr,front+axis*(pitch*.5f),sill,top,wall);
                    Face(ll,left,sill,spring,Ashlar);Face(right,rr,sill,spring,Ashlar);
                    Face(left,left-lip,sill,spring,Course);Face(right-lip,right,sill,spring,Course);
                    Quad(Y(left,sill),Y(right,sill),Y(right-lip,sill+.075f),Y(left-lip,sill+.075f),Ivory);
                    const int arch=8;
                    var prev=Y(left,spring);var edge=Y(ll,spring);
                    for(int i=1;i<=arch;i++){
                        float t=i*Mathf.PI/arch;
                        var radial=Vector3.up*Mathf.Sin(t)-axis*Mathf.Cos(t);
                        var p=Y(front,spring)+radial*radius;
                        var q=Y(front,spring)+radial*outer;
                        Quad(p,prev,prev-lip,p-lip,Course);
                        Quad(prev,p,q,edge,i%3==1?Ivory:Lip);
                        Quad(edge,q,Y(q,top),Y(edge,top),wall);
                        prev=p;edge=q;
                    }
                    // Rounded subsidiary lights are separated by pale shafts.
                    float pitchLight=2*radius/lights;
                    float half=pitchLight*.405f;
                    float y=sill+.09f;
                    float h=spring-y+radius*(lights==1?.91f:.34f);
                    for(int k=0;k<lights;k++){
                        var p=c+axis*(-radius+pitchLight*(k+.5f))+n*.045f;
                        Arch(p-axis*half,p+axis*half,y,h,(k+j)%4==0?0x485967:Window,true);
                        if(k==0)continue;
                        var stem=p-axis*(pitchLight*.5f)+n*(depth*.26f);
                        float r=Mathf.Min(.102f,pitchLight*.093f);
                        Beam(Y(stem,y),Y(stem,spring+.09f),r,Ivory,34,5);
                        Beam(Y(stem,spring-.12f),Y(stem,spring+.09f),r*1.53f,Lip,34,5);
                    }
                    Strip(left-axis*.09f,right+axis*.09f,sill-.16f,.16f,.105f,Ivory);
                }
            }
            // A bevel with a recessed light and a raised outer hood. Narrow
            // slits are left plain, as on the stair towers.
            void Hood(Vector3 a,Vector3 b,float y,float h,bool paired){
                var axis=(b-a).normalized;var n=Out(a,b);
                float r=(b-a).magnitude*.5f;
                float thick=paired?.078f:Mathf.Min(.154f,r*.32f);
                float spring=y+h-Mathf.Min(r,h*.55f);
                var centre=Y((a+b)*.5f,spring);
                var rise=n*Mathf.Min(.205f,.32f*r);
                var p=Y(a,y);var q=p-axis*thick+rise;
                for(int i=0;i<=5;i++){
                    float t=Mathf.Min(i,4)*Mathf.PI*.25f;
                    var radial=Vector3.up*Mathf.Sin(t)-axis*Mathf.Cos(t);
                    var inner=centre+radial*r;
                    var rim=centre+radial*(r+thick)+rise;
                    if(i==5){inner=Y(inner,y);rim=Y(rim,y);}
                    Quad(p,inner,rim,q,i==0 || i==5?Course:Ashlar);
                    Quad(q,rim,rim-rise-n*.11f,q-rise-n*.11f,i==0 || i==5?Lip:Ivory);
                    p=inner;q=rim;
                }
            }
            void Brackets(Vector3 a,Vector3 b,int count,float y,float drop,float projection){
                var n=Out(a,b);var side=(b-a).normalized*.165f;
                for(int i=0;i<count;i++){
                    var p=Vector3.Lerp(a,b,(i+.5f)/count);
                    var toe=Y(p,y-drop);var knee=Y(p+n*(projection*.54f),y-drop*.43f);
                    var top=Y(p+n*projection,y);
                    Quad(toe-side,toe+side,knee+side,knee-side,Ashlar);
                    Quad(knee-side,knee+side,top+side,top-side,Lip);
                    Tri(toe-side,knee-side,Y(toe-side,y),Ivory);
                    Tri(knee-side,top-side,Y(toe-side,y),Ivory);
                    Tri(knee+side,toe+side,Y(toe+side,y),Ivory);
                    Tri(top+side,knee+side,Y(toe+side,y),Ivory);
                }
            }
            void Balcony(Vector3 a,Vector3 b,float y,float depth,int count){
                var n=Out(a,b);var out0=a+n*depth;var out1=b+n*depth;
                Face(a,out0,y-.39f,y+.71f,Ashlar);Face(out1,b,y-.39f,y+.71f,Ashlar);
                Face(out0,out1,y-.39f,y+.71f,Lip);
                Quad(Y(out0,y),Y(out1,y),Y(b,y),Y(a,y),Course);
                Strip(out0,out1,y+.65f,.17f,.14f,Ivory);
                Strip(out0,out1,y-.42f,.22f,.17f,Ashlar);
                if(far)return;
                Brackets(a,b,count,y-.36f,1.41f,depth);
                Row(out0,out1,count*2,y+.065f,.46f,.26f);
            }
            // Palace Department photos of the upper court show triple lights,
            // a stone balcony, a stair door on the north side and blind arcading
            // climbing the gable. Preserve the landing axis at local Z 9.3 m.
            void CourtFront(){
                var a=P(-36.5f,10.36f);var b=P(-36.5f,-3.06f);
                var n=Out(a,b);
                Row(P(-36.5f,7.27f),P(-36.5f,-2.84f),3,7.54f,2.09f,1.73f,true);
                Row(P(-36.5f,7.27f),P(-36.5f,-2.84f),3,11.48f,2.2f,1.73f,true);
                var door=P(-36.46f,9.3f);
                var dz=Vector3.forward;
                Arch(door+dz*1.08f,door-dz*1.08f,10.43f,3.33f,0x6c4131);
                Hood(door+dz*1.08f,door-dz*1.08f,10.43f,3.33f,false);
                Arcade(a,b,3,3,14.36f,20.02f,15.1f,4.19f,3.34f,.39f);
                Arcade(a,b,3,3,20.02f,25.52f,20.65f,4.11f,3.34f,.42f);
                var left=P(-36.5f,6.16f);var right=P(-36.5f,1.14f);
                Arcade(left,right,1,3,25.56f,30.79f,26.11f,4.15f,3.99f,.35f);
                Balcony(left,right,26.06f,1.38f,5);
                Arcade(P(-36.5f,7.24f),P(-36.5f,.06f),2,2,31.42f,35.93f,31.98f,3.59f,2.8f,.24f);
                if(far)return;
                Strip(a+n*.42f,b+n*.42f,19.91f,.26f,.22f,Lip);
                Strip(a+n*.42f,b+n*.42f,25.24f,.26f,.29f,Ashlar);
                Strip(door+dz*1.41f,door-dz*1.41f,13.99f,.22f,.43f,Lip);
                for(int side=-1;side<=1;side+=2){
                    var shaft=door+dz*(side*1.28f)+n*.19f;
                    CourseRing(shaft,7,10.37f,10.76f,.25f,.19f,Ashlar);
                    CourseRing(shaft,7,10.76f,13.31f,.17f,.17f,Ivory);
                    CourseRing(shaft,7,13.31f,13.59f,.16f,.24f,Gilt);
                    var hinge=door+dz*(side*.63f)+n*.028f;
                    for(int j=0;j<2;j++)Face(hinge+dz*.33f,hinge-dz*.33f,11.04f+j*1.31f,11.15f+j*1.31f,Eave);
                }
                var seam=door+n*.019f;
                Face(seam+dz*.033f,seam-dz*.033f,10.47f,13.7f,Shade);
                for(int k=-1;k<=1;k+=2) {
                    // A pair of sienna and gold heraldic panels flank the loggia.
                    var p=P(-36.425f,3.65f+k*4.46f);
                    var e=dz*1.18f;
                    var bottom=Y(p,28.36f);
                    Tri(Y(p+e,31.51f),bottom,Y(p-e,31.51f),0xa5513d);
                    Tri(Y(p+e*.73f,31.24f)+n*.018f,Y(p,29.02f)+n*.018f,Y(p-e*.73f,31.24f)+n*.018f,Gilt);
                    // A red mantle surrounds each blue-and-white lozenge shield.
                    var centre=Y(p,30.5f)+n*.03f;
                    for(int j=-1;j<=1;j++){
                        var q=centre+dz*(j*.32f)-Vector3.up*(Mathf.Abs(j)*.14f);
                        Quad(q+dz*.17f,q-Vector3.up*.56f,q-dz*.17f,q+Vector3.up*.56f,j==0?Ivory:0x47708b);
                    }
                    for(int side=-1;side<=1;side+=2){
                        var wing=Y(p+dz*(side*.78f),31.19f);
                        var scroll=Y(p+dz*(side*1.24f),32.65f);
                        Beam(wing,scroll,.16f,0xac503a,35,5);
                        Beam(scroll,Y(p+dz*(side*.65f),33.38f),.126f,Gilt,39,5);
                        Beam(Y(p+dz*(side*1.17f),31.61f),Y(p+dz*(side*1.33f),29),.19f,0xb86345,35,5);
                    }
                    for(int j=0;j<5;j++){
                        float z=3.65f+k*(.58f+j*1.02f);
                        float baseY=40.87f-j*1.54f;
                        var q=P(-36.445f,z);
                        Arch(q+dz*.42f,q-dz*.42f,baseY,1.06f,Course);
                        Arch(q+dz*.33f+n*.04f,q-dz*.33f+n*.04f,baseY,.9f,Ivory);
                    }
                }
                var eye=V(-36.39f,37.67f,3.65f);
                for(int i=0;i<12;i++){
                    float t=i*Mathf.PI/6,u=(i+1)*Mathf.PI/6;
                    var v=dz*Mathf.Cos(t)+Vector3.up*Mathf.Sin(t);
                    var w=dz*Mathf.Cos(u)+Vector3.up*Mathf.Sin(u);
                    Tri(eye,eye+w*.45f,eye+v*.45f,Window);
                    Quad(eye+v*.45f,eye+w*.45f,eye+w*.68f+n*.12f,eye+v*.68f+n*.12f,Ivory);
                }
            }

            void SpiralTowers(){
                // Octagonal lower stair with flared viewing galleries, cylindrical
                // upper flights and a crown of four roofed lookout turrets.
                var p=P(-74.15f,15.15f);int n=far?10:18;
                const float a=.20f;
                CourseRing(p,8,-1,3.6f,4.35f,4.2f,Base,false,a);
                CourseRing(p,8,3.6f,35.3f,4.2f,4.05f,Lime,false,a);
                CourseRing(p,8,35.3f,37.1f,4.05f,4.85f,Ashlar,false,a);
                CourseRing(p,8,37.1f,38.2f,4.85f,4.85f,Ivory,true,a);
                CourseRing(p,n,38.16f,44.3f,3.17f,3.17f,Lime);
                CourseRing(p,n,44.3f,45.9f,3.17f,3.93f,Ashlar);
                CourseRing(p,n,45.9f,46.75f,3.93f,3.93f,Ivory,true);
                CourseRing(p,n,46.73f,51.6f,3.02f,3.02f,Lime);
                if(!far){
                    CourseRing(p,n,44.17f,44.43f,3.21f,3.52f,Lip);
                    CourseRing(p,n,46.62f,46.9f,4.04f,4.04f,Lip,true);
                    var gallery=Ring(n,3.94f,0,0,1,p.x,p.z);
                    for(int j=0;j<n;j++){
                        var x=gallery[j];var y=gallery[(j+1)%n];
                        Brackets(x,y,1,46.54f,.72f,.21f);
                        Row(x,y,1,45.94f,.5f,.65f);
                    }
                }
                CourseRing(p,n,51.6f,52.9f,3.02f,3.57f,Ashlar,true);
                Conical(p,n,3.65f,52.9f,65);
                DrumWindows(p,8,4.17f,27.4f,2.1f,.78f,2,a);
                DrumWindows(p,n,3.02f,48.3f,2.14f,.69f,2);
                if(!far) {
                    var face=Ring(8,4.18f,0,a,1,p.x,p.z);
                    for(int i=0;i<8;i++) {
                        var u=Polar(1,0,a-i*Mathf.PI*.25f);
                        var point=p+u*4.05f;
                        Beam(Y(point,4.3f),Y(point,35.5f),.15f,Ivory,0,4);
                        for(int k=0;k<3;k++) {
                            var v=Polar(1,0,a-(i+(k+.5f)/3)*Mathf.PI*.25f);
                            Beam(Y(p+v*3.82f,35.13f),Y(p+v*4.62f,37.18f),.18f,Ivory,0,4);
                        }
                        if(i>4)continue;
                        for(int j=0;j<3;j++)Row(face[i],face[i+1],1,7.7f+6.2f*j+i*.8f,1.67f,.63f);
                    }
                    DrumWindows(p,n,3.17f,40.5f,1.35f,.55f,3);
                    DrumWindows(p,n,3.55f,44.97f,.88f,.53f);
                    DrumWindows(p,8,4.87f,37.27f,.63f,1.18f,1,a);
                }
                for(int i=0;i<4;i++){
                    var q=p+Polar(2.84f,0,.42f+i*Mathf.PI/2);
                    CourseRing(q,far?5:8,51.1f,55.8f,.57f,.51f,Ivory);
                    Conical(q,far?5:8,.76f,55.8f,i==2?61:59.2f);
                }

                // The shorter round stair faces the Pollat gorge.
                var s=P(-67.55f,-6.35f);
                CourseRing(s,n,-1.45f,4.4f,3.23f,3.04f,Base);
                CourseRing(s,n,4.4f,33.4f,3.04f,2.84f,Lime);
                CourseRing(s,n,33.4f,34.5f,2.84f,3.4f,Ashlar,true);
                CourseRing(s,n,34.5f,40.7f,2.82f,2.82f,Ivory);
                CourseRing(s,n,40.7f,42,2.82f,3.35f,Lip);
                Conical(s,n,3.58f,42,52);
                DrumWindows(s,n,2.82f,37.2f,2.08f,.74f,2);
                if(!far){
                    for(int i=0;i<5;i++)DrumWindows(s,n,3.04f-i*.04f,7+5.3f*i,1.7f,.63f,4,i*.36f);
                    DrumWindows(s,n,3.24f,41.34f,.48f,.51f);
                    var rim=Ring(13,3.27f,0,0,1,s.x,s.z);
                    for(int i=0;i<13;i++)Battlements(rim[i],rim[(i+1)%13],1,41.97f,.79f,.43f,Ivory);
                }
            }

            void CornerSpire(Vector3 p,float lo,float r,float eave,float top){
                int n=far?6:10;
                CourseRing(p,n,lo,lo+1.1f,r*.54f,r,Lip);
                CourseRing(p,n,lo+1.1f,eave-.74f,r,r,Ivory);
                CourseRing(p,n,eave-.74f,eave,r,r*1.22f,Ashlar,true);
                if(!far){
                    DrumWindows(p,n,r,eave-3,1.44f,r*.5f,2);
                    CourseRing(p,n,lo+1.12f,lo+1.41f,r*1.11f,r*1.11f,Ashlar);
                    CourseRing(p,n,eave-.83f,eave-.66f,r,r*1.15f,Lip);
                }
                Conical(p,n,r*1.34f,eave,top);
            }
            void PalaceWindows(Vector3 a,Vector3 b,int bays,float y,bool gallery){
                Row(a,b,bays,y+1.45f,2.24f,.89f);
                Row(a,b,bays,y+6.45f,2.42f,1.12f,false,true);
                Row(a,b,bays,y+11.4f,2.65f,gallery?1.7f:1.2f,gallery);
                Strip(a,b,y+15.8f,.38f,.23f,Lip);
                Strip(a,b,y+22,.47f,.24f,Ashlar);
                if(gallery)Arcade(a,b,bays,2,y+16.18f,y+22,y+17.16f,3.98f,2.53f,.29f);
                else Row(a,b,bays,y+17.2f,3.43f,1.33f,false,true);
                Arcade(a,b,bays,gallery?3:2,y+22.47f,y+27.86f,y+23.18f,4.21f,2.59f,.36f);
                if(!far)Brackets(a,b,bays*2,y+28.12f,.6f,.34f);
            }

            void RoofLights(Vector3 a,Vector3 b,Vector3 left,Vector3 right,float low,float high,int count) {
                var u=(b-a).normalized;
                var n=Out(a,b);
                for(int j=0;j<2;j++)for(int k=0;k<count;k++){
                    float t=(k+.52f)/count;
                    float f=.2f+j*.36f;
                    var p=Vector3.Lerp(Vector3.Lerp(a,b,t),Vector3.Lerp(left,right,t),f);
                    var q=p-n*2.24f;
                    float y=Mathf.Lerp(low,high,f)-.14f;
                    var l=Y(p-u*.61f,y);var r=Y(p+u*.61f,y);var tip=Y(p,y+2.34f);
                    var l1=Y(l,y+1.71f);var r1=Y(r,y+1.71f);
                    var c=Y(q,y+2.34f);
                    Quad(l,r,r1,l1,0xca9356);Tri(l1,r1,tip,0xdfac68);
                    Quad(l1,tip,c,l1-n*2.24f,Slate);
                    Quad(tip,r1,r1-n*2.24f,c,Roof);
                    Tri(l,l1,l1-n*2.24f,Eave);Tri(r1,r,r1-n*2.24f,Eave);
                    Row(p-u*.57f,p+u*.57f,1,y+.34f,1.29f,.61f);
                    Beam(tip,tip+Vector3.up*.48f,.06f,Gilt,39,4);
                }
            }

            void Palas() {
                var west=new[]{P(-94.3f,9.4f),P(-69.76f,14.43f),P(-69.76f,-7.8f),P(-89.7f,-12.1f)};
                for(int i=0;i<4;i++){
                    var start=west[i];var endPoint=west[(i+1)%4];
                    Face(start,endPoint,-1.5f,5.1f,Base);
                    Face(start,endPoint,5.1f,34,Lime);
                    Strip(start,endPoint,4.78f,.48f,.32f,Ashlar);
                    if(i!=1)PalaceWindows(start,endPoint,i==0?6:(i==2?5:4),5.08f,i!=0);
                }
                Saddle(west,34,46,Lime,16);
                // Stacked five-bay loggias on corbels below the west gable.
                var along=(west[0]-west[3]).normalized;
                var n=Out(west[3],west[0]);var mid=(west[3]+west[0])*.5f;
                var left=mid-along*5.46f;var right=mid+along*5.46f;
                var front=left+n*1.46f;var end=right+n*1.46f;
                Quad(Y(left,12.25f),Y(right,12.25f),Y(end,14.78f),Y(front,14.78f),Ashlar);
                Face(front,end,14.78f,26.89f,0xe2c89f);
                Face(left,front,14.78f,26.89f,Lime);Face(end,right,14.78f,26.89f,Lime);
                Tri(Y(left,12.25f),Y(front,14.78f),Y(left,14.78f),Lip);
                Tri(Y(end,14.78f),Y(right,12.25f),Y(right,14.78f),Lip);
                Quad(Y(front,26.89f),Y(end,26.89f),Y(right,28.05f),Y(left,28.05f),Roof);
                Tri(Y(front,26.89f),Y(left,28.05f),Y(left,26.89f),Lime);
                Tri(Y(end,26.89f),Y(right,26.89f),Y(right,28.05f),Lime);
                for(int k=0;k<2;k++){
                    float y=15.5f+5.67f*k;
                    Arcade(front,end,5,1,y-.28f,y+4.94f,y,4.24f,1.73f,.51f,0xe5c49b);
                    Row(left,front,1,y,4.26f,.88f);Row(end,right,1,y,4.26f,.88f);
                    Strip(front,end,y-.9f,.52f,.36f,Ashlar);
                    Strip(front,end,y-.32f,.22f,.39f,Ivory);
                    if(far)continue;
                    for(int i=1;i<5;i++){
                        var stem=Vector3.Lerp(front,end,i*.2f)+n*.56f;
                        Beam(Y(stem,y),Y(stem,y+3.59f),.16f,Ivory,0,5);
                        Beam(Y(stem,y+3.39f),Y(stem,y+3.71f),.26f,Lip,0,5);
                    }
                }
                if(!far){
                    for(int i=0;i<6;i++){
                        var foot=Vector3.Lerp(left,right,(i+.5f)/6);
                        Beam(Y(foot,12.04f),Y(foot+n*1.68f,14.88f),.4f,Lip,0,4);
                    }
                    // Recessed round arches step up each side of the west gable.
                    for(int i=-3;i<=3;i++){
                        float y=42.09f-Mathf.Abs(i)*2.3f;
                        var off=mid+along*(i*2.25f)+n*.075f;
                        Arch(off-along*.96f,off+along*.96f,y-1.6f,1.55f,Course);
                        Arch(off-along*.75f+n*.044f,off+along*.75f+n*.044f,y-1.6f,1.3f,Lime);
                    }
                    Row(mid-along*1.73f,mid+along*1.73f,3,36.41f,2.83f,.69f);
                    Strip(west[3],west[0],33.1f,.47f,.38f,Ashlar);
                }
                CornerSpire(west[0],30.11f,.95f,35.49f,40.33f);
                CornerSpire(west[3],30.11f,.95f,35.49f,40.33f);
                Pinnacle(mid,45.8f,48.4f,.24f);
                if(!far){
                    RoofLights(west[0],west[1],mid,(west[1]+west[2])*.5f,34,46,3);
                    RoofLights(west[2],west[3],(west[1]+west[2])*.5f,mid,34,46,3);
                }

                Block(-70,-36.5f,-3.9f,11.2f,-1.46f,4.94f,Base);
                Hall(-70,-36.5f,-3.9f,11.2f,4.94f,33,45,Lime);
                PalaceWindows(P(-65.7f,11.2f),P(-51.9f,11.2f),4,5,false);
                PalaceWindows(P(-66.35f,-3.9f),P(-68.65f,-3.9f),1,5,false);
                PalaceWindows(P(-37.1f,-3.9f),P(-65.8f,-3.9f),8,5,true);
                Hall(-70.1f,-65.55f,10.73f,14.5f,-1,33,36,Lime,true,1.06f);
                Hall(-51.9f,-47.5f,9.74f,17.33f,-1,33.2f,39,Lime,true,1.15f);
                PalaceWindows(P(-51.9f,17.33f),P(-47.5f,17.33f),1,5,true);
                if(!far)PalaceWindows(P(-70.1f,14.5f),P(-65.55f,14.5f),1,5,false);
                // Arrow lights on the cheeks of the two north oriels.
                if(!far)for(int i=0;i<4;i++) {
                    Row(P(-51.9f,11.22f),P(-51.9f,17.33f),2,7.52f+i*6.29f,2.39f,.83f);
                    Row(P(-47.5f,17.33f),P(-47.5f,15.01f),1,7.52f+i*6.29f,2.39f,.8f);
                }
                // Winter garden and a much lower, terraced southern service wing.
                Block(-47.5f,-38.5f,11.16f,15.02f,-1,28,Lime);
                Tri(V(-38.5f,28,15.02f),V(-38.5f,28,11.2f),V(-38.5f,29,11.2f),Lime);
                Quad(V(-47.5f,28,15.02f),V(-38.5f,28,15.02f),V(-38.5f,29,11.2f),V(-47.5f,29,11.2f),Slate);
                Row(P(-47.5f,15.02f),P(-38.5f,15.02f),5,23.35f,4.26f,1.49f,false,true);
                for(int i=0;i<3;i++)Row(P(-47.5f,15.02f),P(-38.5f,15.02f),3,8.4f+4.6f*i,2.35f,1.65f,true);
                Block(-51.8f,-41.1f,-7.8f,-3.89f,-1.4f,18,Ashlar);
                Quad(V(-41.1f,18,-7.8f),V(-51.8f,18,-7.8f),V(-51.8f,20,-3.9f),V(-41.1f,20,-3.9f),Roof);
                Tri(V(-41.1f,18,-3.9f),V(-41.1f,18,-7.8f),V(-41.1f,20,-3.9f),Lime);
                Tri(V(-51.8f,18,-7.8f),V(-51.8f,18,-3.9f),V(-51.8f,20,-3.9f),Lime);
                for(int i=0;i<3;i++)Row(P(-41.1f,-7.8f),P(-51.8f,-7.8f),4,5.72f+4.1f*i,2.63f,1.47f,i==2);
                CourtFront();
                Balcony(P(-41.64f,-3.9f),P(-47.32f,-3.9f),22.29f,1.39f,5);
                if(!far) {
                    Row(P(-41.1f,-3.93f),P(-41.1f,-7.8f),1,10.17f,3.29f,1.79f,true);
                    Row(P(-51.8f,-7.8f),P(-51.8f,-3.93f),1,10.17f,3.29f,1.79f,true);
                    RoofLights(P(-70,11.2f),P(-36.5f,11.2f),P(-70,3.65f),P(-36.5f,3.65f),33,45,5);
                    RoofLights(P(-36.5f,-3.9f),P(-70,-3.9f),P(-36.5f,3.65f),P(-70,3.65f),33,45,5);
                    for(int i=0;i<3;i++){
                        float x=-64+i*10.5f;
                        Block(x-.63f,x+.63f,1.5f,2.9f,41.3f,46.1f,Lip);
                        Block(x-.8f,x+.8f,1.36f,3.04f,46.08f,46.46f,Ashlar);
                    }
                }
                Pinnacle(P(-36.52f,3.65f),44.7f,47.1f,.22f);
                CornerSpire(P(-36.7f,11.1f),23.7f,.98f,33.47f,39);
                CornerSpire(P(-36.6f,-3.6f),23.7f,.98f,33.47f,39);
                SpiralTowers();
            }

            void CourtyardTower(){
                // The square battlement carries a much narrower round lookout.
                const float x=12.82f,z=14.59f;
                Block(8.3f,17.34f,9.93f,19.25f,-1.28f,6.43f,Base);
                Block(8.3f,17.34f,9.93f,19.25f,6.42f,27.74f,Lime);
                Loft(Rect(9.04f,9.32f,27.74f,x,z),Rect(10.61f,10.72f,31.3f,x,z),Lip,0,false);
                Box(10.61f,10.72f,31.3f,32.87f,Ivory,0,x,z);
                Box(10.96f,11.05f,32.77f,33.1f,Slate,36,x,z);
                if(!far){
                    var edge=Rect(10.47f,10.52f,0,x,z);
                    for(int i=0;i<4;i++){
                        var start=edge[i];var end=edge[(i+1)%4];
                        Battlements(start,end,6,33.09f,.71f,.47f,Ivory);
                        Brackets(start,end,6,32.77f,.52f,.26f);
                    }
                }
                var r=Rect(9.04f,9.32f,0,x,z);
                for(int i=0;i<4;i++){
                    var a=r[i];var b=r[(i+1)%4];
                    var d=Out(a,b);
                    Row(a,b,2,11.2f,2.25f,1.47f,true,true);
                    Strip(a,b,14.55f,.28f,.12f,Course);
                    for(int k=0;k<3;k++){
                        float t=.31f+k*.19f;
                        var q=Vector3.Lerp(a,b,t);
                        Row(q+(a-b)*.09f,q+(b-a)*.09f,1,16.31f+3.68f*k,1.36f,.47f);
                        // Deep shafts flare out under the overhanging parapet.
                        var u=(b-a)*.108f;
                        var o=Vector3.Lerp(a,b,(k+.5f)/3);
                        Quad(Y(o-u+d*.16f,28),Y(o+u+d*.16f,28),Y(o+u+d*.83f,30.39f),Y(o-u+d*.83f,30.39f),Shade);
                        Tri(Y(o-u+d*.83f,30.39f),Y(o+u+d*.83f,30.39f),Y(o+d*.94f,31.31f),Shade);
                        if(!far)Beam(Y(o-u+d*.1f,27.64f),Y(o-u+d*.81f,31.44f),.24f,Ivory,0,4);
                    }
                }
                var p=P(x,z);int sides=far?10:18;
                CourseRing(p,sides,33.05f,36.9f,3.38f,3.38f,Lime);
                CourseRing(p,sides,36.9f,38.23f,3.38f,4.07f,Ashlar);
                CourseRing(p,sides,38.23f,40.31f,4.07f,4.07f,Ivory);
                DrumWindows(p,sides,4.07f,38.62f,1.48f,.77f,2);
                if(!far)DrumWindows(p,sides,3.38f,34.45f,1.04f,.52f,3);
                Conical(p,sides,4.52f,40.31f,45);
            }
            void NorthRange(){
                // Covered gallery between the royal apartments and the square tower.
                Hall(-38.5f,8.36f,11.11f,15.03f,-1.39f,17,19,Lime);
                var a=P(7.99f,11.11f);var b=P(-36.5f,11.11f);
                Arcade(a,b,14,2,11.82f,16.84f,12.5f,3.94f,2.58f,.56f);
                if(!far){
                    Arcade(a,b,12,1,6.03f,11.62f,6.86f,4.21f,2.92f,.42f);
                    Strip(a+Out(a,b)*.51f,b+Out(a,b)*.51f,11.52f,.36f,.29f,Ashlar);
                }
                Row(P(-7.1f,15.03f),P(8.29f,15.03f),6,12.46f,3.44f,2.11f,true);
                Hall(-33.67f,-27.4f,14.97f,20.1f,-1,17.27f,19,Lime,true,.78f);
                Hall(-27.4f,-23.69f,14.95f,22.7f,-1.23f,23.64f,26.5f,Ashlar,true,1.06f);
                Hall(-23.73f,-13.68f,14.76f,24.1f,-1.6f,27,31,Lime,true);
                Hall(-13.7f,-7.11f,14.93f,19.63f,-1.37f,23.89f,26.5f,Lime,false,1.15f);
                for(int j=0;j<=3;j++){
                    Row(P(-23.73f,24.1f),P(-13.68f,24.1f),3,5.95f+j*5.45f,2.89f,1.82f,j>=2,true);
                    if(j<3) {
                        Row(P(-27.4f,22.7f),P(-23.7f,22.7f),1,6+j*6,2.5f,1.42f);
                        Row(P(-13.7f,19.63f),P(-7.11f,19.63f),2,6+j*6,2.5f,1.55f,true);
                        Row(P(-7.11f,19.63f),P(-7.11f,15.03f),1,6+j*6,2.5f,1.55f,true);
                        Row(P(-33.67f,20.1f),P(-27.4f,20.1f),2,3.4f+j*4.57f,2.17f,1.34f);
                    }
                }
                Row(P(-21.7f,24.1f),P(-15.71f,24.1f),2,27.18f,1.75f,.89f);
                // Several facades here are visible only from the courtyards.
                Row(P(-13.68f,14.76f),P(-23.73f,14.76f),3,21.34f,3.4f,2.39f,true,true);
                Row(P(-15.71f,14.76f),P(-21.7f,14.76f),2,27.18f,1.75f,.89f);
                Row(P(-27.4f,15.01f),P(-27.4f,22.7f),2,19.51f,2.71f,1.87f,true,true);
                Row(P(-13.68f,24.1f),P(-13.68f,15.06f),3,23.11f,2.5f,1.56f,true,true);
                Row(P(-33.67f,15.1f),P(-33.67f,20.1f),1,10.46f,3.45f,1.75f,true);
                Row(P(-7.11f,15.03f),P(8.29f,15.03f),4,5.03f,2.36f,.73f);
                Row(P(17.34f,18.04f),P(35.16f,18.04f),4,2.57f,2.23f,.69f);
                if(!far){
                    for(int j=0;j<2;j++){
                        float z=24.13f;
                        Strip(P(-23.73f,z),P(-13.68f,z),16.1f+j*5.25f,.32f,.28f,Lip);
                    }
                    CornerSpire(P(-23.52f,23.97f),22.81f,.64f,27.22f,30.15f);
                    CornerSpire(P(-13.94f,23.97f),22.81f,.64f,27.22f,30.15f);
                }
                var u=P(-12.26f,21.07f);int n=far?8:12;
                CourseRing(u,n,-1,30.11f,2.16f,2.04f,Lime);
                CourseRing(u,n,30.11f,31.63f,2.04f,2.38f,Ashlar);
                CourseRing(u,n,31.63f,32.84f,2.38f,2.38f,Ivory);
                Conical(u,n,2.66f,32.84f,36);
                if(!far)for(int j=0;j<4;j++)DrumWindows(u,n,2.18f,8.47f+5.8f*j,1.48f,.53f,3,.4f*j);
                CourtyardTower();
                Hall(17.31f,35.27f,14.82f,18.04f,-1,12,14,Lime);
                Row(P(35.16f,14.82f),P(17.34f,14.82f),7,7.4f,3.9f,1.89f);
                Row(P(17.34f,18.04f),P(35.16f,18.04f),7,7.4f,3.9f,1.89f);
            }
            void Bower(){
                // Offset cross gable, polygonal south oriel and the small
                // pyramidal corner turret at the uphill end of the Bower.
                Hall(-41.12f,-34.3f,-12.53f,-7.77f,-1.15f,10,12,Ashlar,false,.87f);
                Hall(-34.35f,-12.18f,-15.26f,-7.82f,-1,13.03f,18,Lime);
                Hall(-20.17f,-10.53f,-17.51f,-12.33f,-1,13.12f,17.66f,Lime);
                Hall(-25.43f,-20.08f,-17.59f,-6.52f,-1.25f,13.49f,18.59f,Ivory,true);
                var bay=new[]{P(-20.08f,-17.5f),P(-20.08f,-18.59f),P(-21.61f,-20.04f),
                             P(-24.16f,-20.04f),P(-25.48f,-18.64f),P(-25.43f,-17.5f)};
                for(int i=0;i<bay.Length-1;i++){
                    var a=bay[i];var b=bay[i+1];
                    Face(a,b,-1,13.47f,Lime);
                    Tri(Y(a,13.47f),Y(b,13.47f),V(-22.76f,18.59f,-17.59f),Roof);
                    if(i>0&&i<4)Row(a,b,1,9.27f,2.7f,.99f);
                }
                Block(-37,-31.61f,-17.61f,-12.48f,-1,17,Ivory);
                Tent(Rect(5.89f,5.69f,17,-34.3f,-15.04f),V(-34.3f,21.81f,-15.04f),Roof);
                Pinnacle(P(-34.3f,-15.04f),21.57f,22.3f,.13f);
                if(!far){
                    var apron=Rect(5.48f,5.19f,0,-34.3f,-15.04f);
                    for(int i=0;i<4;i++){
                        var a=apron[i];var b=apron[(i+1)%4];
                        Strip(a,b,16.34f,.37f,.28f,Lip);
                        Strip(a,b,11.81f,.34f,.23f,Ashlar);
                        Brackets(a,b,4,16.32f,.64f,.27f);
                    }
                    for(int i=0;i<bay.Length-1;i++){
                        Strip(bay[i],bay[i+1],8.54f,.29f,.21f,Lip);
                        Strip(bay[i],bay[i+1],12.65f,.32f,.16f,Ashlar);
                    }
                }
                Row(P(-31.61f,-17.61f),P(-37,-17.61f),2,12.6f,2.48f,1.17f,false,true);
                Row(P(-34.33f,-7.82f),P(-25.46f,-7.82f),3,8.41f,3.18f,1.68f,true,true);
                Row(P(-20.06f,-7.82f),P(-12.21f,-7.82f),3,8.41f,3.18f,1.68f,true,true);
                Row(P(-25.43f,-6.52f),P(-20.08f,-6.52f),2,8.46f,3.18f,1.59f,true,true);
                Row(P(-25.43f,-6.52f),P(-20.08f,-6.52f),1,13.7f,2.35f,1.85f,true);
                for(int i=0;i<=1;i++){
                    Row(P(-10.53f,-17.51f),P(-20.03f,-17.51f),3,5.52f+3.79f*i,2.41f,1.51f,true);
                    Row(P(-25.47f,-15.26f),P(-31.6f,-15.26f),2,5.52f+3.79f*i,2.41f,1.53f,true);
                }
                Row(P(-12.18f,-7.82f),P(-12.18f,-12.3f),1,8.44f,3.27f,1.96f,true,true);
                Row(P(-12.18f,-9.27f),P(-12.18f,-13.49f),1,13.39f,2.63f,1.8f,true,true);
                Row(P(-10.53f,-12.33f),P(-10.53f,-17.51f),2,8.43f,3.25f,1.58f,true,true);
                Row(P(-31.61f,-12.55f),P(-31.61f,-17.6f),2,12.59f,2.57f,1.15f);
                Row(P(-37,-17.6f),P(-37,-12.55f),2,12.59f,2.57f,1.15f);
                if(far)return;
                for(int k=0;k<2;k++){
                    float y=8.02f+k*4.55f;
                    Strip(P(-34.35f,-7.82f),P(-12.18f,-7.82f),y,.37f,.24f,Course);
                    Strip(P(-10.53f,-17.51f),P(-20.03f,-17.51f),y,.37f,.24f,Course);
                    Strip(P(-12.18f,-7.82f),P(-12.18f,-12.3f),y,.37f,.24f,Course);
                }
                for(int k=0;k<4;k++)Block(-34.27f+k*7.19f,-33.84f+k*7.19f,-8.03f,-7.48f,6,13.3f,Lip);
            }

            void Gateway() {
                // Brick flanks with pale ashlar plinths. The vaulted entrance
                // cuts through the central projecting bay in both meshes.
                for(int s=-1;s<=1;s+=2){
                    float z0=s<0?-17.35f:4.2f,z1=s<0?-3.44f:18.04f;
                    Block(35.2f,41.47f,z0,z1,-1.46f,2.05f,Ashlar);
                    Hall(35.2f,41.47f,z0,z1,2.05f,10.65f,12,Brick,true,1.48f);
                    Face(P(35.17f,z0),P(35.17f,z1),2.06f,10.7f,Lip);
                    var a=P(41.47f,z1-1.19f);var b=P(41.47f,z0+1.19f);
                    Row(a,b,3,3.69f,1.96f,1.08f,false,true);
                    Row(a,b,3,7.53f,1.99f,1.87f,true,true);
                    Row(P(35.17f,z0+.56f),P(35.17f,z1-.56f),4,7.41f,2.22f,1.68f,true);
                    Strip(a,b,10.45f,.34f,.26f,Lip);
                    Battlements(a,b,7,10.73f,.73f,.57f,Ashlar);
                    if(!far){
                        Strip(a,b,2.01f,.23f,.28f,Lip);
                        Strip(a,b,7.09f,.17f,.18f,BrickShade);
                        Brackets(a,b,7,10.42f,.45f,.26f);
                        for(int j=1;j<=3;j++) {
                            float z=Mathf.Lerp(z0,z1,j*.25f);
                            Block(41.43f,41.63f,z-.115f,z+.115f,6.04f,6.89f,BrickShade);
                            Block(41.6f,41.67f,z-.33f,z+.33f,6.4f,6.58f,Shade);
                        }
                    }
                    var p=P(s>0?41.62f:41.89f,s>0?18.1f:-17.61f);int sides=far?8:14;
                    CourseRing(p,sides,-1.44f,3.2f,2.45f,2.32f,Base);
                    CourseRing(p,sides,3.2f,14.91f,2.19f,2.15f,Lime);
                    CourseRing(p,sides,14.91f,16.49f,2.15f,2.53f,Lip);
                    CourseRing(p,sides,16.49f,17.68f,2.53f,2.53f,Ivory,true);
                    Conical(p,sides,2.09f,17.68f,20);
                    if(!far) {
                        DrumWindows(p,sides,2.22f,4.23f,1.19f,.38f,3);
                        DrumWindows(p,sides,2.18f,10.42f,1.27f,.43f,3,.41f);
                        DrumWindows(p,sides,2.41f,15.79f,.59f,.55f);
                        var ring=Ring(9,2.23f,0,0,1,p.x,p.z);
                        for(int j=0;j<9;j++)Battlements(ring[j],ring[(j+1)%9],1,17.61f,.73f,.59f,Ivory);
                    }
                }
                const float ax=.38f,r=2.24f,spring=3.18f,west=34.25f,east=43.27f;
                Block(west,east,-3.44f,ax-r,-1.38f,7.35f,Lip);
                Block(west,east,ax+r,4.2f,-1.38f,7.35f,Lip);
                int segments=far?6:12;
                for(int i=0;i<segments;i++) {
                    float t=Mathf.PI*i/segments,u=Mathf.PI*(i+1)/segments;
                    var a=V(east,spring+r*Mathf.Sin(t),ax+r*Mathf.Cos(t));
                    var b=V(east,spring+r*Mathf.Sin(u),ax+r*Mathf.Cos(u));
                    var c=a+Vector3.right*(west-east);var d=b+Vector3.right*(west-east);
                    Quad(a,b,Y(b,7.35f),Y(a,7.35f),Lip);
                    Quad(d,c,Y(c,7.35f),Y(d,7.35f),Lip);
                    Quad(c,d,b,a,Shade);
                    if(!far)continue;
                    var offset=Vector3.right*.08f;
                    var m0=V(east,spring+(r+.47f)*Mathf.Sin(t),ax+(r+.47f)*Mathf.Cos(t));
                    var m1=V(east,spring+(r+.47f)*Mathf.Sin(u),ax+(r+.47f)*Mathf.Cos(u));
                    Quad(a+offset,b+offset,m1+offset,m0+offset,i%3==0?Ivory:Ashlar);
                }
                Block(west,east,-3.44f,4.2f,7.35f,11.86f,Lip);
                Block(34.14f,42.04f,-6.63f,7.48f,10.76f,15.81f,Brick);
                Hall(34.2f,42.1f,-3.45f,4.21f,11.85f,17.43f,22,Brick);
                Block(34.19f,42.12f,-6.67f,7.51f,15.72f,16.02f,Slate);
                Row(P(42.1f,3.88f),P(42.1f,-3.09f),3,13.53f,2.35f,1.37f,false,true);
                Row(P(42.1f,2.19f),P(42.1f,-1.44f),1,17.53f,1.53f,.94f);
                Row(P(34.19f,-6.6f),P(34.19f,7.47f),5,12.43f,2.23f,1.5f,true);
                Row(P(west,-3.43f),P(west,4.16f),3,8.34f,2.31f,1.3f);
                for(int s=-1;s<=1;s+=2) {
                    float z=ax+s*3.23f;
                    CornerSpire(P(43.18f,z),8.1f,.9f,11.59f,13.73f);
                    Block(43.21f,43.63f,z-.24f,z+.24f,.27f,8.32f,Ashlar);
                    for(int j=0;j<5;j++){
                        float zc=ax+s*(j+.5f)*.77f;
                        float y=22.25f-.98f*j;
                        Block(41.98f,42.43f,zc-.39f,zc+.39f,y-1.59f,y,Brick);
                        if(!far)Block(41.93f,42.55f,zc-.42f,zc+.42f,y-.19f,y+.13f,Ashlar);
                    }
                    float zr=ax+s*5.21f;
                    Row(P(42.04f,zr+1.21f),P(42.04f,zr-1.21f),1,12.99f,1.78f,.81f);
                    Battlements(P(42.04f,zr+1.45f),P(42.04f,zr-1.45f),3,16.02f,.62f,.48f,Ashlar);
                }
                Strip(P(east,4.22f),P(east,-3.46f),11.52f,.45f,.34f,Ivory);
                if(!far){
                    // Project the voussoirs and return their soffits into the portal.
                    for(int i=0;i<segments;i++){
                        float u=Mathf.PI*i/segments,v=Mathf.PI*(i+1)/segments;
                        Vector3 Arc(float theta,float radius,float x)=>V(x,spring+radius*Mathf.Sin(theta),ax+radius*Mathf.Cos(theta));
                        var a=Arc(u,r,east);var b=Arc(v,r,east);
                        var ledge=Vector3.right*.43f;
                        var e=Arc(u,r+.38f,east+.43f);var f=Arc(v,r+.38f,east+.43f);
                        Quad(a,b,b+ledge,a+ledge,Course);
                        Quad(a+ledge,b+ledge,f,e,i%2==0?Ashlar:Ivory);
                        Quad(e,f,Arc(v,r+.63f,east+.02f),Arc(u,r+.63f,east+.02f),Lip);
                    }
                    for(int i=-1;i<=1;i+=2){
                        float z=ax+i*(r+.19f);
                        Block(east-.02f,east+.44f,z-.19f,z+.19f,.27f,spring,Ashlar);
                        Block(east-.02f,east+.55f,z-.19f,z+.32f,spring-.2f,spring,Lip);
                    }
                    Brackets(P(east,4.1f),P(east,-3.34f),8,11.5f,.89f,.34f);
                }
                if(!far){
                    // Framed armorial relief above the opening.
                    Block(43.24f,43.45f,-.78f,1.54f,6.12f,9.26f,Ivory);
                    Face(P(43.51f,1.1f),P(43.51f,-.34f),7.32f,8.7f,Slate);
                    Tri(V(43.51f,7.32f,-.34f),V(43.51f,7.32f,1.10f),V(43.51f,6.49f,.38f),Slate);
                    for(int i=-1;i<=1;i++){
                        var p=V(43.55f,7.91f,.38f+i*.395f);
                        Quad(p+Vector3.forward*.195f,p-Vector3.up*.63f,p-Vector3.forward*.195f,p+Vector3.up*.63f,i==0?Ivory:0x7396ac);
                    }
                    Strip(P(43.47f,1.56f),P(43.47f,-.8f),9.27f,.22f,.26f,Ashlar);
                    for(int i=-2;i<=2;i++){
                        var p=P(43.49f,.38f+i*.26f);
                        Pinnacle(p,8.74f,9.04f+.145f*(i%2==0?1:0),.106f);
                    }
                }
            }

            void Deck(Vector3[] ring,Vector3 centre,float h,int colour){
                for(int i=0;i<ring.Length;i++) {
                    var a=ring[i];var b=ring[(i+1)%ring.Length];
                    Face(a,b,-1.77f,h,Base);
                    Tri(Y(a,h),Y(b,h),Y(centre,h),colour);
                }
            }
            void Fence(Vector3 a,Vector3 b,float lo,float hi,bool teeth){
                var u=Out(a,b)*.58f;
                Face(a,b,lo,hi,Ashlar);Face(b-u,a-u,lo,hi,Lip);
                Quad(Y(a,hi),Y(b,hi),Y(b-u,hi),Y(a-u,hi),Ivory);
                if(!far && teeth)Battlements(a-u*.5f,b-u*.5f,Mathf.CeilToInt((b-a).magnitude/1.51f),hi,.53f,.67f,Lip);
            }
            void Stair(Vector3 a,Vector3 b,float width,float lo,float hi,int steps){
                var side=Out(a,b)*(.5f*width);
                if(far)steps=1;
                for(int i=0;i<steps;i++){
                    var p=Vector3.Lerp(a,b,(float)i/steps);
                    var q=Vector3.Lerp(a,b,(i+1f)/steps);
                    float y=Mathf.Lerp(lo,hi,(float)i/steps),top=Mathf.Lerp(lo,hi,(1f+i)/steps);
                    float first=far?y:top;
                    if(!far)Face(p-side,p+side,y,top,Course);
                    Quad(Y(p+side,first),Y(q+side,top),Y(q-side,top),Y(p-side,first),Lip);
                    Quad(Y(p+side,.19f),Y(q+side,.19f),Y(q+side,top),Y(p+side,first),Ashlar);
                    Quad(Y(q-side,.19f),Y(p-side,.19f),Y(p-side,first),Y(q-side,top),Ashlar);
                }
                if(!far)for(int s=-1;s<=1;s+=2) {
                    Beam(Y(a+s*side,lo+.82f),Y(b+s*side,hi+.82f),.083f,Slate,0,4);
                    for(int j=0;j<=4;j++){
                        var p=Vector3.Lerp(Y(a,lo),Y(b,hi),j*.25f)+s*side;
                        Beam(p,p+Vector3.up*.84f,.074f,Slate,0,4);
                    }
                }
            }
            void Wards(){
                // West split level and the half-octagon on the retaining wall.
                Block(-36.55f,8.04f,-15.01f,11.14f,-1.78f,6,Paving);
                Block(-12.2f,8.04f,-17.8f,-14.99f,-1.66f,5.99f,Paving);
                Block(8.04f,12.63f,-9.12f,10.08f,-1.65f,6,Paving);
                Deck(new[]{P(12.63f,6.92f),P(16.17f,3.18f),P(16.17f,-1.81f),P(12.63f,-5.23f)},P(14,.71f),6,Paving);
                var wall=new[]{P(12.63f,9.97f),P(12.63f,6.92f),P(16.17f,3.18f),P(16.17f,-1.81f),
                         P(12.63f,-5.23f),P(12.63f,-9.12f)};
                for(int k=0;k+1<wall.Length;k++){
                    var a=wall[k];var b=wall[k+1];
                    Fence(a,b,5.98f,6.88f,true);
                    Strip(a,b,5.56f,.37f,.25f,Lip);
                    if(!far) {
                        var q=Out(a,b)*.13f;
                        Box(.7f,.74f,.22f,5.8f,Ashlar,0,a.x+q.x,a.z+q.z);
                    }
                }
                Fence(P(8.03f,-17.8f),P(-10.51f,-17.8f),5.98f,6.92f,true);
                if(!far){
                    // Battered, heavily coursed south retaining elevation.
                    var a=P(8,-17.8f);var b=P(-10.51f,-17.8f);
                    Strip(a,b,5.62f,.37f,.31f,Ashlar);
                    Brackets(a,b,12,5.65f,.91f,.34f);
                    for(int j=0;j<5;j++){
                        var q=Vector3.Lerp(a,b,(j+.5f)/5);
                        var u=Vector3.right;
                        Quad(Y(q+u*.61f,-1.75f)-Vector3.forward*.92f,Y(q-u*.61f,-1.75f)-Vector3.forward*.92f,
                            Y(q-u*.43f,5.59f)-Vector3.forward*.15f,Y(q+u*.43f,5.59f)-Vector3.forward*.15f,Base);
                        for(int side=-1;side<=1;side+=2){
                            var t=q+u*(side*.61f);var v=q+u*(side*.43f);
                            var foot=Y(t,-1.75f);var head=Y(v,5.59f);
                            if(side>0)Quad(foot,foot-Vector3.forward*.92f,head-Vector3.forward*.15f,head,Ashlar);
                            else Quad(foot-Vector3.forward*.92f,foot,head,head-Vector3.forward*.15f,Ashlar);
                        }
                    }
                }
                // Lower court and the rounded forecourt projecting over the ridge.
                Deck(new[]{P(8,18),P(41.53f,18),P(41.56f,-17.41f),P(39.2f,-17.41f),P(39.2f,-21.51f),
                            P(38.85f,-22.7f),P(37.92f,-23.61f),P(36.77f,-24),P(8,-24)},P(24,-1),.26f,Paving);
                var terrace=new[]{P(41.51f,17.51f),P(44.17f,17.51f),P(47.32f,14.34f),P(49.8f,8.42f),
                    P(49.91f,-4.73f),P(48.06f,-9.02f),P(44.17f,-13.33f),P(41.51f,-17.41f)};
                Deck(terrace,P(45.46f,2.07f),.27f,0xa2aa79);
                for(int i=0;i+1<terrace.Length;i++) {
                    var a=terrace[i];var b=terrace[i+1];
                    if(i!=1)Fence(a,b,.26f,1.23f,false);
                    Strip(a,b,.14f,.21f,.19f,Lip);
                }
                // Buttresses follow the convex approach. The district's
                // footing pass prolongs them down to the local terrain.
                for(int k=1;k<=5;k++){
                    var a=terrace[k];var b=terrace[k+1];
                    int count=k==3?3:1;
                    for(int j=0;j<count;j++){
                        var q=Vector3.Lerp(a,b,(j+.5f)/count);
                        float turn=Mathf.Atan2(b.z-a.z,b.x-a.x);
                        Box(1.09f,.89f,-1.84f,.14f,Ashlar,0,q.x,q.z,turn);
                        if(!far)Box(1.28f,.97f,.14f,.58f,Lip,0,q.x,q.z,turn);
                    }
                }
                Block(41.44f,49.81f,-2.41f,3.16f,.26f,.46f,0xc6b7a3);
                Fence(P(41.89f,3.33f),P(49.67f,3.33f),.41f,1.42f,false);
                Fence(P(49.67f,-2.58f),P(41.89f,-2.58f),.41f,1.42f,false);
                Block(27.01f,30.09f,-27.13f,-23.97f,-1.83f,1.22f,Ashlar);
                Fence(P(39.17f,-17.3f),P(39.17f,-21.56f),.24f,1.19f,true);
                Fence(P(36.81f,-24),P(8,-24),.24f,1.19f,true);
                Fence(P(8,-24),P(8,-17.8f),.24f,1.19f,true);
                Stair(P(22.35f,-21.6f),P(12.45f,-21.6f),3.92f,.28f,3.12f,16);
                Block(8.01f,12.46f,-23.65f,-19.49f,.2f,3.12f,Ashlar);
                Stair(P(10.23f,-19.49f),P(10.23f,-9.12f),4.36f,3.12f,6,16);
                Stair(P(35.2f,12.82f),P(19.36f,12.82f),3.51f,.28f,6.39f,30);
                Block(17.32f,19.36f,11.03f,14.58f,.23f,6.39f,Ashlar);
                Stair(P(-29.05f,-5.81f),P(-41.09f,-5.81f),3.64f,6.03f,10.41f,19);
                Stair(P(-18.67f,9.3f),P(-36.43f,9.3f),3.26f,6.03f,10.44f,23);
                if(far)return;
                // Pale paving marks the footprint of the unbuilt chapel.
                var trace=new[]{P(-8.5f,3.72f),P(3.56f,3.72f),P(5.91f,2.09f),P(5.91f,-1.47f),
                                P(3.56f,-3.09f),P(-8.5f,-3.09f)};
                for(int i=0;i<trace.Length;i++){
                    var a=trace[i];var b=trace[(i+1)%trace.Length];
                    var n=Out(a,b)*.28f;
                    Quad(Y(a+n,6.033f),Y(b+n,6.033f),Y(b-n,6.033f),Y(a-n,6.033f),Ivory);
                }
            }
            internal void Draw(){
                Wards();
                Palas();
                NorthRange();
                Bower();
                Gateway();
            }
        }
    }
}

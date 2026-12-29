using System;
using System.Collections.Generic;
using UnityEngine;

namespace ReCivil {
    public static partial class WildlifeArt {
        // The two columns across the paw remain horizontal. Only the column
        // from the paw towards the joint stretches as the weight shifts.
        static Matrix4x4 LionBone(Matrix4x4 root,Vector3 foot,Vector3 joint,float width){
            var b=Matrix4x4.identity;
            b.m00=b.m22=width;
            b.m01=joint.x-foot.x;b.m11=joint.y-foot.y;b.m21=joint.z-foot.z;
            b.m03=foot.x;b.m13=foot.y;b.m23=foot.z;
            return root*b;
        }
        static void LionPose(PoseState a,Matrix4x4 map,Matrix4x4[] pose){
            bool male=a.Kind==Lion;
            float size=a.Size*(male?1:.88f);
            float fall=Mathf.SmoothStep(0,1,a.Roll),alert=Mathf.Clamp01(a.Alert);
            float moving=(a.Brace>0?0:1-a.Rest)*(1-fall);
            float look=Mathf.Lerp((male?9:14)*Mathf.Sin(a.Clock*(male?.64f:.84f)),a.Attention,
                a.Brace>0?1:alert*.6f);
            float step=a.Stride;
            float sag=(male?.011f:.021f)*(1-alert)*a.Rest;
            float rise=.785f-sag+(.012f+.036f*alert)*moving*Mathf.Sin(2*step-.5f);
            float lift=rise;
            if(fall>0){
                // Follow the lower envelope of the outer paw and the ribcage
                // as the body rotates onto its side.
                float c=Mathf.Cos(fall*Mathf.PI*.5f),s=Mathf.Sin(fall*Mathf.PI*.5f);
                float width=male?1:.94f;
                float toes=Mathf.Max((rise-.019f)*c+(.135f+.074f*width)*s,rise*c+(.135f+.044f*width)*s);
                float flank=male?.309f:.226f;
                lift=Mathf.Max(toes,Mathf.Max((rise-.057f)*c+(.135f+.081f*width)*s,
                    flank*s+(male?.058f:.15f)*c));
            }
            var facing=Quaternion.LookRotation(a.Forward,Vector3.up)*Quaternion.AngleAxis(a.Side*fall*90,Vector3.forward);
            var root=map*Matrix4x4.TRS(a.Feet+Vector3.up*(lift*size),facing,Vector3.one*size);
            float sway=.016f*Mathf.Sin(step)*moving;
            float pitch=1.6f*moving*Mathf.Cos(2*step);
            pose[0]=root*Matrix4x4.TRS(new Vector3(sway,0,0),Quaternion.Euler(pitch,0,0),Vector3.one);
            float nod=(male?2:6)+a.Rest*(male?6:9)+Mathf.Sin(1.3f*a.Clock)*2-alert*(male?9:12);
            pose[1]=pose[0]*Matrix4x4.TRS(new Vector3(0,.102f,.529f),
                Quaternion.Euler(Mathf.Lerp(nod,18,fall),look*(1-fall),1.7f*Mathf.Sin(.69f*a.Clock)),Vector3.one);
            for(int n=0;n<4;n++){
                bool front=n<2;
                float side=(n&1)==0?-1:1;
                float t=step+((n&1)==0?0:Mathf.PI)+(front?0:Mathf.Lerp(1.87f,2.69f,alert));
                float cycle=Mathf.Repeat(t/(2*Mathf.PI),1);
                float stance=.60f-.10f*alert;
                float swing=Mathf.Clamp01((cycle-stance)/(1-stance));
                // During stance the planted paw recedes by the distance walked.
                float track=stance*(.5f-Mathf.Min(cycle/stance,1)+Mathf.SmoothStep(0,1,swing));
                float reach=track*Mathf.Lerp(1.40f,2.22f,alert)*moving;
                float air=Mathf.Sin(Mathf.PI*swing)*moving;
                float x=side*(front?.144f:.148f);
                var top=new Vector3(x*.65f+sway,.015f+(front?-.011f:.011f)*pitch,(front?.405f:-.438f)+reach*.105f);
                var foot=new Vector3(x*.91f,-rise+air*(front?.121f:.099f)*(1+.57f*alert),
                    (front?.452f:-.484f)+reach+(front?.11f:-.17f)*fall);
                // Align the two rest-shear corrections at a common joint.
                // Both halves then have the same inverse-transpose normal on
                // the shared ring through the entire stride, including a roll.
                float width=male?1:.94f;
                float jointY=-rise+(front?.405f:.299f)+air*.088f;
                float portion=(jointY-foot.y)/(top.y-foot.y);
                float from=foot.z-width*(front?.123f:.108f);
                float to=top.z-width*(front?.076f:.154f);
                var joint=new Vector3(Mathf.Lerp(foot.x,top.x,portion),jointY,Mathf.Lerp(from,to,portion));
                pose[2+n*2]=LionBone(root,joint,top,width);
                pose[3+n*2]=LionBone(root,foot,joint,width);
            }
        }

        public sealed partial class Sculpt {
            const int LionGold=0xc59764,LionBuff=0xdec097,LionSand=0xcda674,
                LionChin=0xead9bd,LionLip=0x352720,LionShade=0x99663c;

            // A closed sequence of paired rings down the spine or up a leg.
            // Each cross section records axial station, offset and two radii.
            void LionSurface(Vector4[] sections,int sides,bool vertical,int coat,int back,int light){
                // Subdivide the long planes of the cheek, flank and haunch.
                // This runs only during mesh construction.
                var knots=sections;
                sections=new Vector4[2*knots.Length-1];
                for(int i=0;i<knots.Length-1;i++){
                    sections[2*i]=knots[i];
                    sections[2*i+1]=(knots[i]+knots[i+1])*.5625f-
                        (knots[Math.Max(0,i-1)]+knots[Math.Min(i+2,knots.Length-1)])*.0625f;
                }
                sections[sections.Length-1]=knots[knots.Length-1];
                Vector3 Point(int i,int j){
                    var r=sections[i];
                    float t=(j%sides)*(2*Mathf.PI/sides);
                    float x=r.z*Mathf.Sin(t),d=r.y+r.w*Mathf.Cos(t);
                    if(vertical)return V(x,r.x,d);
                    float z=r.x;
                    if(sides==32 && z>.318f){
                        // Form the orbital ridge directly in the skull. The
                        // lower edge of the eyelid sits underneath this rim.
                        float u=(Mathf.Abs(x)-.081f)/.091f,v=(d-.169f)/.052f;
                        z+=.008f*Mathf.Max(0,1-u*u-v*v)*Mathf.Clamp01((z-.318f)/.09f);
                    }
                    return V(x,d,z);
                }
                int last=sections.Length-1;
                for(int j=0;j<sides;j++){
                    int band=Math.Min(j,sides-1-j);
                    int shade=band<2?back:band>=sides/2-2?light:coat;
                    if(!vertical && band==2)shade=LionBlend(back,coat,.5f);
                    if(!vertical && band==sides/2-3)shade=LionBlend(light,coat,.5f);
                    for(int i=0;i<last;i++){
                        var a=Point(i,j);var b=Point(i,j+1);
                        var c=Point(i+1,j+1);var d=Point(i+1,j);
                        if(vertical){
                            // The hair is sandy at the wrists and a little
                            // deeper along the back of the shoulder.
                            float verticalHeight=(a.y+d.y)*.5f;
                            bool lower=sections[last].x==1;
                            int fur=lower?LionBlend(LionBuff,LionGold,verticalHeight):
                                LionBlend(LionGold,0xc49a6a,verticalHeight);
                            int mix=LionBlend(fur,shade,.24f);
                            if(lower && verticalHeight>.87f || !lower && verticalHeight<.12f)mix=LionGold;
                            m.Face(a,b,c,d,mix);
                        }
                        else m.Face(a,d,c,b,shade);
                    }
                    // Corresponding forearm and elbow rings meet at the same
                    // world points. The shared section needs no internal cap.
                    for(int i=0;i<=last;i+=last){
                        if(vertical && (sections[i].x==0 || sections[i].x==1))continue;
                        var r=sections[i];
                        var centre=vertical?V(0,r.x,r.y):V(0,r.y,r.x);
                        if((i==last)==vertical)m.Tri(centre,Point(i,j),Point(i,j+1),shade);
                        else m.Tri(centre,Point(i,j+1),Point(i,j),shade);
                    }
                }
            }

            static int LionBlend(int a,int b,float blend){
                int rgb=0;
                for(int i=0;i<=16;i+=8)
                    rgb|=Mathf.RoundToInt(Mathf.Lerp((a>>i)&255,(b>>i)&255,blend))<<i;
                return rgb;
            }
            // Closed sparingly faceted patches for eyes, ear cups and toes.
            void LionPad(float x,float y,float z,float rx,float ry,float rz,int tint,int sides=6){
                if(sides==8 && rx>=.042f && ry<.09f){
                    // Elliptical cuts round off the jaw, whisker pads and ears.
                    Vector3 Oval(int i,int j){
                        float a=(i-2)*Mathf.PI/6,t=(j%12)*Mathf.PI/6;
                        float r=Mathf.Cos(a);
                        return V(x+rx*r*Mathf.Sin(t),y+ry*r*Mathf.Cos(t),z+rz*Mathf.Sin(a));
                    }
                    for(int j=0;j<12;j++){
                        for(int i=0;i<4;i++)m.Face(Oval(i,j),Oval(i+1,j),Oval(i+1,j+1),Oval(i,j+1),tint);
                        m.Tri(V(x,y,z-rz),Oval(0,j),Oval(0,j+1),tint);
                        m.Tri(V(x,y,z+rz),Oval(4,j+1),Oval(4,j),tint);
                    }
                    return;
                }
                Vector3 P(int j,float h){
                    float t=(j%sides)*(2*Mathf.PI/sides);
                    return V(x+rx*Mathf.Sin(t),y+ry*Mathf.Cos(t),z+h*rz*.32f);
                }
                for(int j=0;j<sides;j++){
                    var a=P(j,-1);var b=P(j+1,-1);var c=P(j+1,1);var d=P(j,1);
                    m.Face(a,d,c,b,tint);
                    m.Tri(V(x,y,z-rz),a,b,tint);
                    m.Tri(V(x,y,z+rz),c,d,tint);
                }
            }
            void LionBody(bool male){
                float w=male?1:.93f;
                LionSurface(new[]{
                    new Vector4(-.724f,.005f,.046f,.081f),new Vector4(-.65f,.009f,.145f*w,.186f),
                    new Vector4(-.49f,.002f,.211f*w,.239f),new Vector4(-.31f,-.007f,.19f*w,.224f),
                    new Vector4(-.11f,-.04f,.19f*w,.232f),new Vector4(.115f,-.054f,.214f*w,.263f),
                    new Vector4(.302f,-.039f,.226f*w,.293f),new Vector4(.45f,-.009f,.221f*w,.28f),
                    new Vector4(.57f,.019f,.192f*w,.243f),new Vector4(.667f,.067f,.12f*w,.147f)
                },20,false,male?LionGold:0xc9a06f,male?0xb1885c:0xb58b60,LionBuff);
                // The root follows the croup. The last two rings swell into
                // the dark brush at the tip of the recurved tail.
                Vector3[] path={V(0,.132f,-.621f),V(.021f,.1f,-.762f),V(.045f,-.016f,-.846f),
                    V(.071f,-.202f,-.89f),V(.098f,-.365f,-.951f),V(.125f,-.446f,-1.051f),
                    V(.141f,-.455f,-1.145f),V(.158f,-.411f,-1.218f),V(.176f,-.345f,-1.269f),
                    V(.19f,-.268f,-1.285f)};
                float[] radii={.046f,.036f,.028f,.024f,.023f,.021f,.02f,.036f,.039f,.004f};
                Vector3 Tip(int i,int j){
                    var axis=(path[Math.Min(i+1,9)]-path[Math.Max(i-1,0)]).normalized;
                    var v=Vector3.Cross(axis,Vector3.right).normalized;
                    var u=Vector3.Cross(v,axis);
                    float t=(j%6)*Mathf.PI/3;
                    return path[i]+(u*Mathf.Sin(t)+v*Mathf.Cos(t))*radii[i];
                }
                for(int j=0;j<6;j++){
                    for(int i=0;i<9;i++)m.Face(Tip(i,j),Tip(i+1,j),Tip(i+1,j+1),Tip(i,j+1),
                        i>=6?(j<3?LionLip:0x513426):j>=2 && j<=3?LionBuff:LionGold);
                    m.Tri(path[0],Tip(0,j),Tip(0,j+1),LionGold);
                    m.Tri(path[9],Tip(9,j+1),Tip(9,j),LionLip);
                }
            }
            void LionRuff(){
                // The mane sweeps back over the shoulder, with longer dark
                // locks at the sternum and gold tips above the brow.
                const int sides=64;
                float[] width={.105f,.185f,.242f,.275f,.292f,.285f,.25f,.187f,.161f};
                float[] depth={-.297f,-.201f,-.103f,-.014f,.074f,.157f,.23f,.294f,.326f};
                float[] centre={-.01f,-.017f,-.025f,-.014f,.002f,.027f,.049f,.069f,.081f};
                float[] height={.155f,.241f,.291f,.335f,.363f,.368f,.33f,.257f,.191f};
                float[] beard={.024f,.071f,.102f,.126f,.137f,.103f,.068f,.041f,.009f};
                float Grain(float t,float f){
                    float a=t+.12f*Mathf.Sin(2*t)+.09f*Mathf.Sin(3*t)*f;
                    return .54f*Mathf.Sin(13*a+f)+.32f*Mathf.Cos(19*t-1.3f*f)+.14f*Mathf.Sin(7*t);
                }
                Vector3 Crest(int i,int j){
                    j%=sides;
                    float f=i/8f,t=j*(2*Mathf.PI/sides);
                    float g=Grain(t,f);
                    float bend=t+.083f*Mathf.Sin(t)*Mathf.Sin(f*Mathf.PI)+.018f*g;
                    float c=Mathf.Cos(bend),s=Mathf.Sin(bend);
                    float low=Mathf.Max(0,-c),tuft=.021f*g;
                    float overlap=.018f*Mathf.Cos(5*t+f)+.013f*Mathf.Sin(9*t-1.3f*f);
                    return V((width[i]+tuft)*s,centre[i]+(height[i]+tuft)*c-(beard[i]+g*.031f)*low,
                        depth[i]+.04f*c+overlap-tuft*(1.4f-f));
                }
                for(int j=0;j<sides;j++){
                    float t=(j+.5f)*(2*Mathf.PI/sides);
                    for(int i=0;i<8;i++){
                        float f=(i+.5f)/8;
                        float warm=.48f+.37f*Mathf.Cos(t)+.12f*(f-.5f);
                        float lockTone=.15f*Grain(t,f)+.053f*Mathf.Cos(5*t-f);
                        int tint=LionBlend(0x4f3023,0xc4894b,warm+lockTone);
                        if(i>5)tint=LionBlend(tint,0xdca462,.23f*(i-5));
                        var a=Crest(i,j);var b=Crest(i+1,j);
                        var c=Crest(i+1,j+1);var d=Crest(i,j+1);
                        m.Tri(a,b,c,tint);m.Tri(a,c,d,tint);
                    }
                    m.Tri(V(0,0,-.315f),Crest(0,j),Crest(0,j+1),LionShade);
                    m.Tri(V(0,.081f,.346f),Crest(8,j+1),Crest(8,j),LionShade);
                }
                // Overlapping tapered locks lie against the ruff, then curl
                // away at different lengths along the cheek and breast.
                Vector3 FurLine(float ring,int j){
                    int whole=Math.Min(7,(int)ring);
                    return Vector3.Lerp(Crest(whole,j),Crest(whole+1,j),ring-whole);
                }
                for(int layer=0;layer<3;layer++)for(int i=0;i<27;i++){
                    int j=(i*64/27+layer*7)%64;
                    float t=j*(2*Mathf.PI/64);
                    float q=Mathf.Sin(4.23f*i+1.84f*layer);
                    float ring=7.23f-1.53f*layer+.48f*q;
                    float angle=t+.12f*q;
                    float low=Mathf.Max(0,-Mathf.Cos(t));
                    var radial=V(Mathf.Sin(angle),Mathf.Cos(angle),0);
                    var tangent=V(Mathf.Cos(angle),-Mathf.Sin(angle),0);
                    var down=V(.004f*Mathf.Sin(t),-.021f-.017f*low,-.017f-.004f*q);
                    var a=FurLine(ring,j)-radial*.012f;
                    var b=FurLine(ring-.61f,j)+radial*.009f+down*.25f;
                    var c=FurLine(ring-1.12f,j)+radial*(.012f+.004f*q)+down*.65f;
                    var tip=FurLine(ring-1.59f,j)+radial*(.013f+.009f*q)+down+tangent*.026f*q;
                    float w=.024f+.009f*Mathf.Cos(i*5.18f+layer)+.003f*low;
                    float value=.5f+.35f*Mathf.Cos(t)+.079f*q+.068f*Mathf.Cos(i+2*layer);
                    int tone=LionBlend(0x533326,0xbe8952,value);
                    Vector3 Lock(int band,int side){
                        var middle=band==0?a:band==1?b:c;
                        float taper=band==0?.83f:band==1?1:.62f;
                        float u=(side%4)*Mathf.PI*.5f;
                        return middle+taper*(radial*(.011f*Mathf.Cos(u))+tangent*(w*Mathf.Sin(u)));
                    }
                    for(int k=0;k<4;k++){
                        int rgb=LionBlend(tone,k==0?0xf4daa2:0x4f2e20,k==0?.063f:.08f);
                        for(int r=0;r<2;r++)m.Face(Lock(r,k),Lock(r,k+1),Lock(r+1,k+1),Lock(r+1,k),rgb);
                        m.Tri(Lock(2,k),Lock(2,k+1),tip,rgb);
                        m.Tri(a,Lock(0,k+1),Lock(0,k),tone);
                    }
                }

            }
            // Almond-shaped lids follow the cheek plane. The inner corner
            // slopes down towards the nose while the outer corner sweeps back.
            void LionLid(float side,float x,float y,float z,float width,float height,float depth,int colour){
                Vector3 Point(float u,float v,float h){
                    return V(side*(x+width*u),y+height*v+.002f*u,
                        z-.65f*width*u-.69f*height*v+h);
                }
                Vector3 Contour(int j){
                    float t=(j%12)*Mathf.PI/6;
                    float u=Mathf.Sin(t);
                    return Point(u,Mathf.Cos(t)*(1-.28f*Mathf.Abs(u)),0);
                }
                var top=Point(0,0,depth);var basePoint=Point(0,0,-depth);
                for(int j=0;j<12;j++){
                    var a=Contour(j);var b=Contour(j+1);
                    if(side>0){m.Tri(top,b,a,colour);m.Tri(basePoint,a,b,colour);}
                    else{m.Tri(top,a,b,colour);m.Tri(basePoint,b,a,colour);}
                }
            }

            void LionNose(){
                var rim=new[]{
                    V(0,.062f,.598f),V(.038f,.066f,.589f),V(.052f,.054f,.59f),
                    V(.045f,.036f,.602f),V(.019f,.021f,.61f),V(0,.014f,.612f),
                    V(-.019f,.021f,.61f),V(-.045f,.036f,.602f),V(-.052f,.054f,.59f),V(-.038f,.066f,.589f)
                };
                for(int i=0;i<rim.Length;i++){
                    var a=rim[i];var b=rim[(i+1)%rim.Length];
                    m.Tri(V(0,.042f,.619f),b,a,i<2 || i>7?0x64433b:0x422e2c);
                    m.Tri(V(0,.038f,.555f),a,b,0x322421);
                }
                for(int s=-1;s<=1;s+=2)
                    LionPad(.032f*s,.043f,.606f,.013f,.008f,.006f,0x251c1d);
            }

            void LionHead(bool male){
                if(male)LionRuff();
                float w=male?1:.935f;
                int faceStart=m.V.Count;
                LionSurface(new[]{
                    new Vector4(-.109f,-.024f,.121f,.155f),new Vector4(.035f,.022f,.164f,.20f),
                    new Vector4(.184f,.071f,.159f*w,.186f),new Vector4(.288f,.085f,.171f*w,.18f),
                    new Vector4(.373f,.078f,.162f*w,.159f),new Vector4(.44f,.06f,.131f*w,.137f),
                    new Vector4(.502f,.035f,.087f*w,.088f),new Vector4(.58f,.018f,.051f,.047f)
                },32,false,LionSand,0xb38a56,0xead6b6);
                // Traces of russet flank the bridge and a pale cheek line
                // follows the short fur beneath the eye.
                for(int i=faceStart;i<m.V.Count;i++){
                    var p=m.V[i];
                    float x=Mathf.Abs(p.x);
                    int colour=m.Tint(i);
                    float Mark(float a,float b,float c,float rx,float ry,float rz){
                        float u=(x-a)/rx,v=(p.y-b)/ry,k=(p.z-c)/rz;
                        return Mathf.Clamp01(1-u*u-v*v-k*k);
                    }
                    colour=LionBlend(colour,0xf1d8b1,Mark(.113f,.035f,.42f,.079f,.092f,.116f)*.89f);
                    colour=LionBlend(colour,0x996036,Mark(.014f,.088f,.512f,.065f,.071f,.119f)*.85f);
                    colour=LionBlend(colour,0x795035,Mark(.085f,.144f,.457f,.079f,.042f,.096f)*.89f);
                    colour=LionBlend(colour,0x765033,Mark(.046f,.108f,.491f,.023f,.041f,.052f)*.80f);
                    colour=LionBlend(colour,0x8d5c37,Mark(.142f,.11f,.361f,.053f,.042f,.11f)*.60f);
                    m.SetTint(i,colour);
                }
                // The lower jaw recedes behind the muzzle. A narrow dark
                // line shows at the side of the mouth.
                LionPad(0,-.044f,.48f,.092f,.063f,.115f,0xe2ceb0,8);
                LionPad(0,-.056f,.532f,.075f,.044f,.07f,LionChin,8);
                LionPad(0,-.033f,.503f,.092f,.014f,.098f,LionLip,8);
                for(int side=-1;side<=1;side+=2){
                    float e=side*w;
                    float ear=male?.266f:.211f;
                    LionPad(.154f*e,ear,.237f,.059f,.056f,.046f,0x413026,8);
                    LionPad(.154f*e,ear,.26f,.054f,.049f,.031f,0xc29d6c,8);
                    LionPad(.157f*e,ear-.007f,.277f,.046f,.037f,.022f,0x745440,8);
                    float eye=.078f*w;
                    LionLid(side,eye,.115f,.477f,.037f,.018f,.009f,0xe1c59e);
                    LionLid(side,eye,.131f,.479f,.033f,.015f,.010f,0x30231c);
                    LionPad(eye*side,.131f,.486f,.014f,.012f,.007f,0xb68641,8);
                    LionPad(eye*side,.131f,.491f,.0075f,.009f,.004f,0x241c19);
                    LionPad((eye-.003f)*side,.135f,.494f,.0026f,.0026f,.002f,0xffe6bd,4);
                    LionLid(side,.05f*w,.114f,.493f,.007f,.015f,.004f,0x68422c);
                    LionPad(.048f*e,.009f,.527f,.061f,.049f,.086f,0xdec79f,8);

                    for(int j=0;j<2;j++)for(int k=0;k<4;k++){
                        float x=.041f+.014f*k+.004f*j;
                        float y=.003f+j*.013f+.003f*k;
                        float r=(x-.051f)/.061f,h=(y-.009f)/.049f;
                        float surface=.536f+.076f*Mathf.Sqrt(Mathf.Max(.01f,1-r*r-h*h));
                        LionPad(e*x,y,surface-.001f,.0022f,.002f,.0031f,0x806649,4);
                    }
                }
                LionNose();
                LionPad(0,-.007f,.596f,.004f,.026f,.009f,LionLip,4);
            }


            void LionLeg(bool front,bool upper){
                if(upper){
                    LionSurface(new[]{
                        new Vector4(0,0,.061f,.065f),new Vector4(.118f,front?.001f:.019f,.073f,.08f),
                        new Vector4(.285f,front?.015f:.079f,.087f,front?.108f:.13f),
                        new Vector4(.52f,front?.025f:.089f,.106f,front?.128f:.169f),
                        new Vector4(.83f,front?.016f:.033f,.132f,front?.15f:.188f),
                        new Vector4(1.11f,0,.116f,front?.128f:.151f),
                        new Vector4(1.255f,-.005f,.079f,.089f),new Vector4(1.31f,-.006f,.031f,.046f)
                    },14,true,LionGold,LionSand,0xb98049);
                    return;
                }
                LionSurface(new[]{
                    new Vector4(.088f,.024f,.048f,.062f),new Vector4(.208f,-.005f,.056f,.056f),
                    new Vector4(.427f,-.012f,.044f,.044f),new Vector4(.77f,-.006f,.054f,.063f),
                    new Vector4(.912f,0,.059f,.064f),new Vector4(1,0,.061f,.065f)
                },14,true,LionSand,LionBuff,LionGold);
                float paw=front?.145f:.19f;
                LionPad(0,paw,.036f,.081f,paw,.104f,LionBuff,8);
                for(int i=-1;i<=1;i++)LionPad(i*.044f,paw*.66f,i==0?.109f:.093f,.035f,paw*.66f,
                    .052f,i==0?0xdfc19a:0xdabc92);
            }
            struct LionSample {
                internal Vector3 Normal;
                internal int R,G,B,Count;
            }
            // Batch stores per-face corners. Reconcile coincident fur samples
            // once during construction. Positions, UVs and indices stay intact.
            void LionSmooth(int start,int slot){
                var sums=new Dictionary<Vector3,LionSample>();
                for(int i=start;i<m.V.Count;i++){
                    var vertex=m.V[i];
                    sums.TryGetValue(vertex,out var p);
                    p.Normal+=m.Normals[i];
                    int tone=m.Tint(i);
                    p.R+=tone>>16;p.G+=(tone>>8)&255;p.B+=tone&255;p.Count++;
                    sums[vertex]=p;
                }
                for(int i=start;i<m.V.Count;i++){
                    var v=m.V[i];var p=sums[v];
                    var n=p.Normal.sqrMagnitude>.00001f?p.Normal.normalized:m.Normals[i];
                    int tint=(p.R/p.Count)<<16|(p.G/p.Count)<<8|(p.B/p.Count);
                    if(slot>=2){
                        bool upper=(slot&1)==0;
                        float height=upper?v.y:1-v.y;
                        if(height<.19f){
                            // Cancel the different rest shears at the joint.
                            float dz=upper?(slot<6?.076f:.154f):(slot<6?-.123f:-.108f);
                            var across=V(v.x,dz*v.z,v.z).normalized;
                            float blend=Mathf.SmoothStep(1,0,height/.19f);
                            n=Vector3.Lerp(n,across,blend).normalized;
                            tint=LionBlend(tint,LionGold,blend);
                        }else if(upper && height>.55f){
                            float f=Mathf.Clamp01((height-.55f)/.55f);
                            var shoulder=V(Mathf.Sign(v.x),.23f*(height-.66f),.65f*v.z).normalized;
                            n=Vector3.Lerp(n,shoulder,.68f*f).normalized;
                        }
                    }
                    m.Normals[i]=n;
                    m.SetTint(i,tint);
                }
            }
            void LionPart(int slot,bool male){
                int start=m.V.Count;
                if(slot==0)LionBody(male);
                else if(slot==1)LionHead(male);
                else LionLeg(slot<6,(slot&1)==0);
                LionSmooth(start,slot);
            }
        }
    }
}

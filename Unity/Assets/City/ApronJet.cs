using UnityEngine;

namespace ReCivil {
    // Left and right refer to the view from the corresponding approach.
    // A surveyed non-PAPI visual aid suppresses the illustrative fallback.
    public struct PapiGuide {
        public int Count;
        public char Side;
        public float Degrees,Station;
        public bool Known=>Side!='\0';
        public PapiGuide Resolve(bool lit,float usable){
            if(Known || !lit)return this;
            return new PapiGuide{Count=4,Side='L',Degrees=3,Station=Mathf.Min(usable*.21f,328)};
        }
        public bool Bank(int bank)=>Count>0 && (Side=='B' || (Side=='L')==(bank==1));
        public float Lateral(float width,int lamp)=>width*.5f+15.24f+9*lamp;
        public float Boundary(int index){
            int minutes=Count==2?15-index*30:30-index*20;
            return Mathf.Tan((Degrees+minutes/60f)*Mathf.Deg2Rad);
        }
    }

    public sealed partial class AirfieldArt {
        public static float Cutoff(int lamp)=>new PapiGuide{Count=4,Degrees=3}.Boundary(lamp);
        void Approach(float length,float width,float lowOffset,float highOffset,bool lighted,PapiGuide low,PapiGuide high,
                      int lowSector=0,int highSector=0){
            float saved=m.Seed;
            float usable=length-lowOffset-highOffset;
            for(int s=-1;s<=1;s+=2){
                float threshold=length*.5f-(s<0?lowOffset:highOffset);
                var guide=(s<0?low:high).Resolve(lighted,usable);
                if(guide.Count!=0 && guide.Station>0 && guide.Station<usable*.5f){
                    float station=s*(threshold-guide.Station);
                    for(int bank=-1;bank<=1;bank+=2){
                        if(!guide.Bank(bank))continue;
                        for(int i=0;i<guide.Count;i++){
                            float x=bank*s*guide.Lateral(width,i);
                            if(near){
                                // Frangible legs support a narrow optical box. A hood shields
                                // the lenses from the sun without hiding them on approach.
                                Box(2.06f,1.37f,-.35f,.065f,0x898a81,43,x,station);
                                for(int j=-1;j<=1;j+=2)
                                    Box(.083f,.096f,.062f,.52f,0xa8a8a2,41,x+j*.53f,station);
                                Box(1.69f,1.03f,.49f,.954f,0x343d40,41,x,station);
                                Box(1.77f,1.24f,.956f,1.015f,0xe3dfcf,42,x,station+.074f*s);
                                Box(1.62f,.07f,.545f,.90f,0xc14328,42,x,station-.52f*s);
                            }
                            // Signed UVs let the vertex stage recover one optical centre
                            // for the entire aperture, independent of its pixel footprint.
                            m.Seed=guide.Boundary(i);
                            float a=x-.72f*s,b=x+.72f*s,z=station+.53f*s;
                            m.Face(V(a,.575f,z),V(b,.575f,z),V(b,.865f,z),V(a,.865f,z),White,33,2,2,4*(s<0?lowSector:highSector)-1,-1);
                            m.Seed=saved;
                        }
                    }
                }
                if(near && lighted)for(int wing=-1;wing<=1;wing+=2)for(int j=0;j<5;j++){
                    float x=wing*(width*.5f+2.7f+j*1.13f);
                    Patch(x,s*(threshold-1.7f),.66f,.81f,0x7bff9d,.17f,5);
                }
            }
        }
    }

    // Original twin-engine airport scenery. Longitudinal stations run tail to nose
    // along local X. Each gate has a 44 m pitch and a fixed bridge on its right.
    public sealed class ApronJet:Form {
        readonly int paint,trim;
        const int Shell=0xe8e8e3,Window=0x263b49,Rubber=0x282c31;
        public ApronJet(Batch batch,float stand,int scheme):this(batch,V(186,0,stand),0,scheme){}
        internal ApronJet(Batch batch,Vector3 position,float heading,int scheme):base(batch,position,heading){
            paint=scheme==0?0x205466:scheme==1?0x993d2c:scheme==2?0x343c78:0x167d79;
            trim=scheme==0?0xe9ae4b:scheme==1?0xe5b16a:scheme==2?0x86bdec:0xb4d966;
        }
        static Vector3[] Section(int n,float x,float y,float z,float r,float aspect=1){
            var loop=new Vector3[n];
            for(int i=0;i<n;i++){
                float a=2*Mathf.PI*i/n;
                loop[i]=V(x,y+aspect*r*Mathf.Cos(a),z+r*Mathf.Sin(a));
            }
            return loop;
        }
        void Body(){
            float[] lengths={-19,-17,-13,-9,11.8f,14.1f,15.8f,17.4f,18.25f,18.55f};
            float[] heights={5.77f,5.55f,4.82f,4.5f,4.5f,4.42f,4.17f,3.94f,3.87f,3.82f};
            float[] radii={.14f,.69f,1.53f,1.96f,1.96f,1.89f,1.56f,1.02f,.53f,.055f};
            var ring=Section(16,lengths[0],heights[0],0,radii[0]);
            for(int i=1;i<lengths.Length;i++){
                var next=Section(16,lengths[i],heights[i],0,radii[i],1.04f);
                Loft(ring,next,i<=2?paint:Shell,0,i==lengths.Length-1);ring=next;
            }
            for(int s=-1;s<=1;s+=2){
                // Wrap a pair of sloping panes around the nose.
                Pane(V(14.4f,4.92f,s*1.78f),V(15.73f,4.88f,s*1.48f),
                    V(15.32f,5.45f,s*1.17f),V(14,5.54f,s*1.54f),Window);
                Pane(V(15.73f,4.88f,s*1.48f),V(16.97f,4.88f,s*.04f),
                    V(16.36f,5.43f,s*.04f),V(15.32f,5.45f,s*1.17f),Window);
                for(int i=0;i<28;i++){
                    float x=-7.45f+i*.686f;
                    if(i==13 || i==14)continue;
                    float a=x-.148f,b=x+.148f;
                    var l=V(a,4.54f,1.97f*s);var h=V(b,4.54f,1.97f*s);
                    var u=V(b,4.97f,1.90f*s);var v=V(a,4.97f,1.90f*s);
                    if(s>0)Quad(l,h,u,v,Window);else Quad(v,u,h,l,Window);
                }
                for(int i=0;i<3;i++){
                    float x=i==0?-8.48f:i==1?1.86f:11.84f;
                    Box(.94f,.095f,3.72f,5.42f,Steel,0,x,s*1.912f);
                    Box(.81f,.092f,3.78f,5.36f,White,0,x,s*1.943f);
                    Box(.31f,.09f,4.55f,4.94f,Window,0,x,s*1.962f);
                }
                Box(21.4f,.044f,4.12f,4.23f,paint,0,1.52f,s*1.945f);
            }
            Loft(Rect(7,.41f,5.71f,-14.5f),Rect(2.96f,.17f,11.84f,-17.56f),paint);
            Loft(Rect(2.96f,.18f,11.82f,-17.56f),Rect(2.87f,.16f,12.14f,-17.64f),trim);
            for(int s=-1;s<=1;s+=2)
                Pane(V(-16,6.94f,s*.226f),V(-13.2f,7.1f,s*.226f),V(-16.4f,10.6f,s*.139f),V(-17.44f,10.57f,s*.139f),trim);
        }
        void Pane(Vector3 a,Vector3 b,Vector3 c,Vector3 d,int color){
            Quad(a,b,c,d,color);Quad(d,c,b,a,color);
        }
        void Wing(int s){
            var a=V(5.3f,3.73f,1.36f*s);var b=V(-3.39f,4.68f,16.79f*s);
            var c=V(-4.88f,4.68f,16.79f*s);var d=V(-4.15f,3.35f,1.36f*s);
            var t=Vector3.down*.18f;
            Pane(a,b,c,d,0xc4cbce);Pane(a+t,b+t,c+t,d+t,0x8b9399);
            Pane(a,a+t,b+t,b,Steel);Pane(d,c,c+t,d+t,Steel);
            Pane(b,c,c+V(-.44f,1.92f,.78f*s),b+V(-1.24f,1.92f,.78f*s),paint);
            Box(.22f,.22f,4.65f,4.83f,s<0?0xfa4634:0x38e293,5,-3.54f,16.8f*s);
            Pane(V(-11.48f,5.64f,.39f*s),V(-16.5f,6.11f,6.48f*s),V(-17.98f,6.11f,6.48f*s),V(-16.45f,5.64f,.39f*s),Pale);
            for(int k=0;k<3;k++){
                float z=(4.36f+k*3.67f)*s;
                Beam(V(-3.58f,3.52f+k*.28f,z),V(-5.57f,3.51f+k*.28f,z),.149f,Steel,0,4);
            }
            // Bypass duct, polished lip, dark fan disk and tapered spinner.
            float mid=5.61f*s;
            Box(2.56f,.38f,2.34f,3.96f,Steel,0,2.16f,mid);
            var tail=Section(12,1.2f,2,mid,.71f);var belly=Section(12,2.44f,2,mid,1.18f);
            var front=Section(12,5.39f,2,mid,1.22f);
            Loft(tail,belly,Dark,0,false);Loft(belly,front,paint,0,false);
            Loft(front,Section(12,5.62f,2,mid,1.07f),Steel,0,false);
            Loft(Section(12,5.62f,2,mid,1.07f),Section(12,5.29f,2,mid,.91f),Rubber);
            Loft(Section(8,5.31f,2,mid,.29f),Section(8,5.71f,2,mid,.08f),Steel);
            Gear(-1.83f,3.34f*s,.57f);
        }
        void Gear(float x,float z,float r){
            Beam(V(x,r,z),V(x,3.31f,z),.14f,Steel,0,5);
            for(int s=-1;s<=1;s+=2){
                var hub=V(x,r,z+s*r*.49f);
                Beam(hub-V(0,0,r*.32f),hub+V(0,0,r*.32f),r,Rubber,0,8);
                var cap=hub+V(0,0,s*r*.33f);
                for(int i=0;i<8;i++){
                    float a=i*Mathf.PI/4,b=a+Mathf.PI/4;
                    var l=cap+V(Mathf.Cos(a)*r,Mathf.Sin(a)*r,0);
                    var h=cap+V(Mathf.Cos(b)*r,Mathf.Sin(b)*r,0);
                    m.Tri(World(cap),World(s>0?l:h),World(s>0?h:l),Rubber);
                }
            }
        }
        public void Build(){
            Body();Wing(-1);Wing(1);Gear(13.71f,0,.412f);
            // Articulated boarding tunnel from the fixed hood to the forward door.
            Beam(V(22.8f,5.24f,9),V(11.87f,4.69f,3.01f),1.44f,Steel,0,6);
            Box(2.18f,1.56f,3.79f,5.67f,Dark,0,11.87f,2.73f);
        }
    }
}

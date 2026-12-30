using UnityEngine;

namespace ReCivil {
    public sealed partial class Landmark {
        // Connaught Centre, now Jardine House. The glazing and the aluminium
        // modules share a grid. The dark row is an entire service floor.
        internal sealed class Connaught : Form {
            const float X=27.01f,Z=17.74f,Cut=1.57f,First=11.36f,
                Step=3.386f,Pitch=4.02f,Top=First+46*Step;
            const int Pearl=0xc8c8c4,Shade=0x848889,SteelTrim=0x9fa3a4,
                DarkMetal=0x434b51,Smoked=0x364850,BlackGlass=0x1d3036,Seal=0x242f36;
            static readonly Vector3 Up=Vector3.up;
            readonly bool close;
            public Connaught(Batch mesh,Vector3 center,float bearing,bool near)
                :base(mesh,center,bearing-32.26f*Mathf.Deg2Rad){close=near;}
            static Vector3[] Plan(float y,float inset=0){
                float x=X-inset,z=Z-inset;
                return new[]{V(-x+Cut,y,z),V(x-Cut,y,z),V(x,y,z-Cut),V(x,y,-z+Cut),
                             V(x-Cut,y,-z),V(-x+Cut,y,-z),V(-x,y,-z+Cut),V(-x,y,z-Cut)};
            }
            public void Build(){
                m.Seed=1973;
                Loft(Plan(-3,.57f),Plan(.31f,.57f),DarkMetal,42);
                Entry();
                Loft(Plan(9.19f,-.08f),Plan(First,-.08f),0xb8b8b6,42);
                var lower=Plan(First);
                for(int i=0;i<8;i++){
                    var a=lower[i];var b=lower[(i+1)%8];
                    var t=(b-a).normalized;var n=Vector3.Cross(t,Up);
                    if(i%2==1){
                        Quad(a,b,b+Up*(46*Step),a+Up*(46*Step),Pearl,41);
                        if(close){
                            // The folded corner panels have a slightly raised
                            // trailing edge and no circular openings.
                            for(int j=1;j<46;j++){
                                var d=Up*(j*Step)+n*.018f;
                                Quad(a+d,b+d,b+d+Up*.019f,a+d+Up*.019f,Shade,41);
                            }
                        }
                        continue;
                    }
                    int columns=i%4==0?12:7;
                    var start=(a+b)*.5f-t*(columns*.5f*Pitch);
                    var end=(a+b)*.5f+t*(columns*.5f*Pitch);
                    var rise=Up*(46*Step);
                    Quad(a,start,start+rise,a+rise,Pearl,41);
                    Quad(end,b,b+rise,end+rise,Pearl,41);
                    // A ray intersects both edges of the recessed socket.
                    // UV units represent one full panel, 12 or 7 across.
                    m.Face(World(start),World(end),World(end+rise),World(start+rise),Pearl,49,columns,46);
                    if(!close)continue;
                    for(int j=0;j<2;j++){
                        var r=(j==0?a:b)-t*(j==0?-.06f:.06f)+n*.024f;
                        Quad(r,r+t*.035f,r+t*.035f+rise,r+rise,Seal,41);
                        for(int k=1;k<46;k++){
                            var d=Up*(k*Step)+n*.021f;
                            var u=(j==0?a:end)+d;
                            var v=(j==0?start:b)+d;
                            Quad(u,v,v+Up*.022f,u+Up*.022f,Shade,41);
                        }
                    }
                }
                Loft(Plan(Top),Plan(Top+.62f),Pearl,41);
                Loft(Plan(Top+.62f,.11f),Plan(Top+.79f,.11f),0x72797c,42);
                Crown();
            }
            void Entry(){
                // Recess the retail edge at pavement level. The stone piers
                // carry the gallery and the foot of the upper metal panels.
                var lower=Plan(.28f,2.43f);
                var upper=Plan(9.25f,2.43f);
                Loft(lower,upper,BlackGlass,47,false);
                foreach(float level in new[]{4.28f,8.84f}){
                    var outside=Plan(level,level<5?.31f:.04f);
                    var inside=Plan(level,2.46f);
                    for(int j=0;j<8;j++)Quad(inside[j],inside[(j+1)%8],outside[(j+1)%8],outside[j],Shade,41);
                }
                Loft(Plan(4.28f,.31f),Plan(4.74f,.31f),SteelTrim,41);
                Loft(Plan(8.84f,.04f),Plan(9.2f,.04f),DarkMetal,41);
                for(int i=0;i<4;i++){
                    bool wide=i%2==0;
                    float az=-i*Mathf.PI*.5f;
                    var t=Rotate(Vector3.right,az);var n=Rotate(Vector3.forward,az);
                    Vector3 Pt(float x,float y,float inset)=>t*x+n*((wide?Z:X)-inset)+Up*y;
                    int count=wide?6:4;
                    float span=wide?7.91f:7.21f;
                    for(int j=0;j<=count;j++){
                        float x=(j-count*.5f)*span;
                        var c=Pt(x,0,1.31f);
                        Box(1.36f,1.94f,.31f,8.98f,0xb7b6b0,42,c.x,c.z,az);
                        if(!close)continue;
                        Box(1.54f,2.06f,.31f,.9f,0x848485,42,c.x,c.z,az);
                        Box(1.55f,2.09f,8.3f,8.86f,0xd5d4ce,41,c.x,c.z,az);
                        if(j==count)continue;
                        // Reflective soffit, shadow reveal and an inset light.
                        Quad(Pt(x,8.79f,2.47f),Pt(x+span,8.79f,2.47f),Pt(x+span,8.79f,.34f),Pt(x,8.79f,.34f),0x65696b,41);
                        var k=Pt(x+.5f*span,0,1.29f);
                        Box(span*.54f,.13f,8.68f,8.77f,0xffecd1,5,k.x,k.z,az);
                        for(int g=1;g<=3;g++){
                            var p=Pt(x+span*g/4,0,2.32f);
                            Box(.082f,.17f,.28f,8.8f,DarkMetal,41,p.x,p.z,az);
                            if(g!=2 || !wide || (j!=2 && j!=3))continue;
                            Box(3.72f,.47f,.31f,3.67f,Smoked,18,p.x,p.z,az);
                            Box(3.82f,.57f,3.6f,3.85f,SteelTrim,41,p.x,p.z,az);
                            for(int s=-1;s<=1;s+=2){
                                var q=p+t*(s*.21f)+n*.31f;
                                Beam(q+Up*.99f,q+Up*2.21f,.034f,Pearl,41,6);
                            }
                        }
                    }
                    if(!close)continue;
                    var d=Pt(0,0,-.102f);
                    Box(wide?48.29f:29.41f,.086f,9.31f,9.4f,DarkMetal,41,d.x,d.z,az);
                    if(i!=0)continue;
                    for(int j=-1;j<=1;j++){
                        var pole=Pt(j*3.66f,0,.71f);
                        Drum(12,.09f,.045f,4.75f,15.6f,SteelTrim,41,pole.x,pole.z);
                        Ball(pole.x,15.61f,pole.z,.086f,.084f,0xcabc91,41,5);
                    }
                }
            }
            void Crown(){
                // A recessed louvre belt separates the tower parapet from a
                // hipped enclosure. The ridge is offset from the roof edges.
                const float eave=169.52f,cap=177.65f;
                Box(47.5f,29.1f,Top+.72f,eave,Seal,41);
                Box(48.92f,30.13f,eave-.26f,eave+.11f,SteelTrim,41);
                var skirt=Rect(48.66f,29.95f,eave+.1f);
                var ridge=Rect(29.13f,9.84f,cap);
                Loft(skirt,ridge,0xd5d5d0,41);
                Box(29.22f,9.91f,cap,cap+.28f,SteelTrim,41);
                for(int i=0;i<4;i++){
                    var a=skirt[i];var b=skirt[(i+1)%4];
                    var c=ridge[i];var d=ridge[(i+1)%4];
                    Beam(a,c,.098f,Pearl,41,6);
                    if(!close)continue;
                    var normal=Vector3.Cross(b-a,c-a).normalized;
                    int count=i%2==0?40:24;
                    for(int j=1;j<count;j++){
                        var u=Vector3.Lerp(a,b,j/(float)count);
                        var v=Vector3.Lerp(c,d,j/(float)count);
                        Beam(u+normal*.021f,v+normal*.021f,.038f,0xb4b8bb,41,4);
                    }
                    var step=Vector3.Cross((b-a).normalized,Up);
                    for(int j=1;j<=5;j++){
                        float h=eave-1.45f+j*.184f;
                        var p=a+Up*(h-a.y)-step*.295f;
                        var q=b+Up*(h-b.y)-step*.295f;
                        Quad(p,q,q+Up*.049f,p+Up*.049f,Shade,41);
                    }
                }
                for(int i=-1;i<=1;i+=2){
                    Box(.62f,.61f,cap+.27f,178.29f,DarkMetal,41,i*13.52f,3.79f);
                    Drum(9,.084f,.061f,178.29f,178.54f,0x71221d,0,i*13.52f,3.79f);
                    m.ObstructionHead(World(V(i*13.52f,178.415f,3.79f)));
                    if(!close)continue;
                    Box(3.57f,2.64f,cap+.26f,178.29f,0xc5c7c4,42,i*5.59f,-.44f);
                    for(int j=-1;j<=1;j+=2){
                        float x=i*5.59f+j*.86f;
                        Drum(18,.746f,.734f,178.29f,178.42f,DarkMetal,41,x,-.44f);
                        Drum(14,.267f,.267f,178.42f,178.5f,SteelTrim,41,x,-.44f);
                    }
                }
            }
        }
    }
}

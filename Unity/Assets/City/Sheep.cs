using UnityEngine;

namespace ReCivil {
    public static partial class WildlifeArt {
        // A compact, polled downland ewe. The face, ears and lower legs
        // remain dark against the denser fleece over the poll and cheeks.
        static void SheepPose(PoseState a,Matrix4x4 map,Matrix4x4[] pose){
            float down=Mathf.SmoothStep(0,1,a.Roll),look=Mathf.Clamp01(a.Alert);
            float feed=a.Rest*(1-look)*(1-down);
            float move=a.Brace>0?0:(1-a.Rest)*(1-down);
            float stand=.549f-.048f*feed+.014f*move*Mathf.Sin(2*a.Stride);
            float height=Mathf.Lerp(stand,.22f,down)+.074f*Mathf.Sin(Mathf.PI*down);
            var tilt=Quaternion.LookRotation(a.Forward,Vector3.up)*Quaternion.AngleAxis(down*a.Side*90,Vector3.forward);
            var world=map*Matrix4x4.TRS(a.Feet+Vector3.up*(height*a.Size),tilt,Vector3.one*a.Size);
            pose[0]=world;
            float pitch=Mathf.Lerp(2-10*look+move*5*Mathf.Sin(a.Stride),76+1.7f*Mathf.Sin(a.Clock*3),feed);
            float scan=Mathf.Lerp(9*Mathf.Sin(.95f*a.Clock),a.Attention,look);
            var head=Quaternion.Euler(Mathf.Lerp(pitch,25,down),scan*(1-down),0);
            pose[1]=world*Matrix4x4.TRS(new Vector3(0,.071f-.053f*feed,.308f+.112f*feed),head,Vector3.one);
            int slot=2;
            for(int end=1;end>=-1;end-=2){
                for(int side=-1;side<=1;side+=2){
                    float phase=a.Stride+(side<0?Mathf.PI:0)+(end<0?2.33f:0);
                    float lift=Mathf.Max(0,Mathf.Cos(phase))*move;
                    var top=new Vector3(side*.119f,-.024f,end*.302f);
                    var toe=new Vector3(side*.126f,-stand+.084f*lift,
                        end*.333f-.138f*Mathf.Sin(phase)*move+.015f*feed*end+down*.10f*end);
                    var knee=Vector3.Lerp(top,toe,.55f);
                    knee.z+=end*(.035f+.091f*lift+.095f*down);
                    pose[slot++]=Limb(world,top,knee,1);
                    // Stabilise hoof yaw even when the shin passes vertical.
                    var shin=toe-knee;
                    var rotation=Quaternion.FromToRotation(Vector3.down,shin)*Quaternion.AngleAxis(180,Vector3.right);
                    pose[slot++]=world*Matrix4x4.TRS(knee,rotation,
                        new Vector3(1,shin.magnitude,1));
                }
            }
        }

        public sealed partial class Sculpt {
            const int Fleece=0xe2d6bd, WoolShade=0xbfae95, Poll=0xf1e8d5, MaskCoat=0x453934;
            void SheepPart(int slot){
                if(slot==0)SheepFleece();
                else if(slot==1)SheepFace();
                else if(slot%2==0){
                    bool rear=slot>=6;
                    float w=rear?.087f:.063f;
                    Ball(0,.23f,0,w,.57f,Fleece,0,9,1.29f);
                    Drum(10,w*.88f,.039f,.30f,.81f,WoolShade);
                    Drum(10,.043f,.03f,.73f,1.05f,MaskCoat);
                    Ball(0,.98f,0,.035f,.14f,0x52473f,0,5,1.21f);
                }else{
                    Drum(9,.028f,.018f,-.04f,.76f,MaskCoat);
                    Drum(9,.018f,.027f,.76f,.89f,0x362b28);
                    for(int side=-1;side<=1;side+=2)
                        Ball(.013f*side,.902f,-.014f,.0154f,.083f,0x282524,0,5,2.55f);
                }
                SheepNormals(slot==0);
            }
            void SheepNormals(bool wool){
                var sum=new System.Collections.Generic.Dictionary<Vector3,Vector3>();
                for(int i=0;i<m.V.Count;i++){
                    sum.TryGetValue(m.V[i],out var n);
                    sum[m.V[i]]=n+m.Normals[i];
                }
                for(int i=0;i<m.V.Count;i++){
                    var average=sum[m.V[i]].normalized;
                    var n=m.Normals[i];
                    if(Vector3.Dot(average,n)>(wool?.42f:.63f))
                        m.Normals[i]=(average+(wool?.13f:.06f)*n).normalized;
                }
            }
            void SheepFleece(){
                // Irregular locks follow the shoulders, flank and hindquarter.
                // Use a continuous surface instead of an array of intersecting balls.
                const int sides=44,steps=54;
                Vector3 Point(int j,int k){
                    float t=j/(float)steps,z=t*1.012f-.52f;
                    float a=(k%sides)*Mathf.PI*2/sides;
                    float end=Mathf.Clamp01((Mathf.Abs(z+.014f)-.289f)/.217f);
                    float section=Mathf.Sqrt(1-end*end);
                    float shoulder=Mathf.Exp(-85*(z-.282f)*(z-.282f));
                    float rump=Mathf.Exp(-47*(z+.322f)*(z+.322f));
                    float top=Mathf.Cos(a),outward=Mathf.Sin(a);
                    float fold=Mathf.Sin(a*11+t*7.7f+.66f*Mathf.Sin(45*t));
                    float lock2=Mathf.Cos(19*a-6*t+.81f*Mathf.Sin(t*72));
                    float wool=.0058f*fold*Mathf.Cos(56*t+outward*2+Mathf.Sin(a*3))+
                        .0026f*lock2+.0023f*Mathf.Sin(62*t+a*6+.4f*Mathf.Cos(a*5+t*19));
                    float w=.187f+.021f*rump+.005f*shoulder+wool;
                    float depth=.235f+.013f*shoulder+.008f*rump+.017f*Mathf.Max(0,-top)+wool;
                    return V(w*outward*section,.018f*shoulder+.013f*rump+depth*top*section,z);
                }
                for(int k=0;k<sides;k++){
                    int band=Mathf.Min(k,sides-k-1);
                    for(int j=0;j<steps;j++){
                        int dye=band<6?Poll:band>16?WoolShade:band>12?0xd6c7af:Fleece;
                        if(band<14 && Mathf.Sin(k*5.177f+j*1.92f)>.96f)dye=band<6?0xede2cb:0xded1b7;
                        var a=Point(j,k);var b=Point(j+1,k);
                        var c=Point(j+1,k+1);var d=Point(j,k+1);
                        if(j==0)m.Tri(a,b,c,dye);
                        else if(j==steps-1)m.Tri(a,b,d,dye);
                        else m.Face(a,b,c,d,dye);
                    }
                }
                Ball(0,.015f,-.507f,.057f,.096f,0xd4c2a5,0,7,.83f);
                Ball(0,-.047f,-.526f,.041f,.081f,0xcabba3,0,6,.91f);
            }
            void SheepFace(){
                Ball(0,.049f,.093f,.146f,.175f,Fleece,0,9,1.27f);
                Ball(0,.139f,.208f,.123f,.144f,Poll,0,8,1.13f);
                // A single tapered surface joins the brow, cheeks and lips.
                float[] centres={.135f,.155f,.147f,.128f,.088f,.049f,.018f,-.005f,-.008f};
                float[] widths={.027f,.088f,.102f,.094f,.081f,.067f,.055f,.048f,.026f};
                float[] heights={.042f,.101f,.117f,.115f,.1f,.083f,.064f,.041f,.024f};
                float[] stations={.202f,.259f,.304f,.351f,.396f,.433f,.467f,.499f,.515f};
                const int count=20;
                Vector3 Muzzle(int i,int k){
                    float angle=(k%count)*(2*Mathf.PI/count);
                    float c=Mathf.Cos(angle);
                    return V(Mathf.Sin(angle)*widths[i]*(1-.08f*c),
                        centres[i]+heights[i]*c,stations[i]+.009f*c);
                }
                for(int k=0;k<count;k++){
                    for(int i=0;i<8;i++){
                        int colour=i==7?0x302928:k>6 && k<14?0x3f342f:MaskCoat;
                        m.Face(Muzzle(i,k),Muzzle(i+1,k),Muzzle(i+1,k+1),Muzzle(i,k+1),colour);
                    }
                    m.Tri(V(0,-.009f,.52f),Muzzle(8,k+1),Muzzle(8,k),0x302928);
                    m.Tri(V(0,.135f,.202f),Muzzle(0,k),Muzzle(0,k+1),MaskCoat);
                }
                Ball(0,.218f,.298f,.106f,.074f,Poll,0,8,.97f);
                for(int side=-1;side<=1;side+=2){
                    Ball(.072f*side,.155f,.265f,.054f,.076f,Fleece,0,6,1.14f);
                    Ball(.019f*side,-.028f,.493f,.029f,.023f,0x302928,0,6,.63f);
                    Ball(.021f*side,-.003f,.515f,.008f,.005f,0x191715,0,5,.49f);
                    Ball(.089f*side,.157f,.357f,.012f,.014f,0xc2a16c,0,6,1.21f);
                    Ball(.099f*side,.157f,.361f,.005f,.005f,0x221e1d,0,5,2.35f);
                    Ball(.102f*side,.162f,.366f,.002f,.002f,0xffedd0,0,4);
                    var root=V(.069f*side,.202f,.29f);
                    var tip=V(.213f*side,.168f,.262f);
                    Vector3 Rim(int j,int i){
                        float t=j/8f,curve=Mathf.Sin(t*Mathf.PI);
                        float a=(i%12)*Mathf.PI/6;
                        var c=Vector3.Lerp(root,tip,t);
                        c.y+=curve*(.023f+.026f*Mathf.Cos(a));
                        c.z+=curve*(.032f*Mathf.Sin(a)*side-.012f);
                        return c;
                    }
                    for(int j=0;j<8;j++)for(int k=0;k<12;k++){
                        var a=Rim(j,k);var b=Rim(j,k+1);
                        var c=Rim(j+1,k+1);var d=Rim(j+1,k);
                        int colour=(side==1?k<5:k>=7)&&j>1&&j<7?0x96786c:MaskCoat;
                        if(j==0)m.Tri(a,c,d,colour);
                        else if(j==7)m.Tri(a,b,c,colour);
                        else m.Face(a,b,c,d,colour);
                    }
                }
            }
        }
    }
}

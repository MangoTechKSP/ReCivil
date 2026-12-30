using UnityEngine;

namespace ReCivil {
    public sealed partial class Landmark {
        // Treat UT zero as the start of the first day of a repeating week.
        // This visual schedule intentionally has no external calendar service.
        public static int TaipeiEvening(double universalTime){
            double local = universalTime + 28800.0;
            double day = System.Math.Floor(local / 86400.0);
            int hour = (int)((local - day * 86400.0) / 3600.0);
            if(hour < 12 || hour >= 23)return -1;
            return ((int)(day % 7) + 7) % 7;
        }
        public static Vector4 TaipeiTint(int day){
            switch(day){
                case 0:return new Vector4(1,.105f,.068f,1);
                case 1:return new Vector4(1,.398f,.056f,1);
                case 2:return new Vector4(1,.81f,.124f,1);
                case 3:return new Vector4(.115f,.91f,.403f,1);
                case 4:return new Vector4(.098f,.48f,1,1);
                case 5:return new Vector4(.275f,.154f,1,1);
                case 6:return new Vector4(.728f,.246f,1,1);
                default:return Vector4.zero;
            }
        }

        // Heights from the construction supervision report. The two upper
        // galleries, aluminium fins and mast service gear use fitted dimensions.
        const float Observatory91=390.6f,Top101=438,Roof101=448;
        const int Jade101=0x4f8381,Shadow101=0x263d42,Alloy101=0xa5c5bf,Wash101=51;
        void Lantern101(){
            float save=yaw;
            // The outdoor terrace wraps a smaller glazed tower. Preserve
            // space between the occupied shaft, rails and the screened plant.
            float[] levels={Observatory91,399.9f,417.4f,430.3f,Top101,442,Roof101};
            float[] sizes={37.9f,37.9f,35.1f,33.5f,32.6f,29.4f,28.2f};
            for(int j=0;j<levels.Length-1;j++){
                float lo=levels[j],hi=levels[j+1];
                float w=sizes[j],n=sizes[j+1];
                float baseLine=j==0?lo:lo+.14f;
                var lower=Rect(w,w,baseLine);var upper=Rect(n,n,hi-.23f);
                for(int i=0;i<4;i++){
                    int k=(i+1)%4;
                    m.Face(World(lower[i]),World(lower[k]),World(upper[k]),World(upper[i]),
                        j>=4?Shadow101:Jade101,j==5?41:j==4?18:3,33,3.9f*(j==0?2:j==1?4:j==2?3:j==3?2:1),j*15.6f);
                }
                Box(n+.64f,n+.64f,hi-.23f,hi+.14f,0x688a86,41);
                if(j==3||j==5)Box(n+.72f,n+.72f,hi-.14f,hi-.03f,0x85a7a2,Wash101);
            }
            // Narrow service plinth, octagonal pedestal and five telescoped
            // mast sections. No opaque slabs stacked on top of the beacon.
            Drum(8,10.85f,9.96f,448.14f,452.4f,Shadow101,41);
            Drum(8,10.32f,9.1f,452.4f,453.04f,Alloy101,41);
            Drum(16,7.48f,6.84f,453.04f,459.8f,0x436c6d,41);
            Drum(16,7.1f,6.5f,459.8f,460.0f,0x96c0ba,Wash101);
            float[] floors={460,469.4f,478.6f,487.6f,495.2f,501.4f};
            for(int j=0;j<5;j++){
                float h=floors[j],hi=floors[j+1],r=5.12f-j*.86f;
                Drum(12,r,r-.72f,h,hi,0x747f81,41);
                Drum(12,r+.71f,r+.57f,h+.09f,h+.43f,Alloy101,41);
                if(far)continue;
                for(int p=0;p<12;p++){
                    float a=p*Mathf.PI/6;
                    Beam(Polar(r,h+.43f,a),Polar(r-.72f,hi,a),.095f,0xbed1cd,41,4);
                    Beam(Polar(r+.48f,h+.4f,a),Polar(r+.48f,h+1.35f,a),.046f,Steel,41,4);
                    Beam(Polar(r+.48f,h+1.35f,a),Polar(r+.48f,h+1.35f,a+Mathf.PI/6),.045f,Steel,41,4);
                }
            }
            Drum(8,.8f,.21f,501.4f,507.58f,Alloy101,41);
            Drum(8,.22f,.16f,507.58f,508,0x71221d,0);
            m.ObstructionHead(World(V(0,507.79f,0)));
            if(far)return;
            for(int side=0;side<4;side++){
                yaw=save+side*Mathf.PI*.5f;
                // Screen doors and route from the lift lobby to the outer walk.
                for(int pair=-1;pair<=1;pair+=2){
                    float x=pair*6.2f;
                    Box(4.8f,2.95f,Observatory91,394.6f,0x36616d,18,x,20.3f);
                    Box(5.23f,3.65f,394.6f,395,Alloy101,41,x,20.54f);
                    for(int i=-1;i<=1;i++)Box(.085f,.15f,Observatory91,394.6f,Alloy101,41,x+i*2.28f,21.78f);
                }
                Box(60,.19f,Observatory91,391.12f,Shadow101,41,0,29.91f);
                for(int i=-10;i<=10;i++){
                    float x=2.99f*i;
                    Beam(V(x,391.12f,29.91f),V(x,393.44f,29.77f),.057f,Alloy101,41,5);
                }
                for(int i=0;i<4;i++){
                    float y=391.34f+.68f*i;
                    float z=29.90f-.04f*i;
                    Beam(V(-29.9f,y,z),V(29.9f,y,z),.033f,Alloy101,41,4);
                }
                for(int i=-4;i<=4;i++){
                    for(int j=0;j<4;j++){
                        float r=sizes[j]*.5f,t=sizes[j+1]*.5f;
                        Beam(V(r*i*.234f,levels[j],r+.13f),
                             V(t*i*.234f,levels[j+1],t+.13f),
                             i%2==0?.194f:.108f,0x82a6a4,41,5);
                    }
                    Box(.21f,.32f,442,448,Alloy101,41,i*3.48f,14.73f);
                }
                // Narrow aluminium plant louvres rake inwards with the lantern.
                for(int i=0;i<11;i++){
                    float y=442.33f+.49f*i,r=14.7f-(y-442)*.1f;
                    Box(2*r,.20f,y,y+.122f,0x587672,41,0,r+.042f);
                }
                for(int sign=-1;sign<=1;sign+=2){
                    float u=sign*8.65f;
                    Box(1.12f,1.7f,448.14f,449.2f,Shadow101,41,u,10.95f);
                    Beam(V(u,449.2f,10.95f),V(u,455.44f,10.95f),.063f,Alloy101,41,5);
                    Beam(V(u,451.35f,10.95f),V(u+sign*.66f,451.35f,10.95f),.056f,Steel,41,4);
                }
                for(int n=-1;n<=1;n+=2){
                    float x=n*3.82f;
                    Beam(V(1.56f*x,453.04f,6.8f),V(x,460,4.06f),.21f,Alloy101,41,6);
                }
            }
            yaw=save;
        }
    }
}

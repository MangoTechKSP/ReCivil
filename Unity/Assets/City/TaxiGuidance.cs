using UnityEngine;

namespace ReCivil {
    public sealed partial class AirfieldArt {
        // The two lead-in curves are tangent to the parallel lane and its
        // transverse returns. Keep their paint inside both support rectangles.
        const int TaxiBlue=0x3475ff, TaxiGreen=0x29df8b;
        const float GuidanceHeight=.042f;

        // Flush paint and wear share one batch with the pavement. All
        // distances are measured from the centreline. No added wheel deck.
        const int AsphaltGrain=59;
        const int Shoulder=0x494c4f, PaintEdge=0xd9a337;
        void LaneFinish(TaxiPlan plan,float r,float run){
            float x=plan.Spine;
            int sign=plan.Side;
            float corner=Mathf.Abs(x)-r;
            float straight=corner-plan.Edge;
            float opening=0;
            if(plan.Apron){
                plan.Rectangle(3,out _,out _,out _,out float depth);
                opening=depth*.5f;
            }
            void SideRun(float offset,float w,int color,float y,bool clear=false){
                float gap=clear && offset>0?opening:0;
                if(gap==0)Patch(x+sign*offset,0,w,run*2,color,y,AsphaltGrain);
                else if(run>gap)for(int k=-1;k<=1;k+=2)
                    Patch(x+sign*offset,k*(gap+run)*.5f,w,run-gap,color,y,AsphaltGrain);
            }
            SideRun(11.18f,1.64f,Shoulder,-.01f,true);
            // The inside edge of the lane stops at the two return openings.
            Patch(x-sign*11.18f,0,1.64f,2*(plan.Exit-13),Shoulder,-.01f,AsphaltGrain);
            for(int i=0;i<2;i++){
                float inset=9.94f+.31f*i;
                SideRun(inset,.14f,PaintEdge,.021f,true);
                Patch(x-sign*inset,0,.14f,2*(plan.Exit-inset),PaintEdge,.021f);
            }
            if(near){
                SideRun(0,.56f,0x35373a,.011f);
                for(int k=-1;k<=1;k+=2){
                    SideRun(k*3.14f,1.05f,0x525557,-.006f);
                    SideRun(k*3.22f,.29f,0x4f5054,.002f);
                }
                // Staggered courses avoid a full-width repeated bar pattern.
                for(int k=-1;k<=1;k+=2){
                    float limit=run-17;
                    for(float z=-limit+23+k*9;z<limit-8;z+=109+17*k){
                        float len=Mathf.Min(limit-z,8+Mathf.Abs(z%23));
                        float offset=5.9f+Mathf.Abs(z%2);
                        Patch(x+k*offset,z+len*.5f,2.7f,len,0x56595a,-.005f,AsphaltGrain);
                        Patch(x+k*(offset+1.32f),z+len*.5f,.065f,len,0x45484a,.002f);
                    }
                }
            }
            for(int side=-1;side<=1;side+=2){
                float z=side*plan.Exit;
                // Follow a constant-radius outer shoulder on both turns.
                // Use the same sampling angles on both boundaries of a band.
                void Sweep(float offset,float w,int col,float y,bool shoulder=false){
                    float outer=r+offset+w*.5f,inner=outer-w;
                    float along=sign*(plan.Edge+straight*.5f);
                    Patch(along,z+side*offset,straight,w,col,y,AsphaltGrain);
                    int detail=near?12:5;
                    Vector3 Vertex(float d,float a){
                        float c=Mathf.Cos(a),s=Mathf.Sin(a);
                        if(shoulder && d==outer)d=Mathf.Min((r+12)/Mathf.Max(.001f,c),(r+13)/Mathf.Max(.001f,s));
                        return V(sign*(corner+d*c),y,side*(run+d*s));
                    }
                    for(int i=0;i<detail;i++){
                        float a=.5f*Mathf.PI*i/detail,b=.5f*Mathf.PI*(i+1)/detail;
                        if(side!=sign){float tmp=b;b=a;a=tmp;}
                        m.Face(Vertex(inner,a),Vertex(inner,b),Vertex(outer,b),Vertex(outer,a),col,AsphaltGrain);
                    }
                }
                Sweep(11.68f,2.64f,Shoulder,-.009f,true);
                float reach=Mathf.Abs(x)-plan.Edge;
                float innerWidth=reach-12;
                Patch(sign*(plan.Edge+innerWidth*.5f),z-side*11.68f,innerWidth,2.64f,Shoulder,-.009f,AsphaltGrain);
                for(int j=0;j<2;j++){
                    float inset=9.94f+.31f*j;
                    Sweep(inset,.14f,PaintEdge,.021f);
                    Patch(sign*(plan.Edge+(reach-inset)*.5f),z-side*inset,reach-inset,.14f,PaintEdge,.021f);
                }
                if(!near)continue;
                Sweep(0,.56f,0x35373a,.011f);
                for(int t=-1;t<=1;t+=2){
                    Sweep(t*3.14f,1.05f,0x515456,-.006f);
                    Sweep(t*3.22f,.29f,0x494d50,.002f);
                }
                // Black contrast panel below the two solid and two broken lines.
                float stop=plan.Edge+Mathf.Min(22,straight*.52f);
                Patch(sign*stop,z,2.04f,21.45f,0x353638,.006f,AsphaltGrain);
                if(!plan.Lit)continue;
                for(int j=1;j<=3;j++){
                    float a=Mathf.PI*j/8;
                    TaxiShoulder(sign*(corner+(r+11.55f)*Mathf.Cos(a)),side*(run+(r+11.55f)*Mathf.Sin(a)));
                }
            }
        }

        void TaxiGuidance(TaxiPlan plan){
            float x=plan.Spine,half=plan.Exit;
            float link=Mathf.Abs(x)-plan.Edge;
            if(link<=2 || half<=16)return;
            int sign=plan.Side;
            float r=Mathf.Min(11,.29f*link);
            float run=half-r;
            if(r>=5 && half>24 && link>16)LaneFinish(plan,r,run);
            float stripe=near?.22f:.3f;
            Patch(x,0,stripe,run*2,Yellow,GuidanceHeight);
            for(int side=-1;side<=1;side+=2){
                float z=side*half;
                Patch(sign*(plan.Edge+(link-r)*.5f),z,link-r,stripe,Yellow,GuidanceHeight);
                // Grow towards the runway from the parallel centreline.
                Vector3 Bend(float rad,float a){
                    return V(x+sign*(rad*Mathf.Cos(a)-r),GuidanceHeight,side*(run+rad*Mathf.Sin(a)));
                }
                int steps=near?12:5;
                for(int k=0;k<steps;k++){
                    float a=.5f*Mathf.PI*k/steps,b=.5f*Mathf.PI*(k+1)/steps;
                    if(side!=sign){float swap=b;b=a;a=swap;}
                    m.Face(Bend(r-.5f*stripe,a),Bend(r-.5f*stripe,b),Bend(r+.5f*stripe,b),Bend(r+.5f*stripe,a),Yellow);
                }
                float stop=plan.Edge+Mathf.Min(22,(link-r)*.52f);
                // From the lane a pilot reaches both solid lines first.
                for(int k=0;k<2;k++){
                    Patch(sign*(stop+.235f+.47f*k),z,.23f,23,Yellow,.054f);
                    if(near)for(int i=-6;i<=6;i++)
                        Patch(sign*(stop-.235f-.47f*k),z+1.8f*i,.23f,.94f,Yellow,.054f);
                }
                if(near){
                    float last=Mathf.Abs(x)-r;
                    for(float d=stop+2.2f;d<last-1.2f;d+=4.4f){
                        Patch(sign*d,z-.52f,2.18f,.16f,Yellow,GuidanceHeight);
                        Patch(sign*d,z+.52f,2.18f,.16f,Yellow,GuidanceHeight);
                    }
                }
                if(!plan.Lit)continue;
                for(int j=1;j<4;j++){
                    var p=Bend(r,Mathf.PI*j/8);
                    TaxiInset(p.x,p.z);
                }
                int lamps=Mathf.Max(2,Mathf.CeilToInt((link-r)/12));
                for(int j=0;j<lamps;j++){
                    float d=plan.Edge+(j+.5f)*(link-r)/lamps;
                    if(Mathf.Abs(stop-d)>1.1f)TaxiInset(sign*d,z);
                }
                // Blue fittings flank the exit. Leave the protected strip
                // and its existing white and amber edge optics clear.
                for(float d=plan.Edge+9;d<Mathf.Abs(x)-16;d+=15){
                    TaxiShoulder(sign*d,z-13.35f);
                    TaxiShoulder(sign*d,z+13.35f);
                }
            }
            if(!plan.Lit)return;
            float apronHalf=0,apronCentre=0;
            if(plan.Apron)plan.Rectangle(3,out _,out apronCentre,out _,out apronHalf);
            int greens=Mathf.CeilToInt(2*run/(near?22:44));
            for(int i=0;i<=greens;i++)TaxiInset(x,Mathf.Lerp(-run,run,(float)i/greens));
            int blues=Mathf.CeilToInt(2*half/(near?45:60));
            for(int i=0;i<=blues;i++){
                float z=Mathf.Lerp(-half,half,(float)i/blues);
                if(Mathf.Abs(z)<half-14)TaxiShoulder(x-sign*12.3f,z);
                if(Mathf.Abs(z)<half-14 && (!plan.Apron || Mathf.Abs(z-apronCentre)>apronHalf*.5f+2))
                    TaxiShoulder(x+sign*12.3f,z);
            }
        }
        void TaxiInset(float x,float z){
            if(near)Patch(x,z,.43f,.43f,0x393c3d,.024f);
            float w=near?.21f:.48f;
            Patch(x,z,w,w,TaxiGreen,.072f,5);
        }
        void TaxiShoulder(float x,float z){
            float w=near?.12f:.24f;
            if(near)Patch(x,z,.43f,.43f,0x4c504d,.014f);
            // Low intensity from above and two-sided along the lane. A
            // small shared batch avoids lights, transforms and per-lamp ticks.
            Patch(x,z,2*w,2*w,TaxiBlue,.29f,5);
            if(!near)return;
            var a=V(x-w,.075f,z-w);var b=V(x+w,.075f,z+w);
            var h=Vector3.up*.215f;
            m.Face(a,b,b+h,a+h,TaxiBlue,5);
            m.Face(b,a,a+h,b+h,TaxiBlue,5);
        }
    }
}

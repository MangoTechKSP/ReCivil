using UnityEngine;

namespace ReCivil {
    public sealed partial class Landmark {
        // Apple Park, Cupertino. OSM relation 5281838 and pond 518097327.
        // Survey and reference notes are in docs/apple-park.md.
        const float CampusFloor=5.2f;
        const int CanopyWhite=0xe8e6df,CampusFrame=0x879398,Graphite=0x39454c;
        void Campus() {
            // Each sector contains thirteen curved bays. Every second sample
            // can disappear at distance without moving a mullion or doorway.
            int halves=far?1:2,count=104*halves;
            float pitch=Mathf.PI*2/count;
            for(int i=0;i<count;i++){
                float a=Mathf.PI*.25f-i*pitch,b=a-pitch;
                int zone=(i+count/2)%(count/8);
                int along=Mathf.Min(zone,count/8-1-zone);
                bool hall=along<halves*2 && (i<2*halves||i>=count-2*halves);
                bool entry=along<halves && !hall;
                CampusFace(a,b,i,halves,1,hall,entry);
                CampusFace(b,a,i,halves,-1,hall,entry);
                CampusRoof(a,b,i,halves,entry,hall);
            }
            if(!far)CampusCafe();
            Drum(far?28:72,24.66f,24.66f,-1,.13f,0x507573,0,-63.3f,53);
            if(far)return;
            // A shallow stone lip around the pond. Keep the lawn and walkways
            // open to avoid an invisible collision disc in the courtyard.
            for(int i=0;i<72;i++){
                float a=i*Mathf.PI/36,b=(i+1)*Mathf.PI/36;
                var off=V(-63.3f,0,53);
                Quad(off+Polar(24.55f,.16f,a),off+Polar(24.55f,.16f,b),
                     off+Polar(25.12f,.23f,b),off+Polar(25.12f,.23f,a),0x968e7c);
            }
        }

        void CampusFace(float a,float b,int i,int halves,int sign,bool hall,bool entry){
            bool outer=sign>0;
            float radius=outer?238.35f:183.16f;
            float lip=outer?241.48f:180.02f;
            float front=hall && outer?232:radius;
            float back=front-sign*(entry?9.8f:4.92f);
            float width=(outer?8:6)*1.65f/halves;
            float start=(outer?i:104*halves-i-1)*width;
            int side=outer?0:1;
            m.Seed=284+side*140;
            CampusWall(a,b,radius,-6,.085f,0x908b84);
            if(hall) {
                if(far) {
                    CampusWall(a,b,front,.08f,20.8f,0x526c76,47,width,15.6f,start);
                    CampusSkin(a,b,front,lip,20.65f,20.53f,0xb79572);
                } else {
                    // Four-height restaurant. At the NE entrance two wide
                    // leaves run on parallel curved tracks, with no floor fins.
                    float rail=outer?front+.22f:front-.22f;
                    CampusWindow(a,b,front,.1f,outer?16.1f:20.74f,0x97afaf);
                    if(outer){
                        CampusWall(a,b,front,16.08f,20.8f,0x5e7781,18);
                        CampusWall(a,b,rail,15.8f,16.18f,Graphite);
                        CampusSkin(a,b,radius+.12f,front+.05f,.08f,.09f,0xbcb7a8);
                        CampusSkin(a,b,rail+.42f,rail-.42f,.125f,.125f,Graphite);
                        CampusSkin(a,b,rail+.095f,rail-.095f,.135f,.135f,CampusFrame);
                    }
                    float thickness=(i%halves==0)?.085f:.032f;
                    Beam(Polar(front,.1f,a),Polar(front,20.74f,a),thickness,CampusFrame,0,6);
                    int lit=m.V.Count;
                    CampusSkin(a,b,front+sign*.05f,206,.09f,.1f,0xbdb9ad,5);
                    CampusGain(lit,48);
                    CampusSkin(a,b,206,lip,20.62f,20.55f,0xb79572,5);
                    CampusGain(m.V.Count-4,71);
                    if(i%halves==0)Beam(Polar(front-sign*2,20.33f,a),Polar(205.7f,20.33f,a),.18f,0x887968);
                }
                CampusWall(a,b,lip,20.53f,20.81f,CanopyWhite);
                return;
            }
            if(far){
                CampusWall(a,b,radius,.08f,20.8f,entry?0x9c805f:0x526875,entry?47:3,width,15.6f,start);
                for(int k=1;k<=4;k++){
                    float h=k*CampusFloor;
                    CampusWall(a,b,lip,h-.23f,h,CanopyWhite);
                    CampusSkin(a,b,lip,radius,h,h-.014f,0xc5c4bd);
                    CampusSkin(a,b,radius,lip,h-.57f,h-.23f,0xc1c0b9);
                }
                return;
            }
            CampusWindow(a,b,front,.1f,20.72f,0xa9bec3);
            CampusWall(a,b,back,.08f,20.8f,entry?0x9c7854:0x425867,entry?47:3,width,15.6f,start);
            // Small glass butt joints stay inside the glass. The deep white
            // fin is a tapered section with a recessed track and soffit.
            if(i%halves==0){
                Beam(Polar(front,.09f,a),Polar(front,20.79f,a),.046f,Graphite,0,4);
                Beam(Polar(front-sign*1.92f,.09f,a),Polar(front-sign*1.92f,20.78f,a),.245f,CanopyWhite,0,8);
            }
            CampusSkin(a,b,lip,back,.081f,.082f,0xb3b2ab);
            for(int k=1;k<=4;k++){
                float h=CampusFloor*k;
                CampusSkin(a,b,lip,back,h-.03f,h-.01f,0xc5c4bd);
                CampusWall(a,b,lip,h-.206f,h-.027f,CanopyWhite);
                CampusSkin(a,b,front,lip,h-.576f,h-.208f,0xc1c0b9);
                CampusWall(a,b,front+sign*.04f,h-.663f,h-.39f,Graphite);
                CampusSkin(a,b,back,front,h-.48f,h-.57f,entry?0xba9467:0xa29f93);
                float strip=front-1.33f*sign;
                CampusWall(a,b,strip,h-.594f,h-.52f,entry?0xffd39a:0xdce7e8,5);
                if(k==4)continue;
                float st=front-.09f*sign;
                CampusWall(a,b,st,h+.028f,h+.112f,CampusFrame);
            }
            if(entry){
                // Paired doors, half-height rails and a sheltered lobby.
                for(int j=0;j<4;j++){
                    float t=a+(b-a)*j*.25f;
                    Beam(Polar(radius,.1f,t),Polar(radius,4.39f,t),.056f,CampusFrame,0,4);
                    if(j==1||j==3){
                        float u=t+(b-a)*.014f;
                        Beam(Polar(radius+sign*.105f,.98f,u),Polar(radius+sign*.105f,1.78f,u),.033f,CanopyWhite);
                    }
                }
                CampusSkin(a,b,lip+sign*2.66f,lip,.035f,.078f,0xb8b3a9);
            }
        }

        void CampusWindow(float a,float b,float r,float low,float high,int shade){
            GlassQuad(Polar(r,low,a),Polar(r,low,b),Polar(r,high,b),Polar(r,high,a),shade);
        }
        void CampusWall(float a,float b,float r,float low,float high,int tone,int style=0,
                        float width=-1,float height=-1,float offset=0){
            m.Face(World(Polar(r,low,a)),World(Polar(r,low,b)),World(Polar(r,high,b)),World(Polar(r,high,a)),
                tone,style,width,height,0,offset);
        }
        void CampusSkin(float a,float b,float r0,float r1,float y0,float y1,int tone,int style=0){
            Quad(Polar(r0,y0,a),Polar(r0,y0,b),Polar(r1,y1,b),Polar(r1,y1,a),tone,style);
        }

        void CampusRoof(float a,float b,int i,int halves,bool entry,bool hall){
            // Paired PV tables, two recessed drainage channels and a raised
            // ridge lantern. Do not draw opaque panels beneath the lantern.
            CampusSkin(a,b,241.48f,180.02f,20.81f,20.81f,0xb0b4b4);
            int cell=i/halves;
            int frame=(cell%13+13)%13;
            bool gallery=entry||hall;
            for(int side=0;side<2;side++){
                bool outside=side==0;
                float start=outside?239.42f:198.77f;
                float end=outside?211.9f:181.74f;
                float lo=outside?21.03f:22.83f,hi=outside?22.83f:21.03f;
                int colour=gallery?0x78929d:outside?0x344451:0x304353;
                if(far){
                    CampusSkin(a,b,start,end,lo,hi,colour,gallery?18:16);
                    continue;
                }
                int rows=gallery?2:outside?4:3;
                float gap=.00049f;
                for(int j=0;j<rows;j++){
                    float p=(float)j/rows,q=(float)(j+1)/rows;
                    float r=Mathf.Lerp(start,end,p)-.065f,t=Mathf.Lerp(start,end,q)+.065f;
                    float l=Mathf.Lerp(lo,hi,p),h=Mathf.Lerp(lo,hi,q);
                    CampusSkin(a-gap,b+gap,r,t,l,h,colour,gallery?18:16);
                    CampusSkin(a,b,r+.065f,r-.074f,l-.018f,l-.012f,CampusFrame);
                }
                CampusSkin(a,b,start,end,lo-.2f,hi-.2f,Graphite);
                CampusSkin(a+gap,a-gap,start,end,lo+.03f,hi+.03f,entry||frame==5?CanopyWhite:CampusFrame);
                if(i%halves==0){
                    Beam(Polar(start,lo+.067f,a),Polar(end,hi+.067f,a),.073f,CanopyWhite,0,4);
                    if(!gallery)for(int k=1;k<=3;k++){
                        float f=k*.25f;
                        float rad=Mathf.Lerp(start,end,f),y=Mathf.Lerp(lo,hi,f);
                        Beam(Polar(rad,y-.04f,a),Polar(rad,20.83f,a),.092f,Graphite,0,4);
                    }
                }
            }
            CampusSkin(a,b,211.13f,205.21f,22.87f,24,0x80969d,18);
            CampusSkin(a,b,205.21f,199.48f,24,22.87f,0x859ca5,18);
            CampusWall(a,b,211.13f,20.8f,22.88f,0x8c9fa5,18);
            CampusWall(b,a,199.48f,20.8f,22.88f,0x8c9fa5,18);
            if(far)return;
            CampusSkin(a+.0004f,a-.0004f,211.16f,205.2f,22.91f,24.01f,CanopyWhite);
            CampusSkin(a+.0004f,a-.0004f,205.2f,199.46f,24.01f,22.91f,CanopyWhite);
            CampusWall(a,b,239.43f,20.8f,21.05f,CampusFrame);
            CampusWall(b,a,181.74f,20.8f,21.05f,CampusFrame);
            if(frame==5 && i%halves==0){
                var v=Polar(210.85f,0,a);
                Drum(8,.36f,.26f,22.83f,23.44f,Graphite,0,v.x,v.z);
                Drum(8,.49f,.44f,23.44f,23.52f,CampusFrame,0,v.x,v.z);
            }
        }

        void CampusGain(int from,byte level){
            for(int k=from;k<m.V.Count;k++)m.SetLamp(k,level);
        }

        void CampusCafe(){
            const float axis=Mathf.PI*.25f;
            float span=Mathf.PI/26;
            // Steel fins and rollers on both leaves of the restaurant opening.
            for(int i=-8;i<=8;i++){
                float t=axis+i*span/8;
                float rail=Mathf.Abs(i)==8?.19f:i==0?.115f:.043f;
                Beam(Polar(232.04f,.16f,t),Polar(232.04f,16.25f,t),rail,Graphite,0,6);
                var v=Polar(232.32f,0,t);
                Box(.48f,.64f,.151f,.48f,CampusFrame,0,v.x,v.z,t);
                if((i&1)==0){
                    var column=Polar(221.22f,0,t);
                    Drum(10,.35f,.31f,.105f,20.62f,0xc8c5bd,0,column.x,column.z);
                    Beam(Polar(219.35f,19.48f,t),Polar(231.78f,19.48f,t),.124f,CampusFrame);
                }
            }
            for(int j=-1;j<=1;j+=2){
                float t=axis+j*span;
                var a=Polar(183.15f,.1f,t);var b=Polar(238.24f,.1f,t);
                if(j<0){var temp=a;a=b;b=temp;}
                Quad(a,b,b+Vector3.up*20.52f,a+Vector3.up*20.52f,0x946f51,5);
                CampusGain(m.V.Count-4,78);
                for(int k=0;k<3;k++){
                    float u=axis+j*(span+.0012f*k);
                    Beam(Polar(232f,.16f,u),Polar(232f,20.41f,u),.125f,CampusFrame);
                }
            }
            // Timber galleries line the sides of the four-storey opening.
            // They occupy the outer edge of the seating plan beside the
            // wide circulation aisle behind the centre doors.
            for(int side=-1;side<=1;side+=2){
                float edge=axis+side*(span-.0008f);
                float inset=axis+side*(span-.0186f);
                float first=Mathf.Max(edge,inset),last=Mathf.Min(edge,inset);
                for(int j=0;j<3;j++){
                    float level=5.3f+j*5.15f;
                    CampusSkin(first,last,223.1f,188.2f,level,level,0xbd9e78);
                    CampusSkin(first,last,188.2f,223.1f,level-.35f,level-.35f,0x997154);
                    var f=Polar(side>0?188.2f:223.1f,0,inset);
                    var g=Polar(side>0?223.1f:188.2f,0,inset);
                    Quad(f+V(0,level-.35f,0),g+V(0,level-.35f,0),g+V(0,level,0),f+V(0,level,0),0x875b39);
                    Beam(f+V(0,level-.31f,0),g+V(0,level-.31f,0),.048f,0xffd2a1,5,5);
                    GlassQuad(f+V(0,level,0),g+V(0,level,0),g+V(0,level+1.21f,0),f+V(0,level+1.21f,0),0xabc7cc);
                    Beam(f+V(0,level+1.21f,0),g+V(0,level+1.21f,0),.042f,Graphite);
                    for(int z=0;z<=15;z++){
                        var v=Vector3.Lerp(f,g,z/15f);
                        Beam(v+V(0,level,0),v+V(0,level+1.21f,0),.023f,CampusFrame,0,4);
                    }
                    for(int k=0;k<8;k++){
                        var h=Polar(190.55f+4.2f*k,0,edge-side*.0007f);
                        var n=Polar(.92f,0,edge);
                        Quad(h-n+V(0,level+.65f,0),h+n+V(0,level+.65f,0),
                            h+n+V(0,level+2.86f,0),h-n+V(0,level+2.86f,0),0x75533b,5);
                        CampusGain(m.V.Count-4,(byte)(97+(k+3*j)%5*17));
                    }
                }
                for(int j=0;j<54;j++){
                    float r=184.3f+j*.966f;
                    var v=Polar(r,0,edge);
                    var u=Polar(r+.112f,0,edge);
                    Quad(v+V(0,.16f,0),u+V(0,.16f,0),u+V(0,20.48f,0),v+V(0,20.48f,0),0x885d3d);
                }
            }
            for(int k=-4;k<=4;k++){
                float t=axis+k*span*.18f;
                for(int n=0;n<4;n++){
                    float r=188.7f+n*10.1f;
                    var p=Polar(r,0,t);
                    int start=m.V.Count;
                    Box(6.14f,1.39f,.82f,.92f,0xb68b60,5,p.x,p.z,t);
                    CampusGain(start,90);
                    for(int j=-1;j<=1;j+=2){
                        var c=Polar(r+2.18f*j,0,t);
                        Box(.16f,1.07f,.12f,.82f,Graphite,0,c.x,c.z,t);
                        var bench=p+Polar(1.28f*j,0,t+Mathf.PI*.5f);
                        start=m.V.Count;
                        Box(5.9f,.38f,.48f,.56f,0xb69773,5,bench.x,bench.z,t);
                        CampusGain(start,61);
                        for(int foot=-1;foot<=1;foot+=2){
                            var leg=bench+Polar(2.1f*foot,0,t);
                            Box(.1f,.27f,.1f,.48f,CampusFrame,0,leg.x,leg.z,t);
                        }
                    }
                }
                var l=Polar(188,0,t);var r0=Polar(229.1f,0,t);
                Beam(l+Vector3.up*19.28f,r0+Vector3.up*19.28f,.058f,0xffe0b8,5,5);
                Beam(l+Vector3.up*19.28f,l+Vector3.up*20.66f,.026f,Graphite,0,4);
                Beam(r0+Vector3.up*19.28f,r0+Vector3.up*20.66f,.026f,Graphite,0,4);
            }
        }
    }
}

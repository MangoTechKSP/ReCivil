#ifndef RECIVIL_ARCHITECTURE_INCLUDED
#define RECIVIL_ARCHITECTURE_INCLUDED
// Solid building surfaces use metric object space. A roof fan does not restart
// the pattern at every wedge. The projection travels with the floating origin.
// 34 ashlar, 35 limewash, 36 slate, 37 brick, 38 outcrop, 39 gilded copper,
// 40 profiled cladding, 41 machined steel, 42 painted panel, 43 cast concrete.
void rcArchitecture(float kind,float3 pos,float3 normal,float2 face,
                    inout SurfaceOutputStandard o){
    float3 an=abs(normal);
    float2 wall=an.x>an.z?pos.zy:pos.xy;
    float2 q=an.y>.68?pos.xz:wall;
    float2 d=fwidth(q);
    float footprint=max(d.x,d.y);
    float close=1-smoothstep(.048,.85,footprint);
    float middle=1-smoothstep(.65,5.8,footprint);
    float stain=0;
    // Two non-aligned scales avoid a repeated stamp across adjacent bays.
    UNITY_BRANCH if(middle>.001){
        float2 r=float2(.8*q.x-.6*q.y,.6*q.x+.8*q.y);
        stain=(driftNoise(r*.159)-.5)*middle;
        stain+=(driftNoise(q*float2(1.17,.198))-.5)*.36*close;
    }
    float fade=1,edge=0;
    if(kind==34 || kind==36 || kind==37){
        float2 scale=kind==34?float2(.83,.379):kind==36?float2(.284,.203):float2(.256,.081);
        float2 block=q/scale,fw=d/scale;
        float row=floor(block.y);
        block.x+=frac(row*.5);
        float resolved=1-rcDistant(fw);
        float body=lerp(.5,noise21(floor(block)),resolved);
        float mortar=rcJoint(block,fw,kind==37?.062:.025);
        float lip=rcStripe(block.y-.048,.055,fw.y);
        edge=mortar*resolved;
        fade=1+.165*stain+(body-.5)*.173-edge*(kind==37?.17:.25)+.08*lip*resolved;
        if(kind==36)fade*=1-.20*rcStripe(block.y-.94,.093,fw.y)*resolved;
        o.Smoothness=kind==36?.31:.147;
        o.Occlusion=1-.31*edge;
    }else if(kind==35 || kind==38){
        float chips=0;
        UNITY_BRANCH if(close>.001)chips=(driftNoise(q*6.2)-.5)*close;
        if(kind==35){
            float drip=driftNoise(q*float2(.42,.063));
            float wash=1-smoothstep(.07,.37,drip);
            fade=1+.148*stain+.103*chips-.092*wash*middle;
            o.Smoothness=.115;
        }else{
            float2 fault=float2(q.x+.23*q.y,q.y-.28*q.x);
            float ledge=rcStripe(fault.y*.71+stain*.73,.14,footprint*1.22);
            fade=1+.36*stain+.32*chips-.20*ledge*middle;
            o.Smoothness=.087;
        }
    }else if(kind==39){
        float fluting=rcStripe(face.x*3.85,.106,fwidth(face.x)*3.85);
        fade=.993+.127*stain-.17*fluting*close;
        o.Smoothness=.56+.09*stain;
        o.Metallic=.69;
    }else if(kind==40){
        // Corrugated returns and a shadow line at the edge of the lap.
        float x=q.x*5.34,w=d.x*5.34;
        float rib=rcStripe(x,.31,w)-rcStripe(x+.19,.15,w);
        fade=1+.11*stain+.14*rib-.19*rcStripe(q.y*.243,.012,d.y*.243);
        o.Smoothness=.32+.06*stain;
        o.Metallic=.244;
    }else if(kind==41 || kind==42){
        float joint=rcJoint(q/float2(1.52,3.1),d/float2(1.52,3.1),.009);
        fade=1+.094*stain-(kind==42?.22:.07)*joint;
        o.Smoothness=(kind==41?.58:.414)+.065*stain;
        o.Metallic=kind==41?.65:.18;
    }else{
        float2 shutter=q/float2(2.44,1.22);
        float2 fw=d/float2(2.44,1.22);
        float form=rcJoint(shutter,fw,.009);
        float tie=rcStripe(shutter.x*4+.5,.04,fw.x*4)*rcStripe(shutter.y*2+.5,.04,fw.y*2);
        fade=1+.207*stain-.164*form-.41*tie*close;
        o.Smoothness=.143;
    }
    o.Albedo*=max(.37,fade);
}
#endif

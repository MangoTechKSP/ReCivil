#ifndef RECIVIL_OFFICE_INCLUDED
#define RECIVIL_OFFICE_INCLUDED
// Trace one analytic room behind a bank of windows. All lengths are metres.
// Derive the signed facade basis from its authored UVs so adjacent elevations,
// curved corners and mirrored panels look into the room from the correct side.
float2 rcSightLine(float2 uv,float3 at,float3 towardEye,float3 wall){
    float3 px=ddx(at),py=ddy(at);
    float2 a=ddx(uv),b=ddy(uv);
    float3 u=px*b.y-py*a.y,v=py*a.x-px*b.x;
    float2 inv=rsqrt(max(float2(dot(u,u),dot(v,v)),1.e-18));
    float sense=(a.x*b.y-a.y*b.x)<0?-1:1;
    return -sense*float2(dot(u,towardEye),dot(v,towardEye))*inv/max(.09,abs(dot(wall,towardEye)));
}
float rcBand(float x,float lo,float hi,float filterWidth){
    return saturate((x-lo)/filterWidth+.5)-saturate((x-hi)/filterWidth+.5);
}
float rcRoom(float2 suite,float2 slope,float2 metric,float2 footprint,float occupancy,float blind){
    float2 at=frac(suite);
    float layoutKey=frac(occupancy*17.17+.152);
    float depth=3.55+layoutKey*2.2;
    float2 ray=slope/metric;
    // Intersect the first side wall, ceiling, floor or rear wall. Parallel
    // rays must reach the back wall even at a frame boundary.
    float2 side=lerp(at,1-at,step(0,ray))/max(abs(ray),1.e-6);
    side=lerp(float2(10000,10000),side,step(1.e-6,abs(ray)));
    float travel=min(depth,min(side.x,side.y));
    float2 hit=saturate(at+ray*travel);
    float2 fw=clamp(footprint*1.28,.002,.20);
    float edge=max(fw.x,fw.y);
    float z=travel/depth;
    float ceiling=step(side.y,min(depth,side.x))*step(0,ray.y);
    float floorHit=step(side.y,min(depth,side.x))*(1-step(0,ray.y));
    float back=step(depth,min(side.x,side.y));
    float wall=.24+.38*hit.y+.15*back;
    // Offset service door, corridor reveal, opaque vertical partition.
    float doorX=.17+.61*frac(occupancy*12.63);
    float door=rcBand(hit.x,doorX-.085,doorX+.085,fw.x)*rcBand(hit.y,.07,.69,fw.y);
    wall*=1-.54*door*back;
    wall+=.28*back*rcBand(hit.x,doorX+.085,doorX+.106,fw.x)*rcBand(hit.y,.07,.69,fw.y);
    float rows=2+step(.54,layoutKey);
    float strip=rcBand(z,.11,.89,edge)*rcStripe(hit.x*rows-.5,.164,fw.x*rows);
    strip*=lerp(1,rcStripe(z*2-.5,.74,2*edge),step(.71,layoutKey));
    float board=rcBand(hit.x,.2,.8,fw.x)*rcBand(hit.y,.32,.71,fw.y);
    wall*=1-.42*back*board*step(.72,layoutKey);
    wall=lerp(wall,.38+.98*strip,ceiling);
    wall=lerp(wall,.105+.14*z,floorHit);
    // Furniture sits on a second plane. A suite key controls both depth and
    // orientation. The key is shared across all four panes, even at a corner.
    float choice=frac(occupancy*39.143+.014);
    float d=.98+1.69*frac(occupancy*6.61);
    float2 mid=at+ray*d;
    float x=lerp(mid.x,1-mid.x,step(.5,choice));
    float y=mid.y;
    float furniture=0;
    UNITY_BRANCH if(layoutKey<.19){
        // A low credenza, tall storage and a few staggered book spines.
        float height=.52+.21*choice;
        float split=.27+.29*frac(choice*3.74);
        float unit=rcBand(x,.052,.936,fw.x);
        float cabinet=unit*rcBand(y,0,.254,fw.y);
        float shelf=rcBand(x,.052,split,fw.x)*rcBand(y,.25,height,fw.y);
        float trim=rcStripe(x*7,.043,7*fw.x);
        float books=rcStripe(y*12,.194,12*fw.y);
        float2 slot=float2(x*24,y*12);
        float stock=frac(dot(floor(slot),float2(.379,.713))+choice*9.95);
        float stack=rcBand(frac(slot.x),.09,.6+.4*stock,24*fw.x)*
                    rcBand(frac(slot.y),.13,.42+.47*stock,12*fw.y)*
                    smoothstep(.21,.48,stock)*(1-smoothstep(.25,.68,max(24*fw.x,12*fw.y)));
        furniture=cabinet*(.51+.23*trim)+shelf*(.22+.43*books+.31*stack);
    }else if(layoutKey<.34){
        // Reception seating has two separate backs and an off-centre low table.
        float left=.113+.081*choice;
        float couch=rcBand(x,left,left+.467,fw.x)*rcBand(y,.055,.236,fw.y);
        float crease=rcBand(x,left+.214,left+.235,fw.x)*rcBand(y,.114,.26,fw.y);
        float table=rcBand(x,.633,.897,fw.x)*rcBand(y,.102,.128,fw.y);
        table+=rcBand(x,.749,.774,fw.x)*rcBand(y,.02,.115,fw.y);
        furniture=.64*couch-.23*crease+.74*table;
    }else{
        // Workstations, a conference table or a pair of face-to-face desks.
        float meeting=step(.73,layoutKey);
        float paired=1-step(.513,layoutKey);
        float centre=lerp(.221+.552*choice,.5,saturate(meeting+paired));
        float halfSpan=.158+.143*meeting+.17*paired;
        float offsetX=abs(x-centre);
        float desk=rcBand(offsetX,-.2,halfSpan,fw.x)*rcBand(y,.184,.209,fw.y);
        float leg=rcBand(offsetX,halfSpan-.032,halfSpan-.013,fw.x)*rcBand(y,.015,.2,fw.y);
        float pos=x-centre;
        pos=lerp(pos,offsetX-.138,paired);
        pos+=.061*(choice-.5);
        float screenWidth=.043+.037*frac(occupancy*22.23);
        float screenHeight=.337+.059*choice;
        float screen=rcBand(pos,-screenWidth,screenWidth,fw.x)*rcBand(y,.247,screenHeight,fw.y);
        float stand=rcBand(pos,-.011,.011,fw.x)*rcBand(y,.202,.259,fw.y);
        float backrest=lerp(.249,.315,choice);
        float chair=rcBand(abs(pos),.068,.137,fw.x)*rcBand(y,.09,backrest,fw.y);
        float tech=max(stand,screen)*(1-meeting);
        furniture=.81*max(max(desk,leg),max(chair*.77,tech));
    }
    // Farther than the furniture, a partition casts a softer shadow. It
    // cannot cover a closer wall or become visible past an adjoining suite.
    float partition=rcBand(hit.x,.67,.704,fw.x)*rcBand(hit.y,.04,.91,fw.y);
    wall*=1-.24*partition*back*step(.42,choice);
    wall*=1-step(d,travel)*saturate(furniture);
    wall*=.86+.14*saturate(1-abs(hit.x-.5)*1.8);
    float roller=rcBand(at.y,1-.65*smoothstep(.48,.97,blind),1.02,fw.y);
    float slats=rcStripe(at.y*19,.45,fw.y*19);
    return lerp(wall*(.81+.19*z),.27+.12*slats,roller);
}
// Fade the effect before a room is too small to resolve. There are no
// additional textures, draw calls, geometry or persistent room objects.
float rcRoomLight(float2 suite,float2 metric,float2 fw,float2 slope,float active,
                  float occupancy,float blind,float fallbackLight){
    float detail=(1-smoothstep(.028,.115,max(fw.x,fw.y)))*saturate(active);
    float gain=fallbackLight;
    UNITY_BRANCH if(detail>.001){
        gain=lerp(fallbackLight,rcRoom(suite,slope,metric,fw,occupancy,blind)*1.34,detail);
    }
    return gain;
}
#endif

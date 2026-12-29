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
    // A separate plane for the desk and monitor creates occlusion against
    // the back wall as the observer moves. Do not draw through side walls.
    float d=1.13+1.34*layoutKey;
    float2 mid=at+ray*d;
    // Place the table and its supports in a single contiguous suite. The
    // depth and layout must agree on both sides of every window divider.
    float x=mid.x;
    float y=mid.y;
    float centre=.28+.46*frac(occupancy*29.11);
    float meeting=step(.72,layoutKey);
    float halfSpan=lerp(.184,.33,meeting);
    centre=lerp(centre,.5,meeting);
    float offsetX=abs(x-centre);
    float desk=rcBand(offsetX,-.2,halfSpan,fw.x)*rcBand(y,.191,.216,fw.y);
    float leg=rcBand(offsetX,halfSpan-.034,halfSpan-.013,fw.x)*rcBand(y,0,.203,fw.y);
    float display=rcBand(x-centre,-.078,.045,fw.x)*rcBand(y,.25,.371,fw.y);
    float stand=rcBand(x-centre,-.024,-.01,fw.x)*rcBand(y,.201,.268,fw.y);
    float chair=rcBand(offsetX,.08,.151,fw.x)*rcBand(y,.112,.283,fw.y);
    float objectMask=max(max(desk,leg),max(chair*.8,max(stand,display)*(1-meeting)));
    float cabinets=rcBand(x,.085,.861,fw.x)*rcBand(y,0,.292,fw.y);
    float divider=rcStripe(x*6,.03,6*fw.x);
    float shelves=rcBand(x,.085,.39,fw.x)*rcBand(y,.292,.631,fw.y);
    float books=rcStripe(y*13,.184,13*fw.y);
    float storage=cabinets*(.49+.31*divider)+shelves*(.31+.43*books);
    float furniture=lerp(.8*objectMask,storage,step(layoutKey,.235));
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

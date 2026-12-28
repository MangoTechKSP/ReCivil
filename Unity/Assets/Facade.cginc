#ifndef RECIVIL_FACADE_INCLUDED
#define RECIVIL_FACADE_INCLUDED
// Width in cycles per pixel, measured BEFORE wrapping or quantisation.
// The integral alone is still a box filter: its contrast at Nyquist is
// 2/pi. Roll off before two pixels per period and keep the DC component.
// Filter the two axes separately so steep façades retain visible floors.
float rcStripe(float cycles, float duty, float width) {
    float w=clamp(width*1.18,.001,1);
    float p=frac(cycles+.5*duty);
    float lo=p-.5*w, hi=p+.5*w;
    float area=(floor(hi)-floor(lo))*duty+min(frac(hi),duty)-min(frac(lo),duty);
    return lerp(saturate(area/w),duty,smoothstep(.145,.475,width));
}
// Occupancy and blinds are discontinuous, with more high-frequency energy
// than the integrated frames. Fade those slightly earlier than the frames.
float rcDistant(float2 w) { return smoothstep(.105,.43,max(w.x,w.y)); }
float rcJoint(float2 p,float2 w,float duty) {
    float x=rcStripe(p.x,duty,w.x),y=rcStripe(p.y,duty,w.y);
    return x+(1-x)*y;
}
#endif

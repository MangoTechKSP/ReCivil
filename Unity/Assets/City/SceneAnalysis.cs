using System;
using UnityEngine;

namespace ReCivil
{
    /// <summary>Find an interesting terrain patch in a bottom-up RGBA frame.
    /// This is a visual priority hint, not semantic object recognition.</summary>
    public static class SceneAnalysis {
        static int Luma(Color32 p)=>(54*p.r+183*p.g+19*p.b)>>8;

        // Do a bounded amount of work even when testing full-size editor captures.
        // Several separated horizontal and vertical edges favour streets and roofs
        // over single high-contrast boundaries such as the sea horizon.
        public static bool Find(Color32[] pixels,int width,int height,out Vector2 viewport,out float score) {
            viewport=new Vector2(.5f,.5f);score=0;
            if(pixels==null || width<16 || height<12 || width>pixels.Length/height)return false;
            int sx=Math.Max(1,width/64),sy=Math.Max(1,height/36);
            int ystep=Math.Max(sy,height/12),xstep=Math.Max(sx,width/17);
            int row=sy*width;
            for(int y=Math.Max(4*sy,height/8);y<Math.Min(height-4*sy,height*7/8);y+=ystep) {
                float v=(y+.5f)/height;
                for(int x=Math.Max(4*sx,width/12);x<Math.Min(width-4*sx,width*11/12);x+=xstep) {
                    float u=(x+.5f)/width;
                    int textured=0,activeRows=0,activeCols=0,corners=0,mids=0,bright=0;
                    int peak=0;
                    float horizontal=0,vertical=0,obscured=0;
                    for(int j=-3;j<=3;j++){
                        int rowEdges=0;
                        for(int k=-3;k<=3;k++){
                            int at=(y+j*sy)*width+x+k*sx;
                            Color32 p=pixels[at];
                            int c=Luma(p);
                            int l=Luma(pixels[at-sx]),r=Luma(pixels[at+sx]);
                            int b=Luma(pixels[at-row]),t=Luma(pixels[at+row]);
                            int dx=Math.Abs(c-l)+Math.Abs(c-r),dy=Math.Abs(c-b)+Math.Abs(c-t);
                            int floor=5+(c>>4);
                            peak=Math.Max(peak,c);
                            if(c>95)bright++;
                            if(c>=10 && c<230)mids++;
                            bool sky=p.b>p.r+14 && p.g>=p.r+5 && p.b>p.g;
                            bool water=p.b>p.r+8 && p.g>p.r+5 && Math.Abs(p.g-p.b)<50;
                            bool trees=p.g>p.r+9 && p.g>p.b+12;
                            if(sky || water)obscured+=sky && v>.52f?1.15f:.92f;
                            else if(trees)obscured+=.72f;
                            if(Math.Max(dx,dy)<floor)continue;
                            textured++;rowEdges++;
                            activeCols|=1<<(k+3);
                            if(Math.Min(dx,dy)>=floor)corners++;
                            horizontal+=Math.Min(1,dx/(float)(floor*3));
                            vertical+=Math.Min(1,dy/(float)(floor*3));
                        }
                        if(rowEdges>=2)activeRows++;
                    }
                    if(peak<15 || textured<8 || activeRows<3 || (bright==0 && mids<3))continue;
                    int columns=0;
                    for(int mask=activeCols;mask!=0;mask>>=1)columns+=mask&1;
                    if(columns<3)continue;
                    float axes=Math.Min(horizontal,vertical)/Math.Max(1,Math.Max(horizontal,vertical));
                    if(axes<.11f)continue;
                    float detail=(textured*.36f+corners*.32f+(horizontal+vertical)*.16f)/49f;
                    float spread=(activeRows+columns)/14f;
                    float urban=(.58f+.42f*axes)*Math.Max(.09f,1-obscured/49f);
                    float frame=1-.7f*Math.Abs(u-.5f)-.87f*Math.Abs(v-.412f);
                    float weight=detail*spread*urban*frame;
                    if(weight<=score)continue;
                    score=weight;viewport=new Vector2(u,v);
                }
            }
            if(score<.086f){viewport=new Vector2(.5f,.5f);score=0;return false;}
            return true;
        }
    }
}

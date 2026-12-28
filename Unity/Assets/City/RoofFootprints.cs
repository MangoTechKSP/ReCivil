using System.Collections.Generic;
using UnityEngine;

namespace ReCivil {
    public sealed partial class District {
        // Scan every meter-grid cell crossed by the projected rectangle,
        // including partial cells at the two ends of each row. Work in the
        // same 1024-square mask for near and distant parcels. No scratch lists.
        bool RoofSpan(List<Vector2> r,Vector2 min,Vector2 max,bool paint){
            if(min.x< -half || min.y< -half || max.x>=half || max.y>=half)return false;
            int bottom=(int)((min.y+half)*scale),top=(int)((max.y+half)*scale);
            for(int row=bottom;row<=top && row<Pixels;row++){
                float z0=row/scale-half,z1=(row+1)/scale-half;
                float left=float.MaxValue,right=float.MinValue;
                var a=r[3];
                for(int k=0;k<4;k++){
                    var b=r[k];
                    if(Mathf.Max(a.y,b.y)>=z0 && Mathf.Min(a.y,b.y)<=z1){
                        float dy=b.y-a.y;
                        float u=a.x,v=b.x;
                        if(Mathf.Abs(dy)>.00001f){
                            u=Mathf.Lerp(a.x,b.x,(z0-a.y)/dy);
                            v=Mathf.Lerp(a.x,b.x,(z1-a.y)/dy);
                        }
                        left=Mathf.Min(left,Mathf.Min(u,v));
                        right=Mathf.Max(right,Mathf.Max(u,v));
                    }
                    a=b;
                }
                if(left>right)continue;
                if(paint){Span(row,left,right,Block);continue;}
                int l=(int)((left+half)*scale),h=(int)((right+half)*scale);
                if(l<0 || h>=Pixels)return false;
                const byte excluded=Block|Water|Forest|Verge;
                if(Mask!=null){
                    int last=row*Pixels+h;
                    for(int i=row*Pixels+l;i<=last;i++)if((Mask[i]&excluded)!=0)return false;
                }else for(int i=l;i<=h;i++)if((ZoneAt(i,row)&excluded)!=0)return false;
            }
            return true;
        }
        void Ridge(List<Vector2> r,float baseY,float top,int tint){
            int i=(r[1]-r[0]).sqrMagnitude>(r[3]-r[0]).sqrMagnitude?0:1;
            var a=Batch.P(r[i],baseY);var b=Batch.P(r[i+1],baseY);
            var c=Batch.P(r[i+2],baseY);var d=Batch.P(r[(i+3)%4],baseY);
            var p=(a+d)*.5f;var q=(b+c)*.5f;
            var inset=(q-p).normalized*((d-a).magnitude*.29f);
            p+=inset;q-=inset;p.y=q.y=top;
            Buildings.Face(a,b,q,p,tint,6);
            Buildings.Tri(b,c,q,tint,6);
            Buildings.Face(c,d,p,q,tint,6);
            Buildings.Tri(d,a,p,tint,6);
        }
    }
}

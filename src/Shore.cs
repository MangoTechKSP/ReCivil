using System;
using UnityEngine;

namespace ReCivil {
    internal sealed partial class Wildlife {
        // A water polygon is a habitat cue, not a rendered water surface.
        // Only the dry, tree-free part of the bank can carry an animal.
        static bool FindBank(Area area,System.Random rng,out Vector2 start,out Vector2 axis,out float length){
            start=axis=Vector2.zero;length=0;
            var grid=area.G;
            var mask=area.Flags;
            if(grid.Distant || mask==null)return false;
            const int n=District.Pixels;
            const float step=3,clearance=3.6f;
            float pixel=grid.Size/n;
            int tests=64;
            bool Wet(int x,int y)=>(mask[y*n+x]&District.Water)!=0;
            // The water bit can also represent a small pool. Look for a
            // substantial unblocked patch behind the edge, away from streets.
            bool WideWater(int x,int y,Vector2 normal){
                for(int depth=1;depth<=2;depth++)for(int side=-1;side<=1;side++){
                    int c=x-Mathf.RoundToInt((8*depth*normal.x+9*side*normal.y)/pixel);
                    int r=y-Mathf.RoundToInt((8*depth*normal.y-9*side*normal.x)/pixel);
                    if((uint)c>=n || (uint)r>=n)return false;
                    int f=mask[r*n+c];
                    if((f&(District.Water|District.Block|District.Urban|District.Verge))!=District.Water)return false;
                }
                return true;
            }
            bool Safe(Vector2 p){
                if(tests<=0)return false;
                tests--;
                return Open(area,p,clearance,false);
            }
            // Interleave north-south and east-west transects in a shuffled
            // order. One walk per call, with no permanent shoreline index.
            int first=rng.Next(n),rotate=rng.Next(2);
            for(int line=0;line<n/4 && tests>0;line++){
                bool vertical=((line+rotate)&1)!=0;
                int u=(first+((line>>1)*53)*8+(vertical?4:0))%n;
                if(u<3 || u>=n-3)continue;
                int stride=vertical?n:1,origin=vertical?u:u*n;
                int end=origin+(n-3)*stride;
                for(int k=origin+3*stride;k<end && tests>0;k+=stride){
                    int here=mask[k],before=mask[k-stride];
                    if(((here^before)&District.Water)==0)continue;
                    int wet=(here&District.Water)!=0?k:k-stride;
                    if(wet<3*n || wet%n<3)continue;
                    int x=wet%n,y=wet/n;
                    var bank=new Vector2(x+.5f-n*.5f,y+.5f-n*.5f)*pixel;
                    // Wilderness synthesizes water at and below sea level.
                    // A clamped zero-height sea cell is not evidence of a river.
                    if(!(grid.H(bank)>.6f))continue;
                    int dx=0,dz=0;
                    for(int i=-3;i<=3;i+=3){
                        dx+=(Wet(x-3,y+i)?1:0)-(Wet(x+3,y+i)?1:0);
                        dz+=(Wet(x+i,y-3)?1:0)-(Wet(x+i,y+3)?1:0);
                    }
                    var normal=new Vector2(dx,dz);
                    if(dx==0 && dz==0)normal=(vertical?Vector2.up:Vector2.right)*(wet==k?-1:1);
                    else normal=normal.normalized;
                    if(!WideWater(x,y,normal))continue;
                    var middle=bank+normal*(9+rng.Next(13));
                    if(!Safe(middle))continue;
                    var tangent=new Vector2(-normal.y,normal.x);
                    if(rng.Next(2)==0)tangent=-tangent;
                    int Walk(int sign,int limit){
                        int count=0;
                        float previous=grid.H(middle);
                        while(count<limit){
                            var p=middle+tangent*(sign*step*(count+1));
                            float height=grid.H(p);
                            if(Mathf.Abs(height-previous)>.45f || !Safe(p))break;
                            count++;previous=height;
                        }
                        return count;
                    }
                    // Every point is within 1.5 m of a tested sample. Add
                    // 1.5 m of wander and a 2 m body to the required envelope.
                    // Open checks 5.25 m of mask and 5.2 m of tree clearance.
                    int back=Walk(-1,5),ahead=Walk(1,6);
                    if(back+ahead<4)continue;
                    start=middle-tangent*(back*step);
                    axis=tangent;length=(back+ahead)*step;
                    return true;
                }
            }
            return false;
        }
    }
}

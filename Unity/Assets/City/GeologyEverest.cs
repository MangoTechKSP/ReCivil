using System;
using System.IO;
using System.IO.Compression;
using UnityEngine;

namespace ReCivil {
    public static partial class Geology {
        public const int SummitKind=5;
        public const int SummitSamples=49;
        const int SummitN=193, SummitMid=SummitN/2, SummitStep=30;
        const float SummitRadius=SummitMid*SummitStep, SummitHeight=8848.86f, SummitSkin=.08f;

        static float[] SummitSurvey(){
            var dem=new float[SummitN*SummitN];
            using(var stream=new MemoryStream(Convert.FromBase64String(SummitData)))
            using(var reader=new BinaryReader(new GZipStream(stream,CompressionMode.Decompress))){
                int value=0;
                for(int k=0;k<dem.Length;k++)dem[k]=(value+=reader.ReadInt16())*.5f;
            }
            // The radar product rounds off the summit. Only the central 375 m
            // receives the apex correction, which has zero slope at its rim.
            float missing=SummitHeight-dem[SummitMid*(SummitN+1)];
            for(int j=-12;j<=12;j++)for(int i=-12;i<=12;i++){
                float t=Sat(1-SummitStep*Mathf.Sqrt(i*i+j*j)/375);
                dem[(SummitMid+j)*SummitN+SummitMid+i]+=missing*t*t;
            }
            return dem;
        }
        // Use only positions actually sampled by the host (120 m lattice).
        // Common offsets cancel. The upper shoulder and the glacier basins
        // constrain the missing relief independently of a single summit point.
        static void SummitFit(float[] dem,Func<float,float,float> ground,out float bias,out float allowance){
            int size=SummitSamples*SummitSamples;
            var low=new float[size];var high=new float[size];var all=new float[size];
            int a=0,b=0,c=0;
            for(int j=8;j<SummitN-8;j+=4)for(int i=8;i<SummitN-8;i+=4){
                float x=SummitStep*(i-SummitMid),z=SummitStep*(j-SummitMid);
                float height=dem[j*SummitN+i],residual=ground(x,z)+Sag(x,z)-height;
                all[c++]=residual;
                if(height<6700)low[a++]=residual;
                if(height>8000)high[b++]=residual;
            }
            float valley=Median(low,a),crest=Median(high,b);
            float missing=Sat((valley-crest-75)/1475);
            float datum=Median(all,c);
            // A high plateau must not become the foot of a second Everest.
            // Keep the survey datum for resolved terrain. A very low base
            // moves the whole target down instead of clipping the peak flat.
            float blend=Mathf.SmoothStep(0,1,Sat(missing*2.5f));
            bias=Mathf.Lerp(datum,Math.Min(0,valley),blend);
            float top=ground(0,0);
            bias=Math.Min(bias,top+2200-SummitHeight);
            allowance=Math.Max(2200*missing,blend*Math.Max(0,SummitHeight+bias-top));
        }
        static float SummitY(float terrain,float target,float x,float z,float allowance){
            float marginX=SummitRadius-Math.Abs(x),marginZ=SummitRadius-Math.Abs(z);
            float weight=Mathf.SmoothStep(0,1,Sat(marginX/975))*Mathf.SmoothStep(0,1,Sat(marginZ/975));
            // The deep outer apron stays below a steep, differently tessellated PQS.
            float bury=Mathf.Lerp(-96,-3.5f,Mathf.SmoothStep(0,1,Sat(Math.Min(marginX,marginZ)/270)));
            // Between host samples, bilinear interpolation can bridge a narrow
            // trough. Also cap the skin against the registered 30 m survey.
            float offset=Mathf.Clamp(target-terrain+SummitSkin,0,allowance+SummitSkin);
            return Math.Min(target+SummitSkin,terrain+Mathf.Lerp(bury,offset,weight));
        }

        // The north-dipping contact places a narrow band of warm calc-silicate
        // below the grey summit limestone. Snow collects on benches, shaded
        // faces and in couloirs. Crevasse colour follows the ice's fall line.
        static int SummitTint(Vector3 p,float elevation,Vector3 normal,float hollow,out float snow,out float ice){
            float x=p.x,z=p.z;
            float bed=elevation+.195f*z+12*Sin(.005f*x+.0013f*z);
            float strata=Weather(x*.004f+z*.002f,bed*.021f);
            float fault=Weather((x+.46f*z)*.014f,(z-.46f*x)*.0036f+bed*.0015f);
            float scree=Weather(x*.027f+bed*.009f,z*.024f);
            float grain=.41f*strata+.36f*fault+.23f*scree;
            int rock=Mix(0x21242a,0x8c8780,grain);
            float band=Sat((70-Math.Abs(bed-8490))/36);
            rock=Mix(rock,Mix(0x765c47,0xc2a87e,grain),band*.79f);
            rock=Mix(rock,Mix(0x36353a,0x918782,grain),Sat((bed-8565)/48));

            float drift=Weather(x*.0053f+.9f*fault,z*.0039f);
            float exposure=normal.y+.06f*normal.z+.055f*normal.x;
            float line=.724f+.23f*(.5f-drift)+.165f*(.5f-fault)+.084f*(.5f-scree);
            float accumulation=Sat(.51f+(exposure-line)*6.3f+.53f*hollow);
            float cap=Sat((elevation-8665)/135);
            snow=Mathf.Max(accumulation,cap);
            ice=Sat((normal.y-.833f)*7)*Sat((7600-elevation)/650);
            float flow=(x<0?-.72f*x-.30f*z:.87f*x-.23f*z);
            float fracture=Math.Abs(Sin(flow*.034f+3.3f*drift+1.45f*fault));
            float slot=Sat((.24f-fracture)*5.5f)*ice*Sat((.995f-normal.y)*28);
            int firn=Mix(0xb1c6d6,0xfffdf5,Sat(.25f+.55f*grain+.36f*normal.z+.2f*cap));
            firn=Mix(firn,0x85b2c6,.28f*ice);
            firn=Mix(firn,0x42728d,.92f*slot);
            return Mix(rock,firn,snow);
        }

        static void Summit(Batch batch,bool lite,Func<float,float,float> ground){
            var dem=SummitSurvey();
            SummitFit(dem,ground,out float bias,out float allowance);
            var pts=new Vector3[dem.Length];
            var ids=new int[dem.Length];
            for(int j=0;j<SummitN;j++)for(int i=0;i<SummitN;i++){
                int k=j*SummitN+i;
                float x=SummitStep*(i-SummitMid),z=SummitStep*(j-SummitMid);
                // Restore sub-cell broken ledges only where the host lacks relief.
                // Keep the summit, the perimeter and well-resolved terrain fixed.
                float broken=0;
                if(i>0 && j>0 && i<SummitN-1 && j<SummitN-1){
                    float convex=4*dem[k]-dem[k-1]-dem[k+1]-dem[k-SummitN]-dem[k+SummitN];
                    float fracture=Weather(x*.024f+dem[k]*.016f,z*.031f)-.5f;
                    float slope=Math.Abs(dem[k-1]-dem[k+1])+Math.Abs(dem[k-SummitN]-dem[k+SummitN]);
                    broken=Mathf.Clamp(convex*.22f+fracture*9,-7,7)*Sat(slope/53)*Sat(allowance/590)*Sat((8800-dem[k])/180);
                }
                float y=SummitY(ground(x,z),dem[k]+bias+broken-Sag(x,z),x,z,allowance);
                pts[k]=new Vector3(x,y,z);
            }
            int Vertex(int k){
                if(ids[k]!=0)return ids[k]-1;
                int i=k%SummitN,j=k/SummitN;
                int w=i==0?k:k-1,e=i==SummitN-1?k:k+1;
                int s=j==0?k:k-SummitN,n=j==SummitN-1?k:k+SummitN;
                var normal=Vector3.Cross(pts[n]-pts[s],pts[e]-pts[w]).normalized;
                float hollow=Mathf.Clamp((dem[w]+dem[e]+dem[s]+dem[n]-4*dem[k])/21,-1,1);
                int rgb=SummitTint(pts[k],dem[k],normal,hollow,out float snow,out float ice);
                ids[k]=batch.SummitVertex(pts[k],normal,rgb,dem[k],snow,ice)+1;
                return ids[k]-1;
            }
            void Triangle(int a,int b,int c)=>batch.SummitTriangle(Vertex(a),Vertex(b),Vertex(c));
            void Quad(int a,int step){
                int b=a+step*SummitN,c=b+step,d=a+step;
                // Prefer the diagonal along a ridge or gully over one that cuts across it.
                if(Math.Abs(pts[a].y-pts[c].y)<Math.Abs(pts[b].y-pts[d].y)){
                    Triangle(a,b,c);Triangle(a,c,d);
                }else{
                    Triangle(a,b,d);Triangle(b,c,d);
                }
            }
            // Weld the 30 m core to the 60 m apron by splitting just the
            // adjoining edge of each transition cell. No duplicated rim vertices.
            const int lo=32,hi=SummitN-1-lo;
            for(int j=0;j<SummitN-1;j+=2)for(int i=0;i<SummitN-1;i+=2){
                int a=j*SummitN+i,b=a+2*SummitN,c=b+2,d=a+2;
                bool insideX=i>=lo && i<hi,insideZ=j>=lo && j<hi;
                if(!lite && insideX && insideZ){
                    Quad(a,1);Quad(a+1,1);Quad(a+SummitN,1);Quad(a+SummitN+1,1);
                }else if(!lite && insideX && j==lo-2){
                    Triangle(a,b,b+1);Triangle(a,b+1,d);Triangle(d,b+1,c);
                }else if(!lite && insideX && j==hi){
                    Triangle(a,b,a+1);Triangle(a+1,b,c);Triangle(a+1,c,d);
                }else if(!lite && insideZ && i==lo-2){
                    Triangle(a,b,d+SummitN);Triangle(b,c,d+SummitN);Triangle(a,d+SummitN,d);
                }else if(!lite && insideZ && i==hi){
                    Triangle(a,a+SummitN,d);Triangle(a+SummitN,c,d);Triangle(a+SummitN,b,c);
                }else Quad(a,2);
            }
        }

        // A compressed synthetic host lets offline checks inspect the same
        // registered geometry that the flight renderer uploads.
        static Func<float,float,float> SummitPreviewGround(){
            var data=SummitSurvey();
            return (x,z)=>{
                int i=SummitMid+Mathf.RoundToInt(x/SummitStep),j=SummitMid+Mathf.RoundToInt(z/SummitStep);
                return 6480+(data[j*SummitN+i]-6480)*.50f-Sag(x,z);
            };
        }
        static void CheckSummitFit(){
            var data=SummitSurvey();
            if(Math.Abs(data[SummitMid*(SummitN+1)]-SummitHeight)>.002f ||
               Budget(SummitKind,false)!=0 || Budget(SummitKind,true)!=0)
                throw new Exception("Everest summit or parcel budget");
            for(int mode=0;mode<6;mode++){
                float Ground(float x,float z){
                    int i=SummitMid+Mathf.RoundToInt(x/SummitStep),j=SummitMid+Mathf.RoundToInt(z/SummitStep);
                    float dem=data[i+j*SummitN],sag=Sag(x,z);
                    if(mode==0)return 6900-sag;
                    if(mode==1)return dem+83-sag;
                    if(mode==5){
                        // The in-flight host lookup interpolates the 49 x 49 grid.
                        int a=Math.Min(i/4*4,SummitN-5),row0=Math.Min(j/4*4,SummitN-5);
                        float u=(i-a)*.25f,v=(j-row0)*.25f;
                        float Height(int col,int row){
                            return data[row*SummitN+col]+83-Sag((col-SummitMid)*SummitStep,(row-SummitMid)*SummitStep);
                        }
                        return Mathf.Lerp(Mathf.Lerp(Height(a,row0),Height(a+4,row0),u),Mathf.Lerp(Height(a,row0+4),Height(a+4,row0+4),u),v);
                    }
                    if(mode==2)return dem-32+.003f*x+Math.Max(0,48-(x*x+z*z)*.002f)-sag;
                    if(mode==3)return 6480+(dem-6480)*.50f-sag;
                    return 8410-sag;
                }
                SummitFit(data,Ground,out float bias,out float allowance);
                if((mode==1 || mode==2 || mode==5) && allowance>.001f || mode==1 && Math.Abs(bias-83)>.005f)
                    throw new Exception("Everest datum registration");
                bool lite=mode==2 || mode==4;
                var b=new Batch();
                Summit(b,lite,Ground);
                if(b.Triangles<(lite?18432:43264))
                    throw new Exception("Incomplete Everest surface");
                int boundary=0;float peak=0;
                for(int k=0;k<b.V.Count;k++){
                    var p=b.V[k];var n=b.Normals[k];
                    float offset=p.y-Ground(p.x,p.z);
                    if(!(n.y>0 && Math.Abs(n.sqrMagnitude-1)<.0003f && Math.Abs(p.y)<20000))
                        throw new Exception("Everest normals or vertices");
                    if(Math.Abs(p.x)==SummitRadius || Math.Abs(p.z)==SummitRadius){
                        if(offset> -95.995f)throw new Exception("Everest perimeter");
                        boundary++;
                    }
                    if((mode==1 || mode==2) && offset>SummitSkin+.002f || offset>allowance+SummitSkin+.002f)
                        throw new Exception("Everest relief envelope");
                    if(p.x==0 && p.z==0 && mode==2 && offset>0)throw new Exception("Everest native crest");
                    if(mode==5){
                        int i=SummitMid+Mathf.RoundToInt(p.x/SummitStep),j=SummitMid+Mathf.RoundToInt(p.z/SummitStep);
                        if(p.y>data[j*SummitN+i]+83-Sag(p.x,p.z)+SummitSkin+.002f)
                            throw new Exception("Everest between-sample clearance");
                    }
                    peak=Math.Max(peak,p.y);
                }
                if(boundary!=384 || (mode==0 || mode==4) && Math.Abs(peak-SummitHeight-SummitSkin)>.02f)
                    throw new Exception("Everest peak or seam");
                for(int k=0;k<3*b.Triangles;k+=3){
                    var a=b.V[b.Index(k)];var c=b.V[b.Index(k+1)];var d=b.V[b.Index(k+2)];
                    if(!(Vector3.Cross(c-a,d-a).y>0))throw new Exception("Everest winding");
                }
            }
        }
    }
    public sealed partial class Batch {
        internal int SummitVertex(Vector3 p,Vector3 n,int rgb,float elevation,float snow,float ice){
            int index=V.Count;
            // Previous geology bundles still render their stone and frost styles.
            Add(p,n,elevation,ice,rgb,snow>.54f?2:1);
            paramsUV[index]=new Vector2(snow>.54f?2:1,-1-snow);
            return index;
        }
        internal void SummitTriangle(int a,int b,int c){
            indices.Add(a);indices.Add(b);indices.Add(c);
        }
    }
}

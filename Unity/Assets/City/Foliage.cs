using System;
using UnityEngine;

namespace ReCivil
{
    public struct Plant
    {
        public bool Placed;
        public Vector3 Position;
        public float Size,Yaw;
        public int Kind,Variety;
    }
    public sealed class Foliage:Form
    {
        public Foliage(Batch b):base(b,Vector3.zero){}
        public Foliage(Batch b,Vector3 p,float size):base(b,p){factor=size;}
        public static void Scatter(District d) {
            var g=d.G;
            var rand=new System.Random(g.X*16384+g.Y);
            float lat=Math.Abs((float)g.Lat);
            // Municipal inventories take priority. The coarse satellite grid is only used
            // to fill canopy gaps, never as a list of individual trunks.
            byte[] points=g.TreePoints;
            var occupied=points==null?null:new bool[256*256];
            if(points!=null)for(int k=0;k<points.Length;k+=6){
                var p=(new Vector2(BitConverter.ToUInt16(points,k)+.5f,BitConverter.ToUInt16(points,k+2)+.5f)/65536f-Vector2.one*.5f)*g.Size;
                byte zone=d.Zone(p);
                if((zone&(District.Block|District.Water))!=0)continue;
                float h=g.H(p);if(h<-.45f || h>3600)continue;
                int kind=(zone&96)==0?Math.Min(2,(int)points[k+4]):((zone&96)>>5)-1;
                float scale=points[k+5]>0?Mathf.Clamp(points[k+5]*.2f/(kind==1?13.8f:11.8f),.32f,2.4f):.52f+(float)rand.NextDouble()*.46f;
                d.Plants.Add(new Plant{Position=Batch.P(p,h-.22f),Kind=kind,Size=scale,Yaw=(float)rand.NextDouble()*360});
                d.Registered++;
                d.Circle(p,Mathf.Max(6,scale*7),District.Urban);
                int u=points[k+1],v=points[k+3];
                for(int x=Math.Max(0,u-1);x<=Math.Min(255,u+1);x++)
                    for(int y=Math.Max(0,v-1);y<=Math.Min(255,v+1);y++)occupied[x+y*256]=true;
            }
            // Reduce spacing only for high-detail tiles. Thin meadow
            // samples to retain open grazing areas and cap dense interiors.
            float spacing=g.Complexity==2?9.5f:12;
            if(g.Climate!=0){
                // Bound the candidate count before jitter so thinning is spatially uniform.
                float maxSide=g.SparseHabitat?92:164;
                spacing=Mathf.Max(g.SparseHabitat?17:spacing,g.Size/maxSide);
            }
            int slots=Mathf.CeilToInt(g.Size/spacing);
            float step=g.Size/slots;
            for(int i=0;i<slots;i++)for(int j=0;j<slots;j++) {
                var p=new Vector2((i+.12f+.76f*(float)rand.NextDouble())*step-g.Size/2,
                    (j+.12f+.76f*(float)rand.NextDouble())*step-g.Size/2);
                byte z=d.Zone(p);
                if((z&(District.Block|District.Water|District.Verge))!=0 || (z&(District.Meadow|District.Forest))==0)continue;
                if(g.Cover!=null && (z&96)==0) {
                    int x=(int)((p.x/g.Size+.5f)*256),y=(int)((p.y/g.Size+.5f)*256);
                    int land=g.Cover[x+256*y];
                    int ortho=g.Ortho==null?0:g.Ortho[(int)((p.x/g.Size+.5f)*1024)+(int)((p.y/g.Size+.5f)*1024)*1024];
                    if((ortho!=0?ortho!=1:(land!=10 && land!=95)) || (occupied!=null && occupied[x+256*y]))continue;
                }
                float h=g.H(p),slope=Mathf.Abs(g.H(p+Vector2.up*6)-h)+Mathf.Abs(g.H(p+Vector2.right*6)-h);
                if(h<-.4f || slope>4 || h>3600)continue;
                bool forest=(z&District.Forest)!=0;
                float cluster=.5f+.25f*Mathf.Sin(p.y*.083f)+.25f*Mathf.Sin((p.x+p.y*.4f)*.065f);
                if(!forest && rand.NextDouble()>spacing*spacing/144)continue;
                if(rand.NextDouble()>(forest?.46f+.47f*cluster:.065f+.26f*cluster*cluster))continue;
                int kind=lat<28 && h<400 && rand.NextDouble()<.24?2:h>1400 || rand.NextDouble()<(lat>53?.44:.11)?1:0;
                if(g.Climate!=0 && (z&96)==0){
                    if(g.Climate==3 || Wilderness.Arid(g.Climate))kind=0;
                    else if(g.Climate>=17 && (g.Climate%4==3 || g.Climate%4==0))kind=1;
                    else if(g.Climate<=2 && h<900)kind=rand.NextDouble()<.28?2:0;
                }
                if((z&96)!=0)kind=((z&96)>>5)-1;
                int variety=0;
                if((z&96)==0 && kind==0 && rand.NextDouble()<.46){
                    if(lat>44) variety=1;
                    else if(lat>30 && lat<44 && g.Lon>=-10 && g.Lon<40) variety=2;
                    else if(lat<26 && g.Lon>14 && g.Lon<44) variety=3;
                }
                // Never replace surveyed trees, manually planted specimens or species masks.
                if((z&96)==0 && kind!=2){
                    int regional=RegionalForm(d,p,h,kind,cluster);
                    if(regional!=0)variety=regional;
                    else if(g.Climate==3 && g.Lon>14 && g.Lon<47)variety=3;
                }
                d.Plants.Add(new Plant{Position=Batch.P(p,h-.45f),Kind=kind,Variety=variety,Size=.64f+(float)rand.NextDouble()*.64f,Yaw=(float)rand.NextDouble()*360});
            }
        }
        // Plant.Variety is independent of the three trunk/contact categories.
        // Patches vary in composition without consuming a new random number in Scatter.
        public const int RegionalCount=5, RegionalFirst=25;
        public static int TreeModel(int variety,bool near){
            if(variety>=4 && variety<4+RegionalCount)
                return RegionalFirst+variety-4+(near?0:RegionalCount);
            if(variety>=1 && variety<=3)return (near?14:17)+variety;
            throw new ArgumentOutOfRangeException(nameof(variety));
        }
        static int RegionalForm(District d,Vector2 p,float elevation,int kind,float cluster){
            Grid g=d.G;
            double lat=g.Lat,lon=g.Lon;
            uint sample;
            unchecked{
                sample=(uint)((int)(p.x*8)*71377 ^ (int)(p.y*8)*15731 ^ g.X*53117 ^ g.Y*27109);
                sample=(sample^(sample>>16))*0x7feb352du;
                sample^=sample>>15;
            }
            float roll=(sample&65535)/65536f;
            if(kind==1){
                // Pacific coastal conifers intermingle below the subalpine belt.
                bool pacific=lat>39 && lat<59 && lon> -137 && lon< -115;
                bool japan=lat>30 && lat<41 && lon>129 && lon<142;
                if(elevation<1600 && pacific && roll<.28f+.47f*cluster)return 7;
                if(elevation<1250 && japan && roll<.18f+.49f*cluster)return 7;
                return 0;
            }
            if(Math.Abs(lat)<30 && elevation<20 && g.Cover!=null){
                int u=Mathf.Clamp((int)((p.x/g.Size+.5f)*256),0,255);
                int v=Mathf.Clamp((int)((p.y/g.Size+.5f)*256),0,255);
                if(g.Cover[v*256+u]==95)return 8;
            }
            if(lat< -15 && lat> -44 && lon>112 && lon<154 && roll<.45f+.49f*cluster)return 5;
            // Favor streamside crowns over upland forms. A second independent
            // sample lets nearby patches mix rather than replacing every tree.
            float blend=(sample>>16)/65536f;
            if(Math.Abs(lat)>26 && Math.Abs(lat)<58 && elevation<1100 && roll<.56f){
                var east=Vector2.right*19;var north=Vector2.up*19;
                if(((d.Zone(p+east)|d.Zone(p-east)|d.Zone(p+north)|d.Zone(p-north))&District.Water)!=0)return 4;
            }
            if(elevation<1550 && lat>28 && lat<46 && lon>123 && lon<147 && roll<.16f+.48f*cluster)return 6;
            if(elevation<1200 && lat>38 && lat<49 && lon> -90 && lon< -65 && blend<.07f+.37f*cluster)return 6;
            if(lat>48 && lat<66 && lon> -10 && lon<55 && elevation<1200 && blend<.26f*cluster)return 1;
            if(elevation<1350 && lat>6 && lat<27 && lon>68 && lon<83 &&
               (g.Climate==3 || g.Climate==6) && blend<.25f+.44f*cluster)return 3;
            return 0;
        }
        void Card(Vector3 a,Vector3 b,Vector3 c,Vector3 d,int color,int style,float v0=0,float height=1) {
            m.Face(World(a),World(b),World(c),World(d),color,style,1,height,v0);
        }
        // Signed UVs are the ellipsoid's principal and transverse radii, in local
        // metres. The normal carries its 3D principal direction. Storage corners
        // straddle all three axes to keep automatic Mesh.bounds conservative.
        int splatIndex;
        // A folded diamond follows the midrib. Vary pitch, roll and apical
        // droop independently, even for adjacent leaves on one terminal shoot.
        void Blade(Vector3 p,Vector3 direction,float length,float seed,int color,bool needle){
            Vector3 d=(direction+Vector3.down*(.13f+.16f*Mathf.Cos(seed*5.9f))).normalized;
            var side=Vector3.Cross(d,Mathf.Abs(d.y)>.91f?Vector3.forward:Vector3.up).normalized;
            var normal=Vector3.Cross(side,d);
            float roll=Mathf.Sin(seed*2.71f)*1.16f;
            Vector3 w=(side*Mathf.Cos(roll)+normal*Mathf.Sin(roll))*(length*(needle?.245f:.599f));
            var mid=p+d*length*(.46f+.09f*Mathf.Sin(seed*1.99f))-normal*(length*.053f);
            var end=p+d*length-Vector3.up*length*(.061f+.1f*Mathf.Sin(seed*3.8f));
            int k=m.V.Count;float before=m.Seed;m.Seed=needle?-1-Mathf.Abs(seed):1+Mathf.Abs(seed);
            m.Face(World(p),World(mid+w),World(end),World(mid-w),color,31,1,1);
            m.Seed=before;
            var N=Vector3.Cross(w,end-p).normalized;
            if(N.y<0)N=-N;
            var shade=(p-new Vector3(0,5.6f,0)).normalized;
            for(int i=0;i<4;i++)m.Normals[k+i]=Rotate((N*.67f+shade*.58f+Vector3.up*.49f+
                side*(i==1?.27f:i==3?-.27f:0)).normalized,yaw);
        }
        void Spray(Vector3 c,Vector3 d,Vector3 w,Vector3 n,float radius,int tint,bool pine,float seed){
            int forks=radius>.75f?3:1;
            float len=Mathf.Clamp(radius*.64f,.26f,.84f);
            for(int j=0;j<forks;j++){
                float a=seed+j*2.39996f;
                Vector3 lateral=w*Mathf.Cos(a)+n*Mathf.Sin(a);
                var start=c;
                var tip=c+len*(d*(.40f+.38f*Mathf.Sin(a*3.79f))+lateral*.86f);
                Vector3 stem=(tip-start).normalized;
                var edge=Vector3.Cross(stem,d).normalized;
                float thickness=pine?.0045f:.0065f;
                m.Tri(World(start-edge*thickness),World(start+edge*thickness),World(tip),0x685236,10);
                for(int i=0;i<8;i++){
                    float f=(i+.87f)/8f,theta=a+i*2.39996f;
                    var outDir=Vector3.Cross(edge,stem)*Mathf.Cos(theta)+edge*Mathf.Sin(theta);
                    var dir=outDir*(1-.41f*f)+stem*(.28f+.49f*f)+Vector3.up*(.18f*Mathf.Sin(theta*3.57f));
                    float l=(pine?.235f:.267f)*(.96f+.27f*Mathf.Cos(theta*4.11f));
                    Blade(Vector3.Lerp(start,tip,f),dir,l,theta,tint,pine);
                }
            }
        }
        void Flock(Vector3 center,Vector3 axis,float radius,float transverse,int colour,int id){
            if(id==14 || id==20){
                // Render close branches in object space. Identical vertices and
                // alpha are used by the sun and camera, including the wind.
                var d=axis.normalized;
                var baseSide=Vector3.Cross(d,Mathf.Abs(d.y)<.95f?Vector3.up:Vector3.forward).normalized;
                var rise=Vector3.Cross(baseSide,d);
                float phase=++splatIndex*2.399963f;
                var outward=(center-new Vector3(0,6.1f,0)).normalized;
                if(hero){
                    Spray(center,d,baseSide,rise,radius,colour,id==20,phase);
                    if(id==14 || radius<.61f)return;
                }
                int panels=hero?3:splatIndex%3==0?2:1;
                for(int j=0;j<panels;j++){
                    float phi=phase+j*1.36f;
                    var w=baseSide*Mathf.Cos(phi)+rise*Mathf.Sin(phi);
                    var along=(d+rise*.23f*Mathf.Sin(phi*4.26f))*radius*(id==20?.97f:.79f);
                    var across=w*transverse*1.12f;
                    var c=center+rise*(Mathf.Sin(phi*.63f)*.14f);
                    var bend=Vector3.Cross(d,w)*(.39f*transverse);
                    float saved=m.Seed;
                    m.Seed=splatIndex*.618034f+j*.43f;
                    int begin=m.V.Count;
                    m.Face(World(c-along-across),World(c+along-across*.85f-bend),World(c+along+across*1.06f),World(c-along+across-bend),
                        colour,id==14?29:30,2,2,-1,-1);
                    for(int k=0;k<4;k++){
                        var growth=(k==0 || k==3?-d:d)*.25f+(k<2?-w:w)*.43f;
                        m.Normals[begin+k]=Rotate((outward*.73f+Vector3.up*.77f+growth).normalized,yaw);
                    }
                    m.Seed=saved;
                }
                return;
            }
            int start=m.V.Count;
            float a=radius*factor,b=transverse*factor;
            Vector3 p=World(center),u=V(a,0,a),v=V(0,b,0);
            float last=m.Seed;
            m.Seed=++splatIndex*.618033989f;
            m.Face(p-u-v,p+u-v,p+u+v,p-u+v,colour,id,2*a,2*b,-b,-a);
            m.Seed=last;
            Vector3 dir=Rotate(axis.normalized,yaw);
            for(int i=start;i<start+4;i++)m.Normals[i]=dir;
        }
        void Stem(Vector3 basePoint,Vector3 tip,float r0,float r1,int sides,int colour){
            var axis=(tip-basePoint).normalized;
            var x=Vector3.Cross(Mathf.Abs(axis.x)<.87f?Vector3.right:Vector3.forward,axis).normalized;
            var z=Vector3.Cross(axis,x);
            for(int i=0;i<sides;i++){
                float a=i*Mathf.PI*2/sides,b=(i+1)*Mathf.PI*2/sides;
                var u=x*Mathf.Cos(a)+z*Mathf.Sin(a);var v=x*Mathf.Cos(b)+z*Mathf.Sin(b);
                Quad(basePoint+u*r0,basePoint+v*r0,tip+v*r1,tip+u*r1,colour,10);
            }
        }
        bool hero;
        // End shoots are anchored to actual fork tips. Individual blades only
        // exist on the nearest instances. Each blade is a tapered, veined cutout.
        void Shoot(Vector3 root,Vector3 end,float phase,bool pine){
            Vector3 d=(end-root).normalized;
            var across=Vector3.Cross(d,Vector3.up).normalized;
            var normal=Vector3.Cross(across,d);
            Stem(root,end,.024f,.006f,3,0x665139);
            for(int j=0;j<3;j++){
                float a=phase+j*2.4f;
                var lateral=across*Mathf.Cos(a)+normal*Mathf.Sin(a);
                var p=Vector3.Lerp(root,end,.52f+.225f*j);
                var q=p+(d*.87f+lateral*.74f+Vector3.up*(pine?-.16f:.21f))*(pine?.46f:.69f);
                var side=Vector3.Cross(q-p,normal+Vector3.up*.45f).normalized;
                var axis=(q-p).normalized;
                Stem(p,q,.0095f,.002f,3,0x685334);
                // Three short independently inclined sprays follow each terminal twig.
                // Keep the separately modelled tip leaves outside of the inner sprays.
                Flock(Vector3.Lerp(p,q,.34f),axis+side*(j-1)*.43f,pine?.49f:.66f,pine?.31f:.51f,
                    pine?0x476439:j==1?0x71893a:0x587332,pine?20:14);
                int n=pine?12:10;
                for(int i=0;i<n;i++){
                    float t=(i+.6f)/n,seed=phase+i*2.4f+j*3.7f;
                    var baseP=Vector3.Lerp(p,q,t);
                    float sign=(i&1)==0?1:-1;
                    var outDir=(axis*(.42f+.27f*t)+side*sign*(.71f+.23f*Mathf.Cos(seed))
                        +Vector3.up*(.39f*Mathf.Sin(seed)-.18f)).normalized;
                    float len=(pine?.151f:.222f)*(.91f+.21f*Mathf.Cos(seed*9));
                    int c=pine?(i%2==0?0x345337:0x537641):i%3==0?0x516c30:i%3==1?0x76913b:0x3d5a28;
                    Blade(baseP,outDir,len,seed,c,pine);
                }
            }
        }
        void Oak(bool close){
            const int bark=0x68533e;
            if(close){
                var ankle=V(.085f,1.18f,-.04f);var fork=V(.52f,3.3f,.16f);
                Stem(V(0,-.69f,0),ankle,.435f,.298f,8,bark);
                Stem(ankle,fork,.336f,.28f,7,bark);
                Stem(fork,V(-.19f,8.1f,-.26f),.281f,.087f,6,0x604830);
                for(int j=0;j<5;j++){
                    float a=j*2.4f;
                    Stem(Polar(.76f,-.31f,a),ankle*.62f,.145f,.08f,3,0x5b4837);
                }
            }else Stem(V(0,-.2f,0),V(0,6.5f,0),.405f,.196f,3,bark);
            // Fork height, limb length and terminal clusters all change together
            // between the lower spreading branches and the upright crown.
            for(int j=0;j<8;j++){
                float a=j*2.399963f+.41f,t=j/7f;
                Vector3 dir=Polar(1,0,a),side=Polar(1,0,a+Mathf.PI*.5f);
                float forkHeight=2.34f+t*3.86f;
                Vector3 root=forkHeight<3.3f?Vector3.Lerp(V(.085f,1.18f,-.04f),V(.52f,3.3f,.16f),(forkHeight-1.18f)/2.12f):
                    Vector3.Lerp(V(.52f,3.3f,.16f),V(-.19f,8.1f,-.26f),(forkHeight-3.3f)/4.8f);
                Vector3 elbow=root+dir*(1.93f-.49f*t)+Vector3.up*(1.03f+.31f*(j%3));
                Vector3 centre=dir*(4.22f-2.1f*t+.71f*Mathf.Sin(a*2.18f))+Vector3.up*(4.57f+5.44f*t+.63f*Mathf.Sin(j*3.7f));
                int tint=j<3?0x5f903f:j<6?0x769e46:0x87ab4e;
                if(!close){
                    Flock(centre,side+Vector3.up*.19f,3.32f,2.79f,tint,25);
                    continue;
                }
                Stem(root,elbow,.195f,.12f,4,bark);
                if(hero){
                    var inner=Vector3.Lerp(elbow,centre,.48f)+side*(.92f*Mathf.Sin(a*3.19f))+Vector3.up*.64f;
                    Shoot(elbow,inner,a+.65f,false);
                    if(j%2==1)Shoot(elbow,inner+side*.81f-Vector3.up*.49f,a-1.23f,false);
                }
                if(j>3)Flock((elbow+centre)*.5f,dir+Vector3.up*.61f,1.86f,1.07f,0x4a732e,14);
                for(int s=-1;s<=1;s+=2){
                    float split=Mathf.Sin(4.71f*j+1.75f*s);
                    var tip=centre+side*(s*(.915f+.31f*split))+Vector3.up*(s*.36f+.52f*split);
                    Stem(elbow,tip,.106f,.03f,3,bark);
                    Flock(tip,dir+Vector3.up*.59f,1.73f,1.16f,tint,14);
                    for(int k=0;k<7;k++){
                        float scatter=Mathf.Sin(j*5.94f+k*12.91f+s*4.57f);
                        float angle=a+k*2.399963f+s*.793f+scatter*.56f;
                        float lift=(k-3)*.39f+split*.37f;
                        var radial=Polar(1.36f+.41f*scatter-.32f*Mathf.Abs(lift),lift,angle);
                        var p=tip+radial;
                        if(hero)Shoot(tip,p,angle,false);
                        Flock(p,radial+dir*.57f+Vector3.up*(.3f+scatter*.35f),
                            (1.42f+.34f*Mathf.Sin(k*3.7f+a)),.78f+.15f*scatter,
                            k<2?0x426429:k>=4 && j>=3?0x729346:tint,14);
                    }
                }
            }
            if(hero){
                var leader=V(-.19f,8.1f,-.26f);
                for(int k=0;k<5;k++)Shoot(leader,leader+Polar(1.04f,1.93f+.17f*k,2.4f*k),k*2.41f,false);
            }
            // Central volumes close the canopy in nadir views.
            if(!close)Flock(V(0,6.44f,.1f),Vector3.up,2.84f,3.61f,0x4b742e,25);
            Flock(V(.51f,8.66f,.04f),V(0,1,.27f),2.36f,2.12f,0x73943a,close?14:25);
            Flock(V(-.3f,10.09f,.46f),V(1,.17f,.18f),2.39f,1.92f,0x89ad48,close?14:25);
            if(!close)return;
            for(int i=0;i<11;i++){
                var v=Polar(1.35f+.24f*(i%4),.73f-.28f*(i%4),i*2.4f);
                Flock(V(-.28f,10.02f,.28f)+v,v,1.51f,.74f+.085f*(i%4),i%2==0?0x80a544:0x8fb149,14);
            }
        }
        void Spruce(bool close){
            const int bark=0x5c4432;
            Stem(V(0,-.15f,0),V(0,13.45f,0),.34f,.04f,close?7:3,bark);
            for(int layer=0;layer<8;layer++){
                float t=layer/7f,r=3.07f-2.27f*t,h=3.18f+9.33f*t;
                int arms=6-layer/2;
                Vector3 core=V(0,h,0);
                int colour=layer<3?0x3b663d:layer<6?0x497640:0x609155;
                if(!close){
                    // An oblate ellipsoid gives the lower tiers their horizontal
                    // spread, then narrows to the upright leader of the crown.
                    Flock(core,Vector3.up,1.74f,r*1.42f,colour,26);
                    if(layer<4)Flock(core+Polar(r*.6f,-.45f,layer*2.4f),Polar(1,-.28f,layer*2.4f),1.83f,1.11f,colour,26);
                    continue;
                }
                Flock(core,Vector3.up,1.91f,r*.81f,0x305330,20);
                for(int i=0;i<arms;i++){
                    float angle=i*2*Mathf.PI/arms+layer*2.39996f;
                    Vector3 dir=Polar(1,0,angle),side=Polar(1,0,angle+1.57f);
                    float length=r*(1+.128f*Mathf.Cos(angle*3.73f));
                    Vector3 tip=core+dir*length-Vector3.up*(.57f+.48f*Mathf.Sin(i*1.72f+layer));
                    Stem(core,tip,.083f,.014f,3,bark);
                    Flock((core+tip)*.5f,tip-core,r*.79f,.75f,colour,20);
                    for(int s=-1;s<=1;s+=2){
                        var twig=dir+side*s*.61f-Vector3.up*.39f;
                        if(hero)Shoot(Vector3.Lerp(core,tip,.58f),tip+twig*.39f,angle+s*2,true);
                        Flock(Vector3.Lerp(core,tip,.79f)+side*s*r*.159f,twig,.82f+r*.19f,.48f,colour,20);
                    }
                }
            }
            Flock(V(0,13.14f,0),Vector3.up,1.53f,.67f,0x649159,close?20:26);
        }
        // Silver birch, columnar cypress and flat-topped acacia.
        void Woodland(int variety,bool close){
            bool birch=variety==1,cypress=variety==2;
            int bark=birch?0xd7d2bb:0x62503e;
            var fork=V(birch?.27f:0,cypress?11:birch?8:4,0);
            Stem(V(0,-.35f,0),fork,birch?.22f:.34f,.086f,close?7:3,bark);
            if(birch && close)for(int i=1;i<13;i++){
                var p=fork*(i/14f);
                Stem(p,p+Vector3.up*(i%2==0?.093f:.042f),.235f-i*.009f,.231f-i*.009f,5,0x554d46);
            }
            for(int i=0;i<10;i++){
                float a=i*2.39996f,t=i/9f;
                var root=fork*(cypress?.1f+.86f*t:.62f+.38f*t);
                float spread=cypress?.43f:birch?2.1f-t:4.8f-3.6f*t;
                var tip=root+Polar(spread,cypress?1.2f:birch?2+t:3+.66f*Mathf.Cos(a),a);
                int color=cypress?0x385932:birch?(i%2==0?0x99ad53:0x76a051):0x859548;
                if(close)Stem(root,tip,.098f,.022f,4,bark);
                float length=cypress?2:birch?2.35f:1.23f;
                float width=cypress?1-.46f*t:birch?1.71f:2.76f;
                if(!close){Flock(tip,Vector3.up,length,width,color,cypress?26:25);continue;}
                for(int j=0;j<7;j++){
                    var end=tip+Polar(width*.57f,length*(j-3)*.19f,a+j*2.4f);
                    Stem(tip,end,.028f,.009f,3,bark);
                    Flock(end,(end-tip).normalized+Vector3.up*.41f,width*.74f+.39f,length*.55f,color,cypress?20:14);
                }
            }
        }
        // Near and distant forms share crown anchors and a trunk. Distant crowns
        // use the existing anisotropic foliage kernels, without extra materials.
        void Willow(bool close){
            const int bark=0x655038;
            var crotch=V(.36f,3.4f,-.17f);
            Stem(V(0,-.65f,0),crotch,.45f,.31f,close?7:3,bark);
            for(int i=0;i<9;i++){
                float a=i*2.39996f;
                var knuckle=crotch+Polar(1.9f,4.4f+.67f*Mathf.Sin(i),a);
                var tip=knuckle+Polar(1.49f,.57f*Mathf.Cos(2*a),a);
                int tint=i%3==0?0x8eae49:i%3==1?0x709b44:0x679145;
                if(!close){
                    Flock(tip-Vector3.up*1.74f,Vector3.up,3.73f,1.64f,tint,25);
                    continue;
                }
                Stem(crotch,knuckle,.19f,.105f,4,bark);
                Stem(knuckle,tip,.109f,.044f,3,bark);
                Flock(knuckle,tip-knuckle,2.31f,1.61f,0x81aa4b,14);
                for(int j=-1;j<=1;j++){
                    var shoulder=tip+Polar(.85f,.37f,a+j*1.34f);
                    float length=3.25f+.65f*(j+1)+.7f*Mathf.Sin(i*2.7f+j);
                    var end=shoulder+Polar(.21f,-length,a);
                    Stem(tip,shoulder,.049f,.026f,3,bark);
                    Stem(shoulder,end,.03f,.006f,3,bark);
                    if(j!=0)Blade(end,Polar(.48f,-1,a+j),.37f,a+j,tint,true);
                    Flock(Vector3.Lerp(shoulder,end,.24f),Vector3.down,length*.43f,.74f,tint,14);
                    Flock(Vector3.Lerp(shoulder,end,.76f),Vector3.down,length*.42f,.49f,0x628538,14);
                }
            }
            Flock(V(.23f,8.88f,0),Vector3.up,1.68f,3.19f,0x93ac52,close?14:25);
        }

        void Gum(bool close){
            const int bark=0xc1b49f;
            var knee=V(.14f,3.3f,-.21f);
            var fork=V(-.56f,6.27f,.37f);
            if(close){
                Stem(V(0,-.62f,0),knee,.4f,.29f,7,0x9c8a70);
                Stem(knee,fork,.31f,.22f,6,bark);
                // Curl narrow lengths of shed outer bark away from the trunk.
                for(int i=0;i<7;i++){
                    float a=i*2.4f;
                    var start=Vector3.Lerp(knee,fork,.24f+.104f*i)+Polar(.21f,0,a);
                    var curl=start+Polar(.19f,-.41f,a);
                    var end=curl+Polar(.06f,-.37f-.14f*(i%3),a+.76f);
                    var w=Polar(.053f,0,a+1.57f);
                    Quad(start-w,start+w,curl+w,curl-w,0x937350,10);
                    m.Tri(World(curl-w),World(curl+w),World(end),0xb39975,10);
                }
            }else Stem(V(0,-.62f,0),fork,.36f,.18f,3,bark);
            for(int i=0;i<8;i++){
                float a=i*2.39996f,t=i/7f;
                var joint=fork+Polar(1.83f-t,1.36f+t*2.66f,a);
                var tip=joint+Polar(1.72f-t*.49f,.62f+.86f*t,a+.36f);
                int tint=i%2==0?0x608473:0x77945b;
                if(!close){Flock(tip,Polar(.43f,1,a),1.91f,1.83f,tint,25);continue;}
                Stem(fork,joint,.14f,.073f,5,bark);
                Stem(joint,tip,.081f,.04f,4,bark);
                Flock(tip,Polar(.3f,-1,a),1.7f,1.25f,tint,14);
                for(int j=0;j<4;j++){
                    var twig=tip+Polar(1.19f,.56f*Mathf.Sin(i+j*2.8f),a+j*1.57f);
                    Stem(tip,twig,.037f,.012f,3,0x8a7962);
                    for(int s=-1;s<=1;s+=2)
                        Blade(twig,Polar(.75f,-1,a+j*1.57f+s*.89f),.39f,a+j+s,tint,true);
                    Flock(twig+Vector3.down*.44f,Polar(.54f,-1,a+j),1.27f,.68f,j==0?0x436e59:tint,14);
                }
            }
        }

        void Maple(bool close){
            const int bark=0x604335;
            var fork=V(.17f,2.36f,.09f);
            Stem(V(0,-.63f,0),fork,.34f,.23f,close?7:3,bark);
            for(int i=0;i<11;i++){
                float t=i/10f,a=i*2.39996f;
                var elbow=fork+Polar(1.65f-t,1.34f+3.4f*t,a);
                var pad=elbow+Polar(2.1f-1.47f*t,.88f+1.49f*t,a+.16f);
                int color=i<4?0x733536:i<8?0x9d4032:0xba5339;
                if(!close){Flock(pad,Vector3.up,1.47f,2.43f,color,25);continue;}
                Stem(fork,elbow,.146f,.074f,4,bark);
                Stem(elbow,pad,.078f,.03f,3,bark);
                Flock(pad,Polar(1,.09f,a),2.11f,1.14f,color,14);
                for(int j=0;j<4;j++){
                    var shoot=pad+Polar(1.32f,j*.24f-.27f,a+j*1.57f);
                    Stem(pad,shoot,.03f,.008f,3,bark);
                    if(j%2==0){
                        // Paired winged seeds hang beneath the branch tip.
                        for(int s=-1;s<=1;s+=2){
                            var tip=shoot+Polar(.165f*s,-.135f,a+1.57f);
                            var w=Polar(.041f,0,a);
                            Quad(shoot,tip+w,tip-Vector3.up*.068f,tip-w,0xd9964a,10);
                        }
                    }
                    Flock(shoot,shoot-pad,1.31f,.94f,j==3?0xcd683e:color,14);
                }
            }
        }

        void Cedar(bool close){
            Stem(V(0,-.62f,0),V(.14f,13,0),.4f,.054f,close?8:3,0x804c35);
            for(int tier=0;tier<8;tier++){
                float t=tier/7f,r=3.1f-2.57f*t;
                var core=V(.14f*t,3.74f+9.19f*t,0);
                int green=tier<3?0x284e40:tier<6?0x36614e:0x507c55;
                if(!close){
                    Flock(core-Vector3.up*.38f,Vector3.up,1.8f,r*1.26f,green,26);
                    continue;
                }
                for(int i=0;i<4;i++){
                    float a=i*1.570796f+tier*2.39996f;
                    var tip=core+Polar(r,-.55f-.29f*Mathf.Cos(a*3),a);
                    Stem(core,tip,.089f,.019f,3,0x6e472f);
                    Flock((core+tip)*.5f,tip-core,r*.92f,.86f,green,20);
                    for(int j=-1;j<=1;j+=2){
                        var spray=tip+Polar(.32f*r,-.14f,a+j*1.68f);
                        // A folded evergreen fan bridges each floating spray.
                        var basePt=Vector3.Lerp(core,tip,.69f);
                        var fold=Vector3.Lerp(tip,spray,.44f)+Vector3.up*.13f;
                        m.Tri(World(basePt),World(fold),World(tip),green,10);
                        m.Tri(World(basePt),World(spray),World(fold),0x3b664b,10);
                        m.Tri(World(tip),World(fold),World(spray),green,10);
                        Flock(spray,Polar(.64f,-1,a),1.14f,.71f,green,20);
                    }
                }
            }
            Flock(V(.16f,13,.02f),Vector3.up,1.34f,.61f,0x679056,close?20:26);
        }

        void Mangrove(bool close){
            const int bark=0x72503b;
            var fork=V(.07f,3.11f,0);
            Stem(V(0,-.79f,0),fork,.35f,.24f,close?6:3,bark);
            for(int i=0;i<8;i++){
                float a=i*2.39996f;
                var tip=fork+Polar(2.74f-i*.19f,2.51f+i*.34f,a);
                int tint=i%2==0?0x557d32:0x456e38;
                if(!close){Flock(tip,Vector3.up,1.87f,2.35f,tint,25);continue;}
                // Stilt roots bend out of the trunk before plunging into the mud.
                var joint=Polar(1.35f,1.45f+.32f*Mathf.Sin(a),a);
                Stem(fork*.82f,joint,.157f,.109f,4,bark);
                Stem(joint,Polar(1.86f,-.86f,a+.28f),.12f,.062f,4,bark);
                var toe=Polar(1.97f,-.63f,a-.32f);
                var knee=Polar(1.72f,.69f,a-.17f);
                Stem(joint,knee,.089f,.062f,3,bark);
                Stem(knee,toe,.066f,.035f,3,0x56402d);
                Stem(Polar(2.37f,-.52f,a),Polar(2.32f,.32f+.24f*Mathf.Sin(a),a),.069f,.011f,3,bark);
                Stem(fork,tip,.123f,.043f,4,bark);
                Flock(tip,Vector3.up,1.51f,1.49f,tint,14);
                for(int j=0;j<4;j++){
                    var bud=tip+Polar(1.21f,.49f*Mathf.Cos(a+j),a+j*1.57f);
                    Stem(tip,bud,.047f,.012f,3,bark);
                    Flock(bud,bud-tip+Vector3.up*.61f,1.44f,.94f,j==1?0x68973e:tint,14);
                }
            }
        }
        public static void CheckRegionalModels(){
            foreach(int id in new[]{2,4,7,22,23}){
                var mesh=new Batch();
                new Foliage(mesh).Model(id);
                int ceiling=id==2?650:id==4?18:id==7?32:128;
                float extent=id==2 || id==7?13:2;
                if(mesh.Triangles<1 || mesh.Triangles>ceiling)
                    throw new InvalidOperationException("Plant budget "+id+": "+mesh.Triangles);
                foreach(var v in mesh.V)if(!(v.sqrMagnitude<extent*extent))
                    throw new InvalidOperationException("Plant bounds "+id);
            }
            for(int i=0;i<RegionalCount;i++){
                int high=0;
                for(int lod=0;lod<2;lod++){
                    var b=new Batch();
                    int id=TreeModel(4+i,lod==0);
                    new Foliage(b).Model(id);
                    if(b.Triangles<8 || b.Triangles>(lod==0?680:32) || lod==1 && high<=b.Triangles)
                        throw new InvalidOperationException("Regional canopy triangle count "+id+": "+b.Triangles);
                    foreach(var p in b.V)if(!(p.sqrMagnitude<17*17))throw new InvalidOperationException("Regional canopy extent "+id);
                    high=b.Triangles;
                }
            }
        }
        // Folded leaflets and flower heads stay in one instanced batch per habitat.
        void Understory(int id){
            const int stem=0x61723c;
            if(id==21){
                for(int i=0;i<6;i++){
                    float angle=2.39996f*i;
                    var outwards=Polar(1,0,angle);
                    var side=Polar(1,0,angle+1.570796f);
                    var last=Vector3.zero;
                    for(int k=1;k<=6;k++){
                        float t=k/6f;
                        var spine=outwards*(.65f*t)+Vector3.up*(.08f+1.2f*t-.94f*t*t);
                        var tip=spine+outwards*.1f;
                        m.Tri(World(last-side*.012f),World(last+side*.012f),World(tip),stem,12);
                        float half=.15f*(1-.7f*t);
                        for(int sign=-1;sign<=1;sign+=2){
                            var point=spine+sign*half*side+outwards*.065f;
                            m.Tri(World(last),World(point),World(spine),k<3?0x425d29:0x69843b,12);
                        }
                        last=spine;
                    }
                }
            }else if(id==22 || id==23){
                for(int i=0;i<7;i++){
                    var foot=Polar(.13f+i*.11f,0,2.4f*i);
                    var top=foot+Polar(.09f,.39f+.055f*(i%4),2.4f*i);
                    var s=Polar(.012f,0,2.4f*i+1.57f);
                    Quad(foot-s,foot+s,top+s,top-s,stem,12);
                    for(int sign=-1;sign<=1;sign+=2){
                        var node=Vector3.Lerp(foot,top,sign<0?.36f:.61f);
                        var mid=node+Polar(.067f*sign,.069f,i*2.4f);
                        Quad(node,mid+s*2,node+Polar(.15f*sign,.11f,i*2.4f),mid-s*2,0x64853e,12);
                    }
                    for(int j=0;j<5;j++){
                        float a=j*1.256637f+i*2.4f;
                        float lift=id==22?.024f:.081f;
                        var shoulder=top+Polar(.061f,lift*.67f,a);
                        var width=Polar(.033f,0,a+1.57f);
                        var tip=top+Polar(id==22?.099f:.065f,lift,a);
                        Quad(top,shoulder+width,tip,shoulder-width,id==22?0xf2cf58:0xb497db,12);
                    }
                    m.Tri(World(top+V(-.027f,.012f,-.02f)),World(top+V(0,.012f,.032f)),World(top+V(.027f,.012f,-.02f)),0xba741b,12);
                }
            }else{
                for(int i=0;i<6;i++){
                    float a=i*2.39996f,r=.24f-.018f*i;
                    var c=Polar(i*.14f,0,a);
                    for(int j=0;j<5;j++){
                        var a0=c+Polar(r,-.025f,a+j*1.256637f);
                        var a1=c+Polar(r,-.025f,a+(j+1)*1.256637f);
                        var top=c+Polar(r*.39f,r*(.5f+i*.07f),a);
                        m.Tri(World(a0),World(top),World(a1),j%3==0?0x8b8b70:0x68685e);
                    }
                }
            }
        }
        public const int Tussock=35,Thorn=36,Scree=37;
        void DryGround(int id){
            if(id==Tussock){
                for(int i=0;i<22;i++){
                    float a=i*2.39996f,h=.24f+.23f*(i%5)/4;
                    var root=Polar(.07f,0,a);var w=Polar(.033f,0,a+1.57f);
                    var bend=root+Polar(.10f,h*.67f,a);var tip=bend+Polar(.17f,h*.23f,a);
                    int col=i%3==0?0xb7964e:0xc6af6e;
                    Quad(root-w,root+w,bend+w*.52f,bend-w*.52f,col,12);
                    m.Tri(bend-w*.52f,bend+w*.52f,tip,col,12);
                }
            }else if(id==Thorn){
                for(int i=0;i<6;i++){
                    float a=i*2.39996f;
                    var fork=Polar(.23f,.24f+i*.041f,a);
                    Beam(Vector3.zero,fork,.026f,0x705439,0,3);
                    for(int j=-1;j<=1;j++){
                        var tip=fork+Polar(.22f,.13f,a+.85f*j);
                        Beam(fork,tip,.014f,0x856343,0,3);
                        var leaf=Polar(.12f,.035f,a+1.57f);
                        m.Tri(tip-leaf,tip+Vector3.up*.16f,tip+leaf,j==0?0x7c804b:0x939059,12);
                    }
                }
            }else{
                for(int i=0;i<5;i++){
                    var at=Polar(.29f*i,0,2.39996f*i);
                    float r=.45f-.071f*i;
                    var low=Ring(6,r,-.1f,i,.76f,at.x,at.z);
                    var high=Ring(6,r*.69f,r*.57f,i+.29f,.7f,at.x+.1f*r,at.z+.21f*r);
                    high[2].y+=r*.41f;high[3].y+=r*.28f;
                    Loft(low,high,i%2==0?0x8b8075:0x625f5c);
                }
            }
        }
        public void Model(int id) {
            if(id>=Tussock && id<=Scree){DryGround(id);return;}
            if(id>=RegionalFirst && id<RegionalFirst+2*RegionalCount){
                bool close=id<RegionalFirst+RegionalCount;
                hero=false;splatIndex=0;
                switch((id-RegionalFirst)%RegionalCount){
                    case 0:Willow(close);break;
                    case 1:Gum(close);break;
                    case 2:Maple(close);break;
                    case 3:Cedar(close);break;
                    case 4:Mangrove(close);break;
                }
                return;
            }
            if(id>=21 && id<=24){Understory(id);return;}
            if(id>=15 && id<=20){Woodland(1+(id-15)%3,id<18);return;}
            hero=id==8 || id==9;
            if(hero)id-=8;
            bool near=id<3;
            if(id==0 || id==5 || id==1 || id==6){
                // In preview batches a tree's translation is already baked into its
                // vertices. In flight the cached mesh receives its yaw by instancing.
                splatIndex=0;
                yaw=(origin.x*.87f+origin.z*.57f)%(Mathf.PI*2);
                if(id==0 || id==5)Oak(near);else Spruce(near);
            }else if(id==2 || id==7){
                var top=V(.8f,9,0);
                if(!near)Stem(V(0,-.59f,0),top,.32f,.205f,3,0x80684c);
                else{
                    Vector3 Trunk(float t)=>V(.8f*t*t,9.55f*t-.55f,.26f*Mathf.Sin(t*Mathf.PI));
                    for(int i=0;i<13;i++){
                        float t=i/13f,r=.347f-.146f*t;
                        var lo=Trunk(t);var hi=Trunk((i+1)/13f);
                        Stem(lo,hi,r,r-.011f,6,0x897050);
                        Stem(lo,Vector3.Lerp(lo,hi,.12f),r+.026f,r+.012f,6,0x64503c);
                    }
                    for(int i=0;i<6;i++){
                        var root=top+Polar(.125f,-.27f,i*1.0472f);
                        Stem(root,root+Polar(.58f,-.33f,i*1.0472f),.16f,.051f,4,0x85602f);
                    }
                }
                int n=near?17:6;
                for(int j=0;j<n;j++) {
                    float a=j*2.4f;
                    var mid=top+Polar(2,1+j%3*.4f,a);
                    var end=top+Polar(4.1f,-1.6f+j%4*.77f,a);
                    var w=Polar(near?.62f:1.05f,0,a+1.57f);
                    int col=j%2==0?0x5c7a35:0x416435;
                    if(!near)Card(top-w,top+w,end+w,end-w,col,21);
                    else {
                        Stem(top,mid,.065f,.028f,3,0x727d35);
                        Stem(mid,end,.029f,.006f,3,0x8b9743);
                        Card(top-w,top+w,mid+w,mid-w,col,21,0,.5f);
                        Card(mid-w,mid+w,end+w,end-w,col,21,.5f,.5f);
                    }
                }
            }else if(id==3 || id==14) {
                var rng=new System.Random(74);
                for(int j=0;j<16;j++) {
                    var p=Polar((float)rng.NextDouble()*1.48f,0,j*2.4f);
                    var w=Polar(.06f,0,j*2.1f);
                    var q=p+Polar(.18f,.19f+(float)rng.NextDouble()*.36f,j);
                    if(id==14)q.y*=j%3==0?.44f:.28f;
                    int color=id==14?(j%3==0?0x372c22:0x191818):(j%3==0?0x929348:0x74833b);
                    m.Tri(World(p-w),World(p+w),World(q),color,12);
                }
            }else{
                var baseRing=Ring(6,.267f,-.078f,.26f,.71f);
                var ridge=Ring(6,.162f,.123f,.53f,.66f,.048f,-.016f);
                ridge[2].y+=.066f;ridge[3].y+=.038f;
                Loft(baseRing,ridge,0x827769);
            }
        }
    }
}

using System;
using System.IO;
using UnityEditor;
using UnityEngine;

// Bake curved grass blades once in the editor. Each quadrant is an
// independent fan. R is illumination, G is fresh growth, B is seed hue.
static class MeadowBaker {
    const int Cell=512,Side=Cell*2,Scale=2,N=Cell*Scale;
    static float Random(System.Random r,float low,float high)=>
        low+(high-low)*(float)r.NextDouble();

    static void Blade(Color32[] samples,float root,float start,float height,float width,
                      float lean,float bend,float light,float fresh,float seed){
        int bottom=Math.Max(0,(int)(start*N)),top=Math.Min(N-8,(int)((start+height)*N));
        // Leave irregular channels between the sheaths, even after
        // downsampling. The canopy closes above the separated roots.
        float tuft=(float)Math.Sin(root*45.7f);
        for(int y=bottom;y<top;y++){
            float v=((y+.5f)/N-start)/height;
            float center=N*(root+v*(lean+v*bend));
            // Long leaves fold as they grow out of the sheath. The change
            // of lit side along a twist is baked, including the central rib.
            float fold=(float)Math.Sin(5.3f*v+root*137+lean*74);
            float body=width*N*(1-v*v)*(.78f+.49f*v)*(.72f+.28f*Math.Abs(fold));
            if(seed==0){
                // Separate the roots where the cards intersect the terrain.
                // Broader leaves above the narrow stems keep the canopy connected.
                float k=Math.Max(0,Math.Min(1,((y+.5f)/N-.131f-start*.35f)/.164f));
                float throat=.20f+.39f*(light-.77f);
                body*=throat+(1.26f-throat)*k*k*(3-2*k);
            }
            body*=1-.82f*tuft*tuft*Math.Max(0,Math.Min(1,1.7f-4*(y+.5f)/N));
            float radius=Math.Max(seed==.08f?1f:.48f,body);
            int left=Math.Max(8,(int)(center-radius)),right=Math.Min(N-9,(int)(center+radius));
            for(int x=left;x<=right;x++){
                float across=(x+.5f-center)/radius;
                if(Math.Abs(across)>1)continue;
                float side=.98f+fold*(across>0?.16f:-.16f);
                float ray=light*side*(.39f+.59f*v+.19f*Math.Max(0,1-5*Math.Abs(across)));
                samples[y*N+x]=new Color32((byte)Math.Min(255,ray*225),(byte)(fresh*255),(byte)(seed*255),255);
            }
        }
    }
    internal static Color32[] Bake(){
        var result=new Color32[Side*Side];
        var samples=new Color32[N*N];
        for(int cell=0;cell<4;cell++){
            Array.Clear(samples,0,samples.Length);
            // Establish the shorter outward leaves first, behind the flowering stems.
            var under=new System.Random(14391+cell*367);
            for(int group=0;group<11;group++){
                float baseX=.11f+group*.078f+Random(under,-.036f,.036f);
                float bend=Random(under,-.046f,.046f);
                for(int k=0;k<8;k++){
                    float fan=Random(under,-1,1);
                    float h=Random(under,.34f,.535f)*(1-.32f*Math.Abs(baseX-.5f));
                    Blade(samples,baseX+Random(under,-.017f,.017f),Random(under,.058f,.105f),
                          h,Random(under,.003f,.006f),.078f*fan+bend,.094f*fan,
                          Random(under,.73f,1.21f),Random(under,.34f,.96f),0);
                }
            }
            var rng=new System.Random(71071+cell*997);
            for(int tuft=0;tuft<9;tuft++){
                float root=.12f+tuft*.095f+Random(rng,-.03f,.03f);
                float height=Random(rng,.57f,.86f);
                float shoulder=Math.Abs(root-.5f);
                float leaves=height*(1-.54f*shoulder);
                height*=1-.8f*shoulder;
                float fresh=Random(rng,.52f,1);
                float wind=Random(rng,-.045f,.045f);
                for(int k=0;k<17;k++){
                    float fan=Random(rng,-1,1);
                    float h=leaves*Random(rng,.69f,1.03f)*(1-.245f*Math.Abs(fan));
                    float start=Random(rng,.026f,.153f);
                    // Retain a broken silhouette inside each trimmed atlas crown.
                    float limit=cell==0?.782f:cell==1?.700f:.882f;
                    h=Math.Min(h,limit-start-.18f*shoulder-.055f*Math.Abs(fan));
                    float lean=.065f*fan+wind;
                    float bend=.118f*fan+(.5f-root)*.072f;
                    float light=Random(rng,.77f,1.33f);
                    Blade(samples,root+Random(rng,-.012f,.012f),start,h,Random(rng,.0028f,.007f),
                        lean,bend,light,k==0?.12f:fresh,0);
                }
                if(cell!=1 && (tuft==cell+2 || (cell==3 && tuft==2))){
                    float h=Math.Min(cell==0?.724f:.82f,height+.12f);
                    Blade(samples,root,.042f,h,.0018f,wind,.028f,1.16f,.47f,.08f);
                    // Maturity varies independently of the placement random sequence.
                    int type=(cell*3+tuft*7)%5;
                    float ripe=type==0?.13f:type==1?.22f:type==2?.46f:type==3?.79f:.9f;
                    float growth=.20f+.82f*(1-ripe);
                    for(int k=0;k<10;k++){
                        float v=.84f+.014f*k;
                        float x=root+v*(wind+v*.028f);
                        float awn=(1-.071f*k)*(k%2==0?.011f:-.011f);
                        Blade(samples,x,.042f+v*h,.037f-.0014f*k,.0023f,awn,.002f,
                            .78f+.45f*ripe,growth,ripe);
                    }
                }
            }
            int visible=0;
            for(int y=0;y<Cell;y++)for(int x=0;x<Cell;x++){
                int r=0,g=0,b=0,hits=0;
                for(int i=0;i<Scale;i++)for(int j=0;j<Scale;j++){
                    var c=samples[(y*Scale+i)*N+x*Scale+j];
                    if(c.a==0)continue;
                    hits++;r+=c.r;g+=c.g;b+=c.b;
                }
                if(hits==0)continue;
                visible+=hits;
                result[(y+(cell>>1)*Cell)*Side+x+(cell&1)*Cell]=
                    new Color32((byte)(r/hits),(byte)(g/hits),(byte)(b/hits),(byte)(255*hits/(Scale*Scale)));
            }
            if(visible<N*N*.125f || visible>N*N*.62f)throw new InvalidDataException("Meadow coverage "+visible);
        }
        return result;
    }
    internal static void Run(){
        const string path="Assets/Materials/Meadow.png";
        if(File.Exists(path) && File.GetLastWriteTimeUtc(path)>File.GetLastWriteTimeUtc("Assets/Editor/MeadowBaker.cs"))return;
        var texture=new Texture2D(Side,Side,TextureFormat.RGBA32,false,true);
        try{
            texture.SetPixels32(Bake());texture.Apply();
            File.WriteAllBytes(path,texture.EncodeToPNG());
        }finally{UnityEngine.Object.DestroyImmediate(texture);}
        AssetDatabase.ImportAsset(path,ImportAssetOptions.ForceSynchronousImport);
    }
}

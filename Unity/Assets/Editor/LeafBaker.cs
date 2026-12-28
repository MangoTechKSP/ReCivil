using System;
using System.IO;
using UnityEditor;
using UnityEngine;
using Random=System.Random;

// Build four networks of small shoots. RGBA stores the leaf's irradiance, midrib
// and cutout, with two oak and two needle silhouettes in a mipmapped atlas.
internal static class LeafBaker {
    const int S=512,W=2*S;
    static Color32[] data;
    static Random rand;
    static int tile;
    static float R(float a,float b)=>a+(float)rand.NextDouble()*(b-a);
    static Vector2 Dir(float a)=>new Vector2(Mathf.Cos(a),Mathf.Sin(a));
    static void Paint(Vector2 root,Vector2 end,float width,float light,bool wood=false){
        Vector2 d=end-root;float len=d.magnitude;if(len<.1f)return;d/=len;
        int dy=tile/2*S,dx=tile%2*S;
        int x0=Mathf.Max(3,Mathf.FloorToInt(Mathf.Min(root.x,end.x)-width));
        int y0=Mathf.Max(3,Mathf.FloorToInt(Mathf.Min(root.y,end.y)-width));
        int x1=Mathf.Min(S-4,Mathf.CeilToInt(Mathf.Max(root.x,end.x)+width));
        int y1=Mathf.Min(S-4,Mathf.CeilToInt(Mathf.Max(root.y,end.y)+width));
        for(int y=y0;y<=y1;y++)for(int x=x0;x<=x1;x++){
            float t=((x-root.x)*d.x+(y-root.y)*d.y)/len;
            if(t<0 || t>1)continue;
            float side=((x-root.x)*d.y-(y-root.y)*d.x)/width;
            float edge=wood?1-t*.63f:Mathf.Pow(4*t*(1-t),.66f)*(.921f+.079f*Mathf.Cos(49*t));
            if(Mathf.Abs(side)>edge)continue;
            float irradiance=light*(.61f+.48f*t-.29f*side+(Mathf.Abs(side)<.12f?.27f:0f));
            data[x+dx+(y+dy)*W]=new Color32((byte)Mathf.Clamp(irradiance*225,5,255),(byte)(wood?0:255),(byte)(t*255),255);
        }
    }
    static void Branch(Vector2 p,float a,float length,int depth,bool pine){
        Vector2 end=p+Dir(a)*length;
        Paint(p,end,.86f+depth*.63f,.38f,true);
        if(depth>0){
            int forks=depth==2?5:3;
            for(int j=0;j<forks;j++){
                float t=.16f+.79f*j/(forks-1)+R(-.033f,.033f);
                Branch(Vector2.Lerp(p,end,t),a+R(.35f,1.14f)*(j%2==0?-1:1),length*R(.42f,.68f),depth-1,pine);
            }
        }
        if(depth>1)return;
        int count=pine?21:8;
        float light=R(.63f,1.22f);
        for(int j=0;j<count;j++){
            Vector2 start=Vector2.Lerp(p,end,(j+1f)/count);
            float angle=a+(j%2==0?-1:1)*R(.23f,1.56f);
            Paint(start,start+Dir(angle)*(pine?R(9,24):R(10,25)),pine?1.16f:R(2.4f,6.8f),light*R(.60f,1.41f));
        }
    }
    internal static void Run(){
        string path="Assets/Materials/Twigs.png";
        if(File.Exists(path) && File.GetLastWriteTimeUtc(path)>File.GetLastWriteTimeUtc("Assets/Editor/LeafBaker.cs"))return;
        rand=new Random(596);data=new Color32[W*W];
        for(tile=0;tile<4;tile++){
            // Asymmetrical terminal sprays with a stem at the branch end.
            // The projected axis in Foliage.shader maps the tip towards +U.
            for(int j=0;j<6;j++){
                float a=j*2.4f+R(-.68f,.68f);
                float len=R(86,133)*(1+.097f*Mathf.Cos(a));
                Branch(new Vector2(249,256)+Dir(a)*R(-16,18),a,len,2,tile>=2);
            }
            Branch(new Vector2(62,255),R(-.18f,.18f),137,2,tile>=2);
        }
        var t=new Texture2D(W,W,TextureFormat.RGBA32,false,true);
        t.SetPixels32(data);t.Apply();
        File.WriteAllBytes(path,t.EncodeToPNG());UnityEngine.Object.DestroyImmediate(t);data=null;
        AssetDatabase.ImportAsset(path,ImportAssetOptions.ForceSynchronousImport);
    }
}

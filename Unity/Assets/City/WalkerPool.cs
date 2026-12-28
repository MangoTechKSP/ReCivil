using System;
using UnityEngine;
using UnityEngine.Rendering;
using Object=UnityEngine.Object;

namespace ReCivil
{
    // The entire visible crowd shares eight meshes. Use vertex colour (cloth)
    // rather than the car-paint shader variant to avoid reflections on clothing.
    public sealed class WalkerPool : Form,IDisposable {
        const int Max=48,Models=8;
        readonly Mesh[] meshes=new Mesh[Models];
        readonly Matrix4x4[][] instances=new Matrix4x4[Models][];
        readonly int[] counts=new int[Models];
        readonly Material fleet;
        public int Count {get;private set;}
        public int Calls,Triangles;
        readonly int[] faces=new int[Models];

        public WalkerPool(Material fleet):base(null,Vector3.zero){
            this.fleet=fleet;
            for(int i=0;i<Models;i++){
                var batch=Build(i);faces[i]=batch.Triangles;
                meshes[i]=batch.Upload("ReCivil pedestrian "+i);
                instances[i]=new Matrix4x4[Max*2];
            }
        }
        WalkerPool(Batch batch):base(batch,Vector3.zero){}
        static readonly int[] jackets={0x985238,0x47727b,0xdbc6a3,0x405678};
        static readonly int[] tones={0xcf9369,0x906148,0xdfb69c,0xb88059};
        static Batch Build(int id){
            var b=new Batch();var f=new WalkerPool(b);
            const int denim=0x2d3747,sleeve=0x343842;
            if(id<4){
                int coat=jackets[id],skin=tones[id],hair=id==2?0x78543a:0x302a28;
                f.Drum(8,.164f,.153f,-.074f,.17f,coat,0,0,0,.78f);
                f.Drum(8,.153f,.20f,.17f,.48f,coat,0,0,0,.71f);
                f.Drum(8,.20f,.08f,.48f,.552f,coat,0,0,0,.71f);
                f.Drum(6,.068f,.064f,.545f,.63f,skin);
                f.Drum(8,.064f,.10f,.598f,.733f,skin,0,0,.018f,1.19f);
                f.Drum(8,.105f,.096f,.728f,.802f,hair,0,0,.003f,1.14f);
                f.Drum(8,.096f,.049f,.802f,.838f,hair,0,0,.003f,1.14f);
                f.Box(.152f,.075f,.655f,.738f,hair,0,0,-.068f);
                if(id==1 || id==3){
                    f.Box(.235f,.096f,.09f,.464f,0x292d33,0,0,-.157f);
                    for(int s=-1;s<=1;s+=2)f.Beam(V(s*.103f,.51f,.089f),V(s*.102f,.149f,.102f),.015f,0x33353c);
                }
            }
            if(id==4){
                f.Drum(6,.052f,.069f,-.29f,.028f,sleeve);
                f.Beam(V(0,-.272f,0),V(0,-.512f,.066f),.046f,sleeve,6);
                f.Drum(6,.032f,.045f,-.596f,-.503f,0xb58260,0,0,.073f);
            }
            if(id==5)f.Drum(7,.086f,.066f,0,.433f,denim);
            if(id==6)f.Drum(6,.065f,.049f,0,.433f,denim);
            if(id==7){
                f.Box(.119f,.243f,-.06f,.022f,0x282628,0,0,.044f);
                f.Box(.12f,.247f,-.08f,-.058f,0x7c766a,0,0,.044f);
            }
            return b;
        }
        public void Clear(){Calls=Triangles=Count=0;Array.Clear(counts,0,counts.Length);}
        void Push(int id,Matrix4x4 pose)=>instances[id][counts[id]++]=pose;
        void Leg(Matrix4x4 root,int id,Vector3 a,Vector3 b){
            var axis=b-a;
            Push(id,root*Matrix4x4.TRS(a,Quaternion.FromToRotation(Vector3.up,axis),V(1,axis.magnitude/.43f,1)));
        }
        #if UNITY_EDITOR
        public int InstanceCount(int id)=>counts[id];
        public Matrix4x4 Part(int id,int index)=>instances[id][index];
        public Mesh Shared(int id)=>meshes[id];
        #endif
        public void Pose(Walker p,Matrix4x4 world){
            var root=world*Matrix4x4.TRS(p.Position,p.Rotation,Vector3.one*p.Scale);
            float phase=p.Travel/1.32f;
            float gait=p.Down?0:1,fall=p.Down?Mathf.Clamp01(p.Age*3):0;
            Push(p.Shirt%4,root);
            for(int sign=-1;sign<=1;sign+=2){
                // During stance move the foot back at walking speed. Swing forward
                // above the pavement, solving a two-link knee for either foot.
                float t=Mathf.Repeat(phase+(sign>0?.5f:0),1)*2;
                float foot=t<1?.33f-.66f*t:Mathf.Lerp(-.33f,.33f,Mathf.SmoothStep(0,1,t-1));
                float lift=t<1?0:.118f*Mathf.Sin(Mathf.PI*(t-1));
                var hip=V(sign*.084f,0,0);
                var ankle=V(sign*(.084f+.058f*fall),-.786f+lift*gait-.055f*fall,foot*gait);
                var axis=ankle-hip;
                var knee=(hip+ankle)*.5f+V(0,axis.z,-axis.y).normalized*
                    Mathf.Sqrt(Mathf.Max(.001f,.43f*.43f-.25f*axis.sqrMagnitude));
                Leg(root,5,hip,knee);Leg(root,6,knee,ankle);
                Push(7,root*Matrix4x4.Translate(ankle));
                var swing=Quaternion.Euler(foot*58*gait+5,0,sign*(4+fall*22));
                Push(4,root*Matrix4x4.TRS(V(sign*.196f,.456f,0),swing,Vector3.one));
            }
            Count++;
        }
        public void Submit(Walkers flow,float dt,Matrix4x4 world,Vector3 localFocus,ViewCone view){
            if(flow==null)return;
            flow.Step(dt,localFocus);
            foreach(var p in flow.People){
                if(Count>=Max)break;
                if(view.Contains(world.MultiplyPoint3x4(p.Position),1.35f))Pose(p,world);
            }
        }
        public void Finish(){
            for(int i=0;i<Models;i++)if(counts[i]>0){
                Calls++;Triangles+=counts[i]*faces[i];
                Graphics.DrawMeshInstanced(meshes[i],0,fleet,instances[i],counts[i],null,
                    ShadowCastingMode.On,true,15,null,LightProbeUsage.Off,null);
                counts[i]=0;
            }
        }
        public void Dispose(){
            foreach(var mesh in meshes)if(mesh){
                if(Application.isPlaying)Object.Destroy(mesh);else Object.DestroyImmediate(mesh);
            }
        }
    }
}

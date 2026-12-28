using UnityEngine;

namespace ReCivil {
    // Shared by flight and the editor render checks. Never own or release
    // ReAtmo's rolling textures, which swap on every new weather bake.
    public struct SnowMaps {
        public Texture Chart,Sheet;
        public Vector4 East,North;
        public Vector3 Eye,RadiusKm;
        public Matrix4x4 Rotation;
        public float Fallback;
        public bool CloudsOnly;
        public bool Active=>Chart || Sheet || Fallback>.018f;
        static readonly int weather=Shader.PropertyToID("_RCWeather"),chart=Shader.PropertyToID("_RCChart"),
            sheet=Shader.PropertyToID("_RCSheet"),east=Shader.PropertyToID("_RCEast"),north=Shader.PropertyToID("_RCNorth"),
            eye=Shader.PropertyToID("_RCEye"),radius=Shader.PropertyToID("_RCRadius"),rotation=Shader.PropertyToID("_RCRotation");

        public void Apply(Material m) {
            m.SetVector(weather,new Vector4(Chart?1:0,Sheet?1:0,Fallback,Active?(CloudsOnly?2:1):0));
            m.SetTexture(chart,Chart);m.SetTexture(sheet,Sheet);
            if(!Active)return;
            m.SetVector(eye,Eye);
            if(Chart){m.SetVector(east,East);m.SetVector(north,North);}
            if(Sheet){m.SetVector(radius,RadiusKm);m.SetMatrix(rotation,Rotation);}
        }
    }
}

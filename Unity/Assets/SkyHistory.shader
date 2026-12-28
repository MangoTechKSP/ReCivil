Shader "ReCivil/SkyHistory" {
    Properties {
        _MainTex("Camera",2D)="black"{}
        _History("Last sky",2D)="black"{}
    }
    SubShader {
        Cull Off ZWrite Off ZTest Always
        Pass {
            CGPROGRAM
            #pragma target 3.5
            #pragma vertex vert_img
            #pragma fragment sky
            #include "UnityCG.cginc"
            sampler2D _MainTex,_History;
            UNITY_DECLARE_DEPTH_TEXTURE(_CameraDepthTexture);
            float4 _MainTex_TexelSize;
            float4x4 _SkyClip;
            float _Keep;
            half4 sky(v2f_img i):SV_Target{
                float2 uv=i.uv;
                float2 a=(uv-.5)*float2(6.2831853,3.14159265);
                float3 d=float3(sin(a.x)*cos(a.y),sin(a.y),cos(a.x)*cos(a.y));
                float4 clipPos=mul(_SkyClip,float4(d,0));
                half4 prior=tex2Dlod(_History,float4(uv,0,0));
                prior.a*=_Keep;
                if(d.y<.012 || clipPos.w<=0)return prior;
                float2 st=.5+.5*clipPos.xy/clipPos.w;
                if(any(st<.012) || any(st>.988))return prior;
                float depth=SAMPLE_DEPTH_TEXTURE(_CameraDepthTexture,st);
                #if UNITY_REVERSED_Z
                    if(depth>.000001)return prior;
                #else
                    if(depth<.999999)return prior;
                #endif
                #if UNITY_UV_STARTS_AT_TOP
                    if(_MainTex_TexelSize.y<0)st.y=1-st.y;
                #endif
                half3 current=tex2Dlod(_MainTex,float4(st,0,0)).rgb;
                return half4(lerp(current,prior.rgb,prior.a*.18),smoothstep(.013,.053,d.y));
            }
            ENDCG
        }
    }
    Fallback Off
}

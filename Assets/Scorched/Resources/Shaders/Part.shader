Shader "Scorched/Part"
{
    Properties { _MainTex ("", 2D) = "white" {} _Sim ("", 2D) = "black" {} }
    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" "IgnoreProjector"="True" } ZWrite Off Cull Off Blend One OneMinusSrcAlpha, Zero OneMinusSrcAlpha
        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 4.0
            #include "UnityCG.cginc"
            #include "Fow.cginc"
            sampler2D _MainTex, _Sim; UNITY_DECLARE_DEPTH_TEXTURE(_CameraDepthTexture);
            struct ad { float4 v : POSITION; float4 c : COLOR; float3 u : TEXCOORD0; float4 m : TEXCOORD1; };
            struct v2f { float4 p : SV_POSITION; float4 c : COLOR; float3 u : TEXCOORD0; float3 w : TEXCOORD1; float4 s : TEXCOORD2; nointerpolation float4 m : TEXCOORD3; };
            v2f vert(ad v) { v2f o; v.v.xyz = Lift(v.v.xyz); o.p = UnityWorldToClipPos(v.v.xyz); o.c = v.c; o.u = v.u; o.m = v.m; o.w = v.v.xyz; o.s = ComputeScreenPos(o.p); o.s.z = -UnityWorldToViewPos(v.v.xyz).z; return o; }
            float4 frag(v2f i) : SV_Target
            {
                float4 s;
                [branch] if (i.m.w > .5) { float2 dx = ddx(i.u.xy), dy = ddy(i.u.xy); float4 a0 = tex2Dgrad(_Sim, i.u.xy, dx, dy), a1 = tex2Dgrad(_Sim, i.u.xy + i.m.xy, dx, dy); s.a = lerp(a0.a, a1.a, i.m.z); s.rgb = (a0.rgb * a0.a * (1 - i.m.z) + a1.rgb * a1.a * i.m.z) / max(s.a, .004); /* at night only what burns keeps its light */ float lum = max(s.r, s.g); s.rgb *= lerp(1, i.m.w < 1.5 ? .16 : lerp(.16, 1, smoothstep(.014, .07, lum)), _Night); }
                else s = tex2D(_MainTex, i.u.xy); float d = LinearEyeDepth(SAMPLE_DEPTH_TEXTURE_PROJ(_CameraDepthTexture, UNITY_PROJ_COORD(i.s))); float a = s.a * i.c.a * saturate((d - i.s.z) / .7); clip(a - .003); float f = FowAt(float2(i.w.x, -i.w.z)); float3 c = i.c.rgb * s.rgb * lerp(.25, 1, f) * lerp(float3(1.12, 1, .84), 1, i.u.z); return float4(c * a, a * (1 - i.u.z));
            }
            ENDCG
        }
    }
}

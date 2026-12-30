Shader "Scorched/Part"
{
    Properties { _MainTex ("", 2D) = "white" {} }
    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" "IgnoreProjector"="True" } ZWrite Off Cull Off Blend One OneMinusSrcAlpha
        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 4.0
            #include "UnityCG.cginc"
            #include "Fow.cginc"
            sampler2D _MainTex; UNITY_DECLARE_DEPTH_TEXTURE(_CameraDepthTexture);
            struct ad { float4 v : POSITION; float4 c : COLOR; float3 u : TEXCOORD0; };
            struct v2f { float4 p : SV_POSITION; float4 c : COLOR; float3 u : TEXCOORD0; float3 w : TEXCOORD1; float4 s : TEXCOORD2; };
            v2f vert(ad v) { v2f o; v.v.xyz = Lift(v.v.xyz); o.p = UnityWorldToClipPos(v.v.xyz); o.c = v.c; o.u = v.u; o.w = v.v.xyz; o.s = ComputeScreenPos(o.p); o.s.z = -UnityWorldToViewPos(v.v.xyz).z; return o; }
            float4 frag(v2f i) : SV_Target
            {
                float4 s = tex2D(_MainTex, i.u.xy); float d = LinearEyeDepth(SAMPLE_DEPTH_TEXTURE_PROJ(_CameraDepthTexture, UNITY_PROJ_COORD(i.s))); float a = s.a * i.c.a * saturate((d - i.s.z) / .7); clip(a - .003); float f = FowAt(float2(i.w.x, -i.w.z)); float3 c = i.c.rgb * s.rgb * lerp(.25, 1, f) * lerp(float3(1.12, 1, .84), 1, i.u.z); return float4(c * a, a * (1 - i.u.z));
            }
            ENDCG
        }
    }
}

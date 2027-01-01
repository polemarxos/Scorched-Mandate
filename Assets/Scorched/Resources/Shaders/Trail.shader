Shader "Scorched/Trail"
{
    // the smoke behind a missile: one closed band that turns towards the camera, widens and falls apart
    SubShader
    {
        Tags { "Queue"="Transparent-5" "RenderType"="Transparent" "IgnoreProjector"="True" } ZWrite Off Cull Off Blend One OneMinusSrcAlpha, Zero OneMinusSrcAlpha
        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 4.0
            #include "UnityCG.cginc"
            #include "Fow.cginc"
            sampler2D _Nz; UNITY_DECLARE_DEPTH_TEXTURE(_CameraDepthTexture);
            struct ad { float4 v : POSITION; float4 c : COLOR; float4 u : TEXCOORD0; }; // u: metres along, -1..1 across, age 0..1, width
            struct v2f { float4 p : SV_POSITION; float4 c : COLOR; float4 u : TEXCOORD0; float3 w : TEXCOORD1; float4 s : TEXCOORD2; };
            v2f vert(ad v) { v2f o; v.v.xyz = Lift(v.v.xyz); o.p = UnityWorldToClipPos(v.v.xyz); o.c = v.c; o.u = v.u; o.w = v.v.xyz; o.s = ComputeScreenPos(o.p); o.s.z = -UnityWorldToViewPos(v.v.xyz).z; return o; }
            float4 frag(v2f i) : SV_Target
            {
                float age = i.u.z, x = i.u.x, y = i.u.y; float2 q = float2(x * .19, y * .10 * i.u.w * 2.2 + x * .013 + i.c.a); float n = tex2D(_Nz, q + float2(0, age * .05)).g * .6 + tex2D(_Nz, q * 2.3 + age * .07).b * .4; n = saturate((n - .5) * 2.1 + .5);
                float edge = 1 - y * y; float a = smoothstep(0, .55, edge + (n - .5) * (1.1 + age * 1.6)) * smoothstep(1.02, .25, age) * smoothstep(age * .62, age * .62 + .28, n + .18);
                float d = LinearEyeDepth(SAMPLE_DEPTH_TEXTURE_PROJ(_CameraDepthTexture, UNITY_PROJ_COORD(i.s))); a *= i.c.a * saturate((d - i.s.z) / .6) * smoothstep(0, 3.5, x + (n - .5) * 3); clip(a - .003);
                a *= lerp(1, .55 + .9 * n, saturate(age * 2)); float n2 = tex2D(_Nz, q * 1.7 + float2(.03, .06)).g; float light = lerp(.38, 1.12, saturate(.52 + y * .42 + (n - n2) * 2.6 + (n - .5) * .6)) * lerp(1, .16, _Night); float f = FowAt(float2(i.w.x, -i.w.z)); return float4(i.c.rgb * light * lerp(.25, 1, f) * a, a);
            }
            ENDCG
        }
    }
}

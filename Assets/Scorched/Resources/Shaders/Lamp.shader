Shader "Scorched/Lamp"
{
    // pools of light on the ground, added up in one picture seen from above. Alpha 1: round, alpha 0: the cone of a headlight
    SubShader
    {
        ZWrite Off ZTest Always Cull Off Blend One One
        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"
            struct ad { float4 v : POSITION; float4 c : COLOR; float2 uv : TEXCOORD0; }; struct v2f { float4 p : SV_POSITION; float4 c : COLOR; float2 uv : TEXCOORD0; };
            v2f vert(ad v) { v2f o; o.p = UnityObjectToClipPos(v.v); o.c = v.c; o.uv = v.uv; return o; }
            float4 frag(v2f i) : SV_Target
            {
                float2 q = i.uv * 2 - 1; float a = saturate(1 - length(q)); a = a * a * (3 - 2 * a); a *= lerp(a, 1, .35); float t = i.uv.y, w = .10 + t * .85; float b = smoothstep(1, .25, abs(q.x) / w) * smoothstep(0, .10, t) * pow(1 - t, 1.3) * 1.4; return float4(i.c.rgb * lerp(b, a, i.c.a), 1);
            }
            ENDCG
        }
    }
}

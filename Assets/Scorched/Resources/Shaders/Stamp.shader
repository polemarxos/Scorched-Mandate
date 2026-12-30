Shader "Scorched/Stamp"
{
    // drawn from above into one lasting picture of the map: red tracks, green burnt earth. uv.z: 0 chain tracks, 1 wheels, 2 burnt, 3 fades everything a little
    SubShader
    {
        ZWrite Off ZTest Always Cull Off
        CGINCLUDE
        #include "UnityCG.cginc"
        struct ad { float4 v : POSITION; float4 c : COLOR; float3 uv : TEXCOORD0; }; struct v2f { float4 p : SV_POSITION; float4 c : COLOR; float3 uv : TEXCOORD0; };
        v2f vert(ad v) { v2f o; o.p = UnityObjectToClipPos(v.v); o.c = v.c; o.uv = v.uv; return o; }
        float ns(float2 p) { float2 i = floor(p), f = frac(p); f = f * f * (3 - 2 * f); float4 h = frac(sin(float4(dot(i, float2(12.99, 78.23)), dot(i + float2(1, 0), float2(12.99, 78.23)), dot(i + float2(0, 1), float2(12.99, 78.23)), dot(i + 1, float2(12.99, 78.23)))) * 43758.5); return lerp(lerp(h.x, h.y, f.x), lerp(h.z, h.w, f.x), f.y); }
        float4 frag(v2f i) : SV_Target
        {
            float2 q = i.uv.xy * 2 - 1; if (i.uv.z < 1.5) { float x = abs(q.x), w = i.uv.z < .5 ? .21 : .10, a = smoothstep(w, w * .75, abs(x - .74)); float bar = i.uv.z < .5 ? .55 + .45 * smoothstep(-.2, .3, sin(q.y * 9.42)) : .8 + .2 * sin(q.y * 18.8 + x * 20); return float4(a * bar * i.c.a, 0, 0, 1); }
            float r = length(q) + (ns(q * 3 + i.c.r * 40) - .5) * .5 + (ns(q * 9 + i.c.r * 17) - .5) * .22; return float4(0, smoothstep(1, .25, r) * i.c.a, 0, 1);
        }
        float4 fade(v2f i) : SV_Target { return i.c; }
        ENDCG
        Pass { Blend OneMinusDstColor One CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            ENDCG }
        Pass { Blend Zero SrcColor CGPROGRAM
            #pragma vertex vert
            #pragma fragment fade
            ENDCG }
    }
}

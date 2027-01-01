Shader "Scorched/Post"
{
    Properties { _MainTex ("", 2D) = "black" {} }
    CGINCLUDE
    #include "UnityCG.cginc"
    #pragma target 3.0
    sampler2D_half _MainTex, _BloomTex; float4 _MainTex_TexelSize; float _Amount, _White, _Ao, _Exp, _Storm; float4 _StormC, _StormO; sampler2D _CloudT; float4 _Haze; sampler2D _AoTex; sampler2D_float _CameraDepthTexture; float4 _SunV, _Pr; // tan of half the view, sideways and up
    struct v2f { float4 pos : SV_POSITION; float2 uv : TEXCOORD0; };
    v2f vert(appdata_img v) { v2f o; o.pos = UnityObjectToClipPos(v.vertex); o.uv = v.texcoord; return o; }
    float3 S(float2 uv) { return min(tex2D(_MainTex, uv).rgb, 40); }
    float4 pre(v2f i) : SV_Target { float2 t = _MainTex_TexelSize.xy; float3 c = (S(i.uv + t * float2(-1, -1)) + S(i.uv + t * float2(1, -1)) + S(i.uv + t * float2(-1, 1)) + S(i.uv + t)) * .25; float b = max(c.r, max(c.g, c.b)); return float4(c * smoothstep(1.9, 3.8, b), 1); }
    float4 down(v2f i) : SV_Target { float2 t = _MainTex_TexelSize.xy; float3 c = S(i.uv) * 4 + S(i.uv + t * float2(-1, -1)) + S(i.uv + t * float2(1, -1)) + S(i.uv + t * float2(-1, 1)) + S(i.uv + t); return float4(c / 8, 1); }
    float4 up(v2f i) : SV_Target { float2 t = _MainTex_TexelSize.xy; float3 c = S(i.uv + float2(-2 * t.x, 0)) + S(i.uv + float2(2 * t.x, 0)) + S(i.uv + float2(0, 2 * t.y)) + S(i.uv + float2(0, -2 * t.y)) + 2 * (S(i.uv + t * float2(-1, 1)) + S(i.uv + t) + S(i.uv + t * float2(1, -1)) + S(i.uv + t * float2(-1, -1))); return float4(c / 12 * .85, 1); }
    // soft contact shadows from the depth of the picture
    float3 VP(float2 uv) { float d = LinearEyeDepth(SAMPLE_DEPTH_TEXTURE_LOD(_CameraDepthTexture, float4(uv, 0, 0))); return float3((uv * 2 - 1) * _Pr.xy * d, d); }
    float4 occl(v2f i) : SV_Target
    {
        float2 t = _Pr.zw; float3 p = VP(i.uv), a = VP(i.uv + float2(t.x, 0)) - p, b = p - VP(i.uv - float2(t.x, 0)), c = VP(i.uv + float2(0, t.y)) - p, d = p - VP(i.uv - float2(0, t.y)); float3 n = normalize(cross(abs(a.z) < abs(b.z) ? a : b, abs(c.z) < abs(d.z) ? c : d)); if (n.z > 0) n = -n;
        float2 pt = floor(fmod(i.pos.xy, 4)); float r = (fmod(pt.x * 2 + pt.y * 3, 4) * 4 + fmod(pt.x + pt.y * 2, 4)) / 16 * 6.2832, o = 0, w = 0; float2 px = 1 / (_Pr.xy * 2 * p.z);
        for (int k = 0; k < 14; k++) { float f = (k + .5) / 14, an = r + k * 2.39996, R = lerp(.18, 1.9, f * f); float2 q = i.uv + float2(cos(an), sin(an)) * R * px; float3 v = VP(q) - p; float l = length(v) + 1e-4, g = 1 + R * .25; o += saturate(dot(v / l, n) - .06) * saturate(1.6 - l / (R * 1.25 + .25)) * g; w += g; }
        // small things throw small shadows that the map of shadows is too coarse for: a short walk through the depth towards the sun
        float sh = 0; float3 L = _SunV.xyz; float j0 = frac(dot(pt, float2(.53, .31)) + .13); for (int s = 0; s < 12; s++) { float f = (s + .35 + j0) / 12; float3 v = p + L * (f * f * .95 + .025) + n * .012; float2 q = v.xy / (_Pr.xy * v.z) * .5 + .5; float d = LinearEyeDepth(SAMPLE_DEPTH_TEXTURE_LOD(_CameraDepthTexture, float4(q, 0, 0))), g = v.z - d; if (g > .012 && g < .32) sh = max(sh, 1 - f * f * .75); }
        return float4(saturate(1 - o / w * 2.3), p.z, 1 - sh * saturate(dot(n, L) * 4) * _SunV.w, 1);
    }
    float4 soft(v2f i) : SV_Target { float2 t = _MainTex_TexelSize.xy, c = tex2D(_MainTex, i.uv).rg; float s = 0, w = 0, h = 0; for (int y = -2; y <= 1; y++) for (int x = -2; x <= 1; x++) { float3 q = tex2D(_MainTex, i.uv + (float2(x, y) + .5) * t).rgb; float k = 1 / (.05 + abs(q.y - c.y)); s += q.x * k; h += q.z * k; w += k; } return float4(s / w, c.y, h / w, 1); }
    // ACES fit by Stephen Hill (the same curve the browser test used)
    // AgX (Troy Sobotka), the short fit by Benjamin Wrensch: bright colours fade to white like on film
    float3 agx(float3 v)
    {
        v = mul(float3x3(.842479062253094, .0784335999999992, .0792237451477643, .0423282422610123, .878468636469772, .0791661274605434, .0423756549057051, .0784336, .879142973793104), v); v = saturate((log2(max(v, 1e-10)) + 12.47393) / 16.5);
        float3 a = v * v, b = a * a; v = 15.5 * b * a - 40.14 * b * v + 31.96 * b - 6.868 * a * v + .4298 * a + .1191 * v - .00232;
        float g = dot(v, float3(.2126, .7152, .0722)); v = pow(max(v, 0), 1.42); g = dot(v, float3(.2126, .7152, .0722)); v = max(0, g + (v - g) * 1.20);
        v = mul(float3x3(1.19687900512017, -.0980208811401368, -.0990297440797205, -.0528968517574562, 1.15190312990417, -.0989611768448433, -.0529716355144438, -.0980434501171241, 1.15107367264116), v); return pow(saturate(v), 2.2);
    }
    float3 aces(float3 v) { v = mul(float3x3(.59719, .35458, .04823, .07600, .90834, .01566, .02840, .13383, .83777), v); float3 a = v * (v + .0245786) - .000090537, b = v * (.983729 * v + .4329510) + .238081; return saturate(mul(float3x3(1.60475, -.53108, -.07367, -.10208, 1.10813, -.00605, -.00327, -.07276, 1.07602), a / b)); }
    float4 fin(v2f i) : SV_Target
    {
        float2 t = _MainTex_TexelSize.xy; float4 c0 = tex2D(_MainTex, i.uv); float3 c = c0.rgb, b = (min(tex2D(_MainTex, i.uv + float2(t.x, 0)).rgb, 8) + min(tex2D(_MainTex, i.uv - float2(t.x, 0)).rgb, 8) + min(tex2D(_MainTex, i.uv + float2(0, t.y)).rgb, 8) + min(tex2D(_MainTex, i.uv - float2(0, t.y)).rgb, 8)) * .25;
        c = max(0, c + clamp(c - b, -.12, .12) * .32 * _Ao); float4 ax = tex2D(_AoTex, i.uv); float a = lerp(1, ax.r, _Ao), cs = lerp(1, ax.b, _Ao); float br = max(c.r, max(c.g, c.b)); float vis = saturate(c0.a); /* how much of the ground still shows through the smoke */ a = lerp(1, lerp(a, 1, smoothstep(1, 2.5, br)), vis); cs = lerp(1, cs, vis); c *= lerp(float3(.93, .97, 1.05) * a, 1, a); c *= lerp(float3(.46, .52, .62), 1, lerp(cs, 1, smoothstep(1.2, 2.5, br)));
        c += tex2D(_BloomTex, i.uv).rgb * _Amount; float dz = LinearEyeDepth(SAMPLE_DEPTH_TEXTURE(_CameraDepthTexture, i.uv)), lum = dot(c, float3(.3, .59, .11)); c = lerp(c, _Haze.rgb, saturate((dz - _Haze.w) * .0052) * .3 * saturate(lum * 5) * _Ao); // dust in the air, further away
        if (_Storm > .001) { float2 u = i.uv * float2(1.5, .85) + _StormO.xy; float n = tex2Dlod(_CloudT, float4(u * .55 + _StormO.zw * float2(.20, .03), 0, 1)).r * .6 + tex2Dlod(_CloudT, float4(u * 1.35 + _StormO.zw * float2(.46, -.05), 0, 1)).g * .4, k = tex2Dlod(_CloudT, float4(u * float2(1.1, 5) + _StormO.zw * float2(1.5, .1), 0, 0)).b; float am = _Storm * saturate(.30 + (n - .40) * 1.9 + (k - .5) * .5); c = lerp(c, _StormC.rgb * (.75 + .5 * n), saturate(am) * .52); }
        c = agx(c * 1.16 * _Exp); float g = dot(c, float3(.3, .59, .11)); float2 q = i.uv - .5; c *= 1 - .18 * smoothstep(.35, .8, length(q)); c += (frac(sin(dot(i.pos.xy, float2(12.9898, 78.233))) * 43758.5) - .5) * .10 * g * (1 - g); c = lerp(c, float3(1, .93, .8), saturate(_White)); return float4(c, 1);
    }
    ENDCG
    SubShader
    {
        Cull Off ZWrite Off ZTest Always
        Pass { CGPROGRAM
            #pragma vertex vert
            #pragma fragment pre
            ENDCG }
        Pass { CGPROGRAM
            #pragma vertex vert
            #pragma fragment down
            ENDCG }
        Pass { Blend One One CGPROGRAM
            #pragma vertex vert
            #pragma fragment up
            ENDCG }
        Pass { CGPROGRAM
            #pragma vertex vert
            #pragma fragment fin
            ENDCG }
        Pass { CGPROGRAM
            #pragma vertex vert
            #pragma fragment occl
            ENDCG }
        Pass { CGPROGRAM
            #pragma vertex vert
            #pragma fragment soft
            ENDCG }
    }
}

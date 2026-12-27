Shader "Scorched/Ground"
{
    Properties { _A ("", 2D) = "gray" {} _AN ("", 2D) = "bump" {} _B ("", 2D) = "gray" {} _BN ("", 2D) = "bump" {} _R ("", 2D) = "gray" {} _RN ("", 2D) = "bump" {} _C ("", 2D) = "gray" {} _CN ("", 2D) = "bump" {} _Map ("road concrete patch water", 2D) = "black" {} _Nz ("", 2D) = "gray" {} _Tint ("", Color) = (1,1,1,1) _Tint2 ("", Color) = (1,1,1,1) _Water ("", Color) = (.05,.12,.12,1) }
    SubShader
    {
        Tags { "RenderType"="Opaque" "Queue"="Geometry" }
        CGPROGRAM
        #pragma surface surf Standard fullforwardshadows vertex:vert finalcolor:fin
        #pragma target 4.0
        #include "Fow.cginc"
        sampler2D _A, _AN, _B, _BN, _R, _RN, _C, _CN, _Map, _Nz; float4 _Tint, _Tint2, _Water;
        struct Input { float3 worldPos; };
        void vert(inout appdata_full v) { v.tangent = float4(1, 0, 0, -1); }
        float3 N(sampler2D t, float2 u, float k) { return UnpackScaleNormal(tex2D(t, u), k); }
        void surf(Input i, inout SurfaceOutputStandard o)
        {
            float2 w = float2(i.worldPos.x, -i.worldPos.z), p = i.worldPos.xz; float4 m = tex2D(_Map, w / _MapN.x); float3 z1 = tex2D(_Nz, p * .021).rgb, z2 = tex2D(_Nz, p * .09).rgb, z3 = tex2D(_Nz, p * .006 + .4).rgb;
            // the same picture at two sizes hides that it repeats
            float mix1 = smoothstep(.35, .65, z1.g); float3 a = lerp(tex2D(_A, p * .085).rgb, tex2D(_A, p.yx * .037 + .3).rgb, mix1 * .75); float3 na = lerp(N(_AN, p * .085, 1.1), N(_AN, p.yx * .037 + .3, 1.2), mix1 * .75);
            float3 b = tex2D(_B, p * .1).rgb; float3 nb = N(_BN, p * .1, 1.2); float hb = dot(b, .333); float pb = saturate(smoothstep(.5, .62, z3.r * .55 + z1.r * .45 + (hb - .3) * .25) + m.b * 1.3 * smoothstep(.2, .6, z2.g + m.b * .4));
            float3 c = lerp(a * _Tint.rgb, b * _Tint2.rgb, pb), n = lerp(na, nb, pb); float rd = smoothstep(.3, .62, m.r + (z2.r - .5) * .5); float3 r = tex2D(_R, p * .12).rgb; c = lerp(c, r * .95, rd * .85); n = lerp(n, N(_RN, p * .12, 1), rd * .85);
            float co = smoothstep(.34, .58, m.g + (z2.g - .5) * .45); float3 k = tex2D(_C, p * .11).rgb; c = lerp(c, k * .82, co * .88); n = lerp(n, N(_CN, p * .11, .8), co); c *= .62 + .42 * z3.g; float sm = lerp(.08, .16, co);
            float bank = smoothstep(.08, .4, m.a), wa = smoothstep(.46, .56, m.a); c *= lerp(1, .5, bank); sm = lerp(sm, .45, bank);
            if (wa > 0) { float t = _MapN.w; float3 w1 = N(_AN, p * .05 + float2(t * .013, t * .02), .5), w2 = N(_AN, p.yx * .083 + float2(-t * .02, t * .011), .5); float foam = smoothstep(.6, .47, m.a) * smoothstep(.45, .62, z2.r + .12 * sin(t * 1.3 + z1.r * 20)); c = lerp(c, lerp(_Water.rgb, .6, foam * .7), wa); n = lerp(n, normalize(float3((w1.xy + w2.xy) * .5, 1)), wa); sm = lerp(sm, .93 - foam * .6, wa); }
            o.Albedo = c; o.Normal = normalize(n); o.Smoothness = sm; o.Metallic = 0;
        }
        void fin(Input i, SurfaceOutputStandard o, inout fixed4 c) { c.rgb *= FowAt(float2(i.worldPos.x, -i.worldPos.z)); }
        ENDCG
    }
    FallBack "Diffuse"
}

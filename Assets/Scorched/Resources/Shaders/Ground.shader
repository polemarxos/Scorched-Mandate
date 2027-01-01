Shader "Scorched/Ground"
{
    Properties { _A ("", 2D) = "gray" {} _AN ("", 2D) = "bump" {} _B ("", 2D) = "gray" {} _BN ("", 2D) = "bump" {} _R ("", 2D) = "gray" {} _RN ("", 2D) = "bump" {} _C ("", 2D) = "gray" {} _CN ("", 2D) = "bump" {} _As ("asphalt", 2D) = "gray" {} _AsN ("", 2D) = "bump" {} _St ("stones", 2D) = "gray" {} _StN ("", 2D) = "bump" {} _TintS ("", Color) = (.46,.36,.25,1) _Map ("road concrete patch water", 2D) = "black" {} _Map2 ("asphalt line ruts shore", 2D) = "black" {} _Trail ("tracks burnt", 2D) = "black" {} _Sea ("open sea", Float) = 0 _M ("seen from the air", 2D) = "gray" {} _MN ("", 2D) = "bump" {} _TintM ("", Color) = (1,1,1,1) _Nz ("", 2D) = "gray" {} _Tint ("", Color) = (1,1,1,1) _Tint2 ("", Color) = (1,1,1,1) _TintR ("", Color) = (1,1,1,1) _Water ("", Color) = (.05,.12,.12,1) }
    SubShader
    {
        Tags { "RenderType"="Opaque" "Queue"="Geometry" }
        CGPROGRAM
        #pragma surface surf Standard fullforwardshadows vertex:vert finalcolor:fin addshadow
        #pragma target 4.0
        #include "Fow.cginc"
        sampler2D _Map; float4 _TintS, _TintM, _Tint, _Tint2, _TintR, _Water; float _Sea;
        struct Input { float3 worldPos; };
        void vert(inout appdata_full v) { v.tangent = float4(1, 0, 0, -1); v.vertex.y += Hgt(float2(v.vertex.x, -v.vertex.z)); }
        // one sampler for all the ground pictures: there are more of them than sampler places
        #if defined(SHADER_TARGET_SURFACE_ANALYSIS)
        sampler2D _Map2, _Trail; sampler2D _Nz; sampler2D _A, _AN, _B, _BN, _R, _RN, _C, _CN, _M, _MN;
        #define _As _A
        #define _AsN _AN
        #define _St _B
        #define _StN _BN
        #define G2(t, u) tex2D(t, u)
        #define NZ(u) tex2D(_Nz, u)
        #define GL(t) tex2D(t, .5)
        #define NN(t, u, k) UnpackScaleNormal(tex2D(t, u), k)
        #else
        Texture2D _Map2, _Trail; Texture2D _Nz; SamplerState sampler_Nz; Texture2D _A, _AN, _B, _BN, _R, _RN, _C, _CN, _M, _MN, _As, _AsN, _St, _StN; SamplerState sampler_A;
        #define G2(t, u) t.Sample(sampler_A, u)
        #define NZ(u) _Nz.Sample(sampler_Nz, u)
        #define GL(t) t.SampleLevel(sampler_A, .5, 12)
        #define NN(t, u, k) UnpackScaleNormal(t.Sample(sampler_A, u), k)
        #endif
        void surf(Input i, inout SurfaceOutputStandard o)
        {
            float2 w = float2(i.worldPos.x, -i.worldPos.z), p = i.worldPos.xz; float4 m = tex2D(_Map, w / _MapN.x); float3 z1 = NZ(p * .021).rgb, z2 = NZ(p * .09).rgb, z3 = NZ(p * .006 + .4).rgb;
            // the same picture at two sizes hides that it repeats
            float mix1 = smoothstep(.35, .65, z1.g); float3 a = lerp(G2(_A, p * .085).rgb, G2(_A, p.yx * .037 + .3).rgb, mix1 * .75); float3 na = lerp(NN(_AN, p * .085, 1.1), NN(_AN, p.yx * .037 + .3, 1.2), mix1 * .75);
            // a photograph from the air for the large shapes, the close one only adds the grain
            float mm = smoothstep(.42, .58, z3.r * .6 + z2.b * .4); float asp = 0; float2 pr = float2(p.x * .8 - p.y * .6, p.x * .6 + p.y * .8); float3 ma = lerp(G2(_M, p * .034).rgb, G2(_M, pr * .023 + .37).rgb, mm), av = GL(_A).rgb; a = lerp(a * _Tint.rgb, ma * _TintM.rgb * lerp(1.08, .74, smoothstep(.12, .5, ma.g)) * lerp(1, clamp(a / max(av, .02), .25, 2.6), .88), .78); na = normalize(float3(na.xy * 1.35 + lerp(NN(_MN, p * .034, 1.25).xy, NN(_MN, pr * .023 + .37, 1.25).xy, mm), 1));
            float3 b = G2(_B, p * .1).rgb; float3 nb = NN(_BN, p * .1, .5); float hb = dot(b, .333); float pb = saturate(smoothstep(.5, .62, z3.r * .55 + z1.r * .45 + (hb - .3) * .25) + m.b * 1.3 * smoothstep(.2, .6, z2.g + m.b * .4));
            float3 c = lerp(a, b * _Tint2.rgb, pb * .7), n = lerp(na, nb, pb * .7); float rd = smoothstep(.3, .62, m.r + (z2.r - .5) * .5); float3 r = G2(_R, p * .12).rgb; c = lerp(c, r * _TintR.rgb, rd * .85); n = lerp(n, NN(_RN, p * .12, 1), rd * .85);
            float2 wob = (z2.rg - .5) * 1.5 + (NZ(p * .31).gb - .5) * .7; float4 m2 = G2(_Map2, w / _MapN.x) * step(0, w.x) * step(0, w.y) * step(w.x, _MapN.x) * step(w.y, _MapN.x); float roadIn = m2.r; m2.r = G2(_Map2, (w + wob) / _MapN.x).r * step(0, w.x) * step(0, w.y) * step(w.x, _MapN.x) * step(w.y, _MapN.x); float4 tl = G2(_Trail, w / _MapN.x) * step(0, w.x) * step(0, w.y) * step(w.x, _MapN.x) * step(w.y, _MapN.x);
            // stones: whole fields of them, and the shoulders of the roads
            float3 sto = G2(_St, pr * .27).rgb; float hs = dot(sto, .333), ao = 1; { float rim = smoothstep(.01, .15, m2.r) * smoothstep(.72, .5, m2.r), f = z1.b * .55 + z3.g * .25 + z2.g * .35 + rim * .24 + m.b * .10 - (rd + m.g) * .12, q = smoothstep(-.07, .07, f - .60 - (.27 - hs) * .55); float3 sc = sto / float3(.306, .229, .153) * _TintS.rgb; c = lerp(c, lerp(sc, c * hs / .23, .35), q * .92); n = lerp(n, normalize(float3(NN(_StN, pr * .27, 1.5).xy, 1)), q); ao = lerp(ao, lerp(.35, 1, smoothstep(.02, .20, hs)), q * .6); }
            // asphalt: crumbling edges, sand that has blown over it in tongues, a worn line; dirt roads show two ruts
            c *= 1 - m2.b * .34; { float3 at = G2(_As, p * .21).rgb; float al = dot(at, .333) / .11, gr = dot(a, .333) / max(dot(av, .333), .02); float as = smoothstep(.46, .535, m2.r + (z2.g - .5) * .20 + (hs - .22) * .22 + (z1.b - .5) * .10); float3 ac = at * lerp(.72, 1.35, z2.b * .6 + z1.r * .4) * float3(1.02, 1, .97); float pt = smoothstep(.35, .7, m2.g) * smoothstep(.70, .48, z2.r * .6 + al * .22); ac = lerp(ac, float3(.50, .48, .42) * (.55 + .4 * al), pt * .88);
                float dr = smoothstep(.0, .13, z2.r * .55 + z1.g * .45 + (gr - 1) * .07 - (_Theme > 1.5 ? .44 : _Theme > .5 ? .62 : .54) + (1 - smoothstep(.5, .8, m2.r)) * .06); ac = lerp(ac, ac * .6 + c * .22, smoothstep(.35, .62, z2.r * .6 + z1.g * .4) * .6); as *= 1 - dr * .9; c = lerp(c, ac, as); n = normalize(lerp(n, NN(_AsN, p * .21, 1.1), as)); ao = lerp(ao, 1, as); asp = as; }
            float co = smoothstep(.34, .58, m.g + (z2.g - .5) * .45); float3 k = G2(_C, p * .11).rgb; c = lerp(c, k * .82, co * .88); n = lerp(n, NN(_CN, p * .11, .8), co); c *= .82 + .34 * z3.g; float sm = lerp(lerp(.07, .24, asp), .16, co);
            float bank = smoothstep(.08, .4, m.a), wa = smoothstep(.46, .56, m.a); c *= lerp(1, .5, bank); sm = lerp(sm, .45, bank);
            { // what the battle leaves: tracks and burnt earth
                float tr = tl.r * (1 - co * .55), bu = tl.g; c = lerp(c, c * (_Theme > 1.5 ? float3(.42, .41, .43) : float3(.40, .35, .30)), saturate(tr * 1.25) * .9); { float2 e = float2(.12, 0) / _MapN.x; float2 gt = float2(G2(_Trail, w / _MapN.x - e.xy).r - G2(_Trail, w / _MapN.x + e.xy).r, G2(_Trail, w / _MapN.x + e.yx).r - G2(_Trail, w / _MapN.x - e.yx).r); n.xy -= gt * .55 * (1 - co) * n.z; } c = lerp(c, float3(.030, .026, .022) * (.6 + z2.g), saturate(bu * 1.4) * .95); sm = lerp(sm, .05, bu); }
            if (wa > 0) { float t = _MapN.w, sh = m2.a * 16, far = smoothstep(0, .55, m2.a); float3 w1 = NN(_AN, p * .05 + float2(t * .013, t * .02), .5), w2 = NN(_AN, p.yx * .083 + float2(-t * .02, t * .011), .5); float foam = smoothstep(.6, .47, m.a) * smoothstep(.45, .62, z2.r + .12 * sin(t * 1.3 + z1.r * 20)); c = lerp(c, lerp(lerp(c * float3(.9, 1.1, 1) + _Water.rgb * .7, _Water.rgb, smoothstep(.5, .86, m.a)), .55, foam * .6), wa); // light green over the sand near the beach, dark further out
                float3 wc = lerp(c * float3(.62, .95, .86) * .75 + float3(.012, .075, .068), _Water.rgb, far); wc = lerp(wc, _Water.rgb * float3(.75, .85, 1), smoothstep(.6, 1, m2.a) * _Sea); c = lerp(c, wc, wa * lerp(.55, .9, _Sea)); { float3 mudw = lerp(float3(.105, .100, .058), float3(.026, .040, .034), smoothstep(.5, .95, m.a)) * (_Theme > 1.5 ? float3(.8, 1, 1.35) : 1) * (.8 + .5 * z1.b); c = lerp(c, lerp(c, mudw, .82), wa * (1 - _Sea)); } // a river carries mud, it is not a pool
                // rollers come in, break and wash up the sand
                float rag = (z1.r - .5) * 9 + (z2.g - .5) * 3.2, ph = sh * 1.05 + t * .85 + rag, cr = sin(ph), roll = smoothstep(.72, 1, cr) * smoothstep(.62, .06, m2.a) * smoothstep(.36, .56, z2.r + .06 * sin(t * .7 + p.x * .1)); float wash = smoothstep(1.5 + 1.1 * sin(t * .85 + rag * .6), .1, sh) * smoothstep(.38, .55, z2.b + .1 * sin(t * 1.7 + p.y)); float cap = smoothstep(.74, .84, NZ(p * .09 + float2(t * .006, t * .003)).g * .6 + NZ(p * .23 - t * .008).r * .4) * far * .7; float lace = smoothstep(.36, .60, NZ(p * .33 + t * .012).b * .6 + NZ(p * .71 - t * .02).r * .4); float fo = saturate((roll * .9 + wash) * lerp(.35, 1, lace) + cap * .5) * _Sea;
                c = lerp(c, float3(.72, .78, .78), fo * wa); float2 sw = float2(cos(ph), 0) * smoothstep(.7, .1, m2.a) * .10; n = lerp(n, normalize(float3((w1.xy + w2.xy) * 1.1 + sw * _Sea + (NN(_AN, p * .021 + float2(t * .009, -t * .006), .6).xy) * _Sea, 1)), wa); sm = lerp(sm, .94 - max(foam * (1 - _Sea), fo) * .65, wa); }
            // dunes and dips too shallow to matter for the wheels, but the light sees them
            { const float e = .012; float2 u = p * .011; float h = NZ(u).r, hx = NZ(u + float2(e, 0)).r, hz = NZ(u + float2(0, e)).r; float2 u2 = p * .05; float g = NZ(u2).g, gx = NZ(u2 + float2(.02, 0)).g, gz = NZ(u2 + float2(0, .02)).g; float k = 1 - wa; float dry = 1 - saturate(rd + co); float2 r2 = float2(h - hx, h - hz) * 3.4 + float2(g - gx, g - gz) * 1.5; if (_Theme < .5) { float rp = sin((p.x * .9 + p.y * .35 + z1.r * 9) * 4.2); r2 += float2(.9, .35) * cos((p.x * .9 + p.y * .35 + z1.r * 9) * 4.2) * .085 * smoothstep(.45, .6, z3.b) * dry * (1 - pb); } n.xy += r2 * k; c *= 1 + (h - .5) * .5 * k; }
            // the hills themselves
            { float s = 1.1, hx = Hgt(w + float2(s, 0)) - Hgt(w - float2(s, 0)), hz = Hgt(w + float2(0, s)) - Hgt(w - float2(0, s)); float2 g = float2(-hx, hz) / (2 * s); n.xy += g * 1.45 * n.z; float st = saturate(length(g) * 1.7); c *= 1 - st * .22; c *= 1 + clamp(Hgt(w) * .028, -.12, .14); }
            { float2 sl = n.xy / max(n.z, .05); float l = length(sl); n = float3(sl * (min(l, .62 + .25 * saturate(l - .62)) / max(l, 1e-4)), 1); } // no grain steeper than light can reach
            c = lerp(dot(c, float3(.3, .59, .11)), c, _Theme < .5 ? .84 : _Theme > 1.5 ? .62 : .84); o.Albedo = c; o.Normal = normalize(n); o.Smoothness = sm; o.Metallic = 0; o.Occlusion = lerp(1, ao, 1 - wa);
        }
        void fin(Input i, SurfaceOutputStandard o, inout fixed4 c) { float2 p = float2(i.worldPos.x, -i.worldPos.z); c.rgb = (c.rgb + o.Albedo * LitAt(p, 0)) * FowAt(p) * lerp(Clouds(p), 1, _Night * .7); c.rgb += CoverAt(p); }
        ENDCG
    }
    FallBack "Diffuse"
}

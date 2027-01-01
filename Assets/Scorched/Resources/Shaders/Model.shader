Shader "Scorched/Model"
{
    // every model has colours and a kind of material per corner; the photographed surface is laid on from the sides, in the space of the model
    Properties { _Nz ("noise", 2D) = "gray" {} _MatC ("", 2DArray) = "" {} _MatN ("", 2DArray) = "" {} _IA ("hit burn clip side", Vector) = (0,0,99,0) _IB ("movement", Vector) = (0,0,0,0) _Sk ("1 soldier, 2 wheels", Float) = 0 _BoneT ("", 2D) = "black" {} _BoneN ("", Vector) = (0,0,0,0) }
    SubShader
    {
        Tags { "RenderType"="Opaque" } LOD 200 Cull Off
        CGPROGRAM
        #pragma surface surf Standard fullforwardshadows addshadow vertex:vert finalcolor:fin
        #pragma multi_compile_instancing
        #pragma instancing_options assumeuniformscaling
        #pragma target 4.0
        #include "Fow.cginc"
        sampler2D _Nz; float4 _Pal[51];
        #if defined(SHADER_TARGET_SURFACE_ANALYSIS)
        #define SMP(t, uv, dx, dy) float4((uv).xyz, 1)
        #else
        Texture2DArray _MatC; SamplerState sampler_MatC; Texture2DArray _MatN; SamplerState sampler_MatN;
        #define SMP(t, uv, dx, dy) t.SampleGrad(sampler##t, uv, dx, dy)
        #endif
        UNITY_INSTANCING_BUFFER_START(P)
            UNITY_DEFINE_INSTANCED_PROP(float4, _IA)
            UNITY_DEFINE_INSTANCED_PROP(float4, _IB)
        UNITY_INSTANCING_BUFFER_END(P)
        struct ad { float4 vertex : POSITION; float3 normal : NORMAL; float4 tangent : TANGENT; float4 color : COLOR; float4 texcoord : TEXCOORD0; float4 texcoord1 : TEXCOORD1; float4 texcoord2 : TEXCOORD2; float4 texcoord3 : TEXCOORD3; UNITY_VERTEX_INPUT_INSTANCE_ID };
        struct Input { float3 worldPos; float3 op; float3 on; float4 col; float4 mx; float3 ty; float3 worldNormal; float side : VFACE; INTERNAL_DATA };
        float _Sk;
        #if !defined(SHADER_TARGET_SURFACE_ANALYSIS)
        Texture2D _BoneT; SamplerState sampler_BoneT; float4 _BoneN;
        // where the bones of this point are in one frame. The texture itself mixes two frames that follow each other
        void Skin(float4 b, float4 w, float fr, float3 p, float3 n, out float3 P, out float3 N)
        {
            float y = (fr + .5) * _BoneN.y; float4 a0 = 0, a1 = 0, a2 = 0;
            [loop] for (int i = 0; i < 4; i++) { if (w[i] < .004) break; float x = b[i] * 3 + .5; a0 += w[i] * _BoneT.SampleLevel(sampler_BoneT, float2(x * _BoneN.x, y), 0); a1 += w[i] * _BoneT.SampleLevel(sampler_BoneT, float2((x + 1) * _BoneN.x, y), 0); a2 += w[i] * _BoneT.SampleLevel(sampler_BoneT, float2((x + 2) * _BoneN.x, y), 0); }
            float4 q = float4(p, 1); P = float3(dot(a0, q), dot(a1, q), dot(a2, q)); N = float3(dot(a0.xyz, n), dot(a1.xyz, n), dot(a2.xyz, n));
        }
        float2 Turn(float2 v, float r) { float s, c; sincos(r, s, c); return float2(v.x * c + v.y * s, v.y * c - v.x * s); }
        // soldiers bend, wheels turn, tracks run and barrels slide back
        void Move(inout float3 p, inout float3 n, float4 a, float4 b, float4 d)
        {
            if (_Sk > 1.5)
            {
                if (a.x > 6.5) p.x += d.z; // the crane of the factory
                else if (a.x > 4.5) { float g = a.x > 5.5 ? d.y : d.x; p.xz = Turn(p.xz - a.yw, g) + a.yw; n.xz = Turn(n.xz, g); } // the dish on the headquarters, the fans
                else if (a.x > 3.5) { p.z += d.w; p.y -= d.w * b.y; }
                else if (a.x > .5)
                {
                    float s = a.y < 0 ? d.x : d.y, r = -s / max(.05, b.x); float2 t = 0; if (a.x > 2.5) { float f = frac(-s / b.w); r = f * b.z; t = f * b.xy; }
                    float3 q = (p - a.yzw) * float3(1, 1, -1), m = n * float3(1, 1, -1); q.yz = Turn(q.yz, r) + t; m.yz = Turn(m.yz, r); if (a.x > 1.5 && a.x < 2.5) { q.xz = Turn(q.xz, d.z); m.xz = Turn(m.xz, d.z); } p = q * float3(1, 1, -1) + a.yzw; n = m * float3(1, 1, -1);
                }
            }
            else if (_Sk > .5) { float3 P, N, P2, N2; Skin(a, b, d.y, p, n, P, N); if (d.z < .999) { Skin(a, b, d.x, p, n, P2, N2); P = lerp(P2, P, d.z); N = lerp(N2, N, d.z); } p = P; n = normalize(N + float3(0, 1e-5, 0)); }
        }
        #endif
        void vert(inout ad v, out Input o)
        {
            UNITY_INITIALIZE_OUTPUT(Input, o); o.op = v.vertex.xyz; o.on = v.normal; o.col = v.color; o.mx = v.texcoord; o.ty = float3(v.texcoord1.xy * float2(255, 1), 0);
            #if !defined(SHADER_TARGET_SURFACE_ANALYSIS)
            Move(v.vertex.xyz, v.normal, v.texcoord2, v.texcoord3, UNITY_ACCESS_INSTANCED_PROP(P, _IB));
            #endif
            v.tangent = float4(normalize(cross(v.normal, abs(v.normal.y) < .9 ? float3(0, 1, 0) : float3(1, 0, 0))), -1);
            if (o.ty.x > 10.5 && o.ty.x < 11.5) { float3 w = mul(unity_ObjectToWorld, float4(v.vertex.xyz, 1)).xyz; float g = .5 + .5 * sin(_MapN.w * .7 + w.x * .05 + w.z * .04); v.vertex.xyz += float3(sin(_MapN.w * 1.9 + w.x * .8 + w.y), sin(_MapN.w * 3.1 + w.z * 2.3) * .3, cos(_MapN.w * 1.6 + w.z * .7 + w.y)) * .014 * (.4 + g) * min(v.vertex.y, 5); }
            #if !defined(SHADER_TARGET_SURFACE_ANALYSIS)
            // a badly hit building sags piece by piece
            float dmg = saturate(UNITY_ACCESS_INSTANCED_PROP(P, _IA).z - 99); if (dmg > .4) { float2 ce = floor(v.vertex.xz * .55 + .3); float hh = frac(sin(dot(ce, float2(12.99, 78.23))) * 43758.5), hk = frac(hh * 17.3); v.vertex.y -= smoothstep(.4, 1, dmg) * hh * hh * min(max(0, v.vertex.y - .5) * .55, 2.4); v.vertex.xz += (float2(hh, hk) - .5) * smoothstep(.5, 1, dmg) * min(v.vertex.y, 3) * .16;
                if (dmg > .975) { float2 cr = floor(v.vertex.xz * 1.1 + .7); float hr = frac(sin(dot(cr, float2(39.3, 11.13))) * 43758.5); v.vertex.y *= lerp(.10, 1, hr * hr); } } // a ruin: only stumps of the walls stand
            // the land carries it. What flies high does not follow the hills
            float4x4 M = unity_ObjectToWorld; float3 wp = mul(M, float4(v.vertex.xyz, 1)).xyz; float hg = Hgt(float2(wp.x, -wp.z)) * saturate(1 - (M._m13 - 4) / 5); o.ty.z = hg; float3 up = mul(float3(0, hg, 0), (float3x3)M); v.vertex.xyz += up / float3(dot(M._m00_m10_m20, M._m00_m10_m20), dot(M._m01_m11_m21, M._m01_m11_m21), dot(M._m02_m12_m22, M._m02_m12_m22));
            #endif
        }
        void surf(Input i, inout SurfaceOutputStandard o)
        {
            float4 ia = UNITY_ACCESS_INSTANCED_PROP(P, _IA); float lamp = ia.x > 2 ? 1 : ia.x < -2 ? -1 : 0; ia.x -= lamp * 4; float3 w = i.worldPos; w.y -= i.ty.z; float dmg = saturate(ia.z - 99); clip(ia.z < 90 ? ia.z - w.y : 1);
            float flip = i.side < 0 && i.ty.x < 10.5 ? -1 : 1; float3 L = i.op, on = normalize(i.on) * flip, wT = WorldNormalVector(i, float3(1, 0, 0)), wB = WorldNormalVector(i, float3(0, 1, 0)), wN = WorldNormalVector(i, float3(0, 0, 1)), wn0 = normalize(wN) * flip; int ty = (int)(i.ty.x + .5); float edge = i.ty.y; bool rock = ty == 12, leaf = ty == 11;
            float3 an = abs(on), an1 = an / (an.x + an.y + an.z); float3 q = tex2D(_Nz, L.zy * .55).rgb * an1.x + tex2D(_Nz, L.xz * .55).rgb * an1.y + tex2D(_Nz, L.xy * .55).rgb * an1.z; float3 dLx = ddx(L), dLy = ddy(L), dWx = ddx(w), dWy = ddy(w); float stk = tex2D(_Nz, float2(L.x + L.z, L.y * .12) * .9).g; float3 q2 = tex2D(_Nz, L.xz * .13 + L.y * .09).rgb;
            float nt = floor(ia.w * .5 + .01), fire = ia.w - nt * 2, role = i.mx.w, em = i.mx.z; float3 c = GammaToLinearSpace(i.col.rgb); float rough = i.mx.x, metal = i.mx.y, ao = lerp(1, i.col.a, .95), burn = saturate(ia.y); float4 pal = 0; int part = role < .2 ? 0 : role < .375 ? 1 : role < .625 ? 2 : role < .8 ? 3 : 0;
            if (nt > .5 && part > 0) { pal = _Pal[(int)(nt - .5) * 3 + part - 1]; c = pal.rgb; }
            // camouflage in the two colours of the army and a darker one
            if ((ty == 0 || ty == 5) && part == 1 && nt > .5)
            {
                float st = pal.a; float3 B = _Pal[(int)(nt - .5) * 3 + 1].rgb; bool man = _Sk > .5 && _Sk < 1.5; float fs = man ? 6.5 : ty == 5 ? 2.6 : 1; if (man) st = max(st, 1); float2 u = (L.xz * .21 + L.y * float2(.13, .17)) * fs; if (st > 1.5 && st < 2.5) u = floor(u * 34) / 34; if (st > 2.5) u = u * float2(1.9, .5) + L.y * .1;
                float a = tex2Dlod(_Nz, float4(u, 0, 0)).r, b = tex2Dlod(_Nz, float4(u * 1.3 + .37, 0, 0)).g; float k = st > 1.5 && st < 2.5 ? .004 : .012; float m = st > .5 ? 1 : .25; c = lerp(c, B, smoothstep(.53 - k, .53 + k, a) * m); c = lerp(c, B * .55, smoothstep(.565 - k, .565 + k, b) * m); c = lerp(c, pal.rgb * 1.2 + .015, smoothstep(.40 + k, .40 - k, a) * m * .6); c *= ty == 0 ? .70 : .80; // paint in the field is darker than on a colour card
            }
            if (ty == 5 && _Sk > .5 && _Sk < 1.5) { float2 u = (L.xy * 1.7 + L.z * float2(1.1, .6)); float a = tex2Dlod(_Nz, float4(u, 0, 0)).r, b = tex2Dlod(_Nz, float4(u * 1.27 + .31, 0, 0)).g; c = lerp(c, c * float3(.50, .46, .36), smoothstep(.525, .55, a) * .85); c = lerp(c, c * float3(1.45, 1.35, 1.15), smoothstep(.45, .425, b) * .7); c *= float3(.92, .88, .80); } // printed cloth
            if (nt > .5) { float gy = dot(c, float3(.3, .59, .11)); c = lerp(gy, c, part == 3 ? .80 : .86); if (part == 3) { float chip = smoothstep(.55, .63, q.r * .6 + q.b * .4 + edge * .10); c = lerp(c * (.55 + .45 * q2.b + .12 * q.g), _Pal[(int)(nt - .5) * 3 + 1].rgb * .8, chip * .8); } }
            float3 tn = 0; float3 onn = on;
            if (rock)
            {
                float3 b = pow(abs(wn0), 5); b /= b.x + b.y + b.z; float3 p = w * .13, dx = dWx * .13, dy = dWy * .13;
                float3 t = SMP(_MatC, float3(p.zy, 8), dx.zy, dy.zy).rgb * b.x + SMP(_MatC, float3(p.xz, 8), dx.xz, dy.xz).rgb * b.y + SMP(_MatC, float3(p.xy, 8), dx.xy, dy.xy).rgb * b.z;
                float2 nx = SMP(_MatN, float3(p.zy, 8), dx.zy, dy.zy).rg * 2 - 1, ny = SMP(_MatN, float3(p.xz, 8), dx.xz, dy.xz).rg * 2 - 1, nz = SMP(_MatN, float3(p.xy, 8), dx.xy, dy.xy).rg * 2 - 1; tn = float3(0, nx.y, nx.x) * b.x + float3(ny.x, 0, ny.y) * b.y + float3(nz.x, nz.y, 0) * b.z;
                float3 tint = _Theme > 1.5 ? float3(.62, .68, .76) : _Theme > .5 ? float3(.78, .76, .68) : float3(1.18, .93, .66); c = c * 1.25 * tint * lerp(1, t * 2.5, .85); rough = .93; metal = 0;
                float moss = _Theme > .5 && _Theme < 1.5 ? smoothstep(.6, .9, wn0.y + (q2.r - .5) * .9) : 0; c = lerp(c, float3(.13, .16, .045) * (.6 + t.g), moss * .8); float sand = _Theme < .5 ? smoothstep(.75, .95, wn0.y + (q2.g - .5)) * .45 : 0; c = lerp(c, float3(.47, .36, .22), sand);
            }
            else if (leaf)
            { // leaves: no two plants the same green, dry tips, light through the edges
                float2 at = float2(unity_ObjectToWorld._m03, unity_ObjectToWorld._m23); float h1 = frac(sin(dot(at, float2(12.99, 78.23))) * 43758.5), h2 = frac(h1 * 17.31); float gy = dot(c, float3(.3, .59, .11)); c = lerp(gy, c, .74) * lerp(float3(1.02, .88, .66), float3(.90, .94, .72), h1) * lerp(.70, 1.08, h2); c = lerp(c, gy * float3(1.35, 1.02, .55), smoothstep(.55, .75, q.r * .5 + q2.g * .5) * .55); rough = .78; metal = 0; o.Emission = c * float3(1.1, 1.15, .45) * .10 * ao;
            }
            else if (ty != 10 && ty != 8)
            {
                float id = ty == 9 ? 0 : ty; float s = ty == 0 ? .5 : ty == 9 ? .3 : ty == 1 ? .4 : ty == 2 ? 1.4 : ty == 3 ? .3 : ty == 4 ? .55 : ty == 5 ? (_Sk > .5 && _Sk < 1.5 ? 2.6 : 1.1) : ty == 6 ? .32 : .6;
                float3 p = L * s, dx = dLx * s, dy = dLy * s; float2 u, ux, uy; float3 T, B; if (an.y >= an.x && an.y >= an.z) { u = p.xz; ux = dx.xz; uy = dy.xz; T = float3(1, 0, 0); B = float3(0, 0, 1); } else if (an.x >= an.z) { u = p.zy; ux = dx.zy; uy = dy.zy; T = float3(0, 0, 1); B = float3(0, 1, 0); } else { u = p.xy; ux = dx.xy; uy = dy.xy; T = float3(1, 0, 0); B = float3(0, 1, 0); }
                u += float2(.13, .27); float3 t = SMP(_MatC, float3(u, id), ux, uy).rgb * 2.5; float3 n = SMP(_MatN, float3(u, id), ux, uy).rgb; n.xy = n.xy * 2 - 1; tn = (T * n.x + B * n.y) * (ty == 9 ? .8 : 1); c *= lerp(1, t, ty == 5 ? .7 : ty == 6 ? .5 : 1); rough = saturate(lerp(rough, n.z, .55));
                float wear = saturate(edge * smoothstep(.36, .6, q.r) + smoothstep(.66, .74, q.b) * .35) * (ty == 0 || ty == 9 || ty == 1 ? 1 : 0) * (1 - em); c = lerp(c, max(c * 2.1, .16), wear * .8); rough = lerp(rough, .38, wear * .6); metal = lerp(metal, .7, wear * .35);
                if (edge > .5 && (ty == 3 || ty == 6 || ty == 7 || ty == 5)) c *= 1.18;
                // welded plates: thin dark seams, and bolts beside them, on the flat sides of vehicles
                if (ty == 0 && _Sk != 1) { float am = max(an.x, max(an.y, an.z)); float2 pu = (u - float2(.13, .27)) / s, cell = float2(1.15, .82); float row = floor(pu.y / cell.y); pu.x += frac(row * .37 + .11) * cell.x; float2 f = frac(pu / cell), e2 = min(f, 1 - f) * cell; float fw = max(fwidth(pu.x), fwidth(pu.y)), lw = max(.012, fw * 1.1), ln = smoothstep(lw, lw * .25, min(e2.x, e2.y)) * .012 / lw * saturate(1.6 - fw * 14), on2 = smoothstep(.86, .96, am); c *= 1 - ln * on2 * .62; rough = lerp(rough, .9, ln * on2); float2 bo = float2(frac(pu.x / .16) - .5, e2.y / .16 - .32) * .16; float b = smoothstep(.019, .012, length(bo)) * saturate(1.5 - fw * 60) * on2; c *= 1 + b * .35; tn += (T * bo.x + B * bo.y) * b * 26;
                    // what has gathered where no rain reaches, and oil around it
                    float cav = smoothstep(.75, .35, ao); c = lerp(c, c * float3(.62, .55, .46), cav * .7); rough = lerp(rough, rough * .72, smoothstep(.55, .7, q2.r * .6 + q.g * .4) * .6); }
                // dust and mud from below, dirt running down the walls
                float3 mud = _Theme > 1.5 ? float3(.3, .32, .35) : _Theme > .5 ? float3(.13, .10, .06) : float3(.40, .30, .18); float dirt = (ty == 5 ? .45 : 1) * (1 - smoothstep(0, 1.5, w.y + (q.g - .5) * 1.1)) * lerp(.66, .13, smoothstep(.5, .95, wn0.y)) + smoothstep(.45, .78, q2.g + q.b * .2) * wn0.y * (wn0.y > 0) * .22; c = lerp(c, mud, dirt * (1 - em)); rough = lerp(rough, .95, dirt); c *= lerp(1, .72, smoothstep(.46, .62, stk) * (1 - an.y) * (ty == 9 || ty == 3 || ty == 6 ? 1 : .4));
            }
            else if (ty == 8) { c = float3(.02, .035, .045); rough = .06; metal = .2; if (lamp > .5 && _Night > .01) { float h = frac(sin(dot(floor(L * float3(1.6, 1.1, 1.6) + .37), float3(12.99, 78.23, 37.7))) * 43758.5); o.Emission += float3(1.15, .72, .34) * _Night * step(.34, h) * (.5 + .7 * h) * (1 - burn); } }
            c *= lerp(1, ao, rock || leaf ? .55 : .6); { float gone = smoothstep(.86, 1, burn); float3 soot = lerp(float3(.014, .012, .011) * (.6 + q.r), lerp(float3(.085, .036, .016), float3(.13, .12, .11), smoothstep(.55, .62, q2.g)), gone * smoothstep(.5, .66, q.r * .5 + q2.r * .5) * .75); c = lerp(c, soot, burn * lerp(.7 + .3 * q.r, 1, gone)); }
            // damage: cracks first, then broken patches with bare, burnt insides
            if (dmg > .01) { float br = q2.r * .55 + q.b * .45, th = lerp(.80, .47, dmg), ho = smoothstep(th - .02, th + .02, br); if (dmg > .4 && L.y > .5) clip(dmg > .975 ? .475 + .10 * smoothstep(1.2, .5, L.y) - br : th + .055 - br); float rim = smoothstep(th - .07, th - .02, br) * (1 - ho); float cr = smoothstep(.022 * dmg, .004, abs(q.r - .5)) * smoothstep(.05, .3, dmg); float3 raw = float3(.055, .048, .042) * (.5 + q.g); c = lerp(c, raw, ho * .92); c = lerp(c, c * 1.5 + .03, rim * .5); c *= 1 - cr * .7; c = lerp(c, c * .45, dmg * smoothstep(.35, .7, q2.g)); rough = lerp(rough, .97, ho); metal *= 1 - ho; em *= 1 - ho; o.Emission += float3(1, .28, .05) * ho * smoothstep(.55, .9, dmg) * smoothstep(.6, .72, q.r) * (.5 + .5 * sin(_MapN.w * 5 + L.x * 2)) * 1.3; }
            // where the builders are right now: bare concrete, bricks without plaster
            if (ia.z < 90) { float raw = smoothstep(1.5, .5, ia.z - w.y + (q2.g - .5) * 1.4); float2 bk = float2(L.x + L.z, L.y) * float2(2.6, 5.2); bk.x += .5 * fmod(floor(bk.y), 2); float2 bf = abs(frac(bk) - .5); float joint = smoothstep(.40, .47, max(bf.x * 1.0, bf.y)); float3 brick = lerp(float3(.30, .125, .075) * (.7 + .6 * q.g), float3(.34, .32, .29), joint); c = lerp(c, lerp(brick, float3(.36, .35, .33) * (.7 + .5 * q.r), smoothstep(.4, .7, abs(wn0.y))), raw * (1 - em)); rough = lerp(rough, .95, raw); metal *= 1 - raw; em *= 1 - raw; }
            float up = wn0.y + (q.g - .5) * .5, sn = _MapN.z * smoothstep(.45, .8, up) * (nt < .5 ? 1 : .55 * smoothstep(.42, .6, q2.r + q.b * .15)) * (1 - burn) * (1 - em) * (leaf ? .5 : 1); c = lerp(c, .8, sn); rough = lerp(rough, .82, sn); metal *= 1 - sn;
            float glow = em * (1.05 + 2.2 * _Night) * (1 - burn) * (lamp < -.5 ? .02 : 1); o.Emission += GammaToLinearSpace(i.col.rgb) * glow + float3(1, .5, .25) * ia.x * .12 + float3(1, .25, .04) * burn * smoothstep(.62, .75, q.b) * (.5 + .5 * sin(_MapN.w * 7 + L.x * 3)) * fire * 2.6;
            // surface normal: bent in the space of the model, then into the frame that the light uses
            float3 wn = rock ? normalize(wn0 + tn * .9) : leaf ? wn0 : normalize(wn0 + UnityObjectToWorldDir(tn + float3(0, 1e-6, 0)) * length(tn) * .75 * (1 - sn));
            o.Normal = normalize(float3(dot(wn, wT), dot(wn, wB), dot(wn, wN)));
            o.Albedo = c; o.Smoothness = 1 - clamp(rough + burn * .4, .06, 1); o.Metallic = metal * (1 - burn); o.Occlusion = ao;
        }
        void fin(Input i, SurfaceOutputStandard o, inout fixed4 c) { float2 p = float2(i.worldPos.x, -i.worldPos.z); c.rgb = (c.rgb + (o.Albedo + .01) * LitAt(p, i.worldPos.y - i.ty.z)) * FowAt(p) * lerp(Clouds(p), 1, _Night * .7); }
        ENDCG
    }
}

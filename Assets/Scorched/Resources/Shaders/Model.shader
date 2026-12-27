Shader "Scorched/Model"
{
    Properties { _Nz ("noise", 2D) = "gray" {} _RockC ("", 2D) = "gray" {} _RockN ("", 2D) = "bump" {} _IA ("hit burn clip side", Vector) = (0,0,99,0) }
    SubShader
    {
        Tags { "RenderType"="Opaque" } LOD 200
        CGPROGRAM
        #pragma surface surf Standard fullforwardshadows addshadow vertex:vert finalcolor:fin
        #pragma multi_compile_instancing
        #pragma instancing_options assumeuniformscaling
        #pragma target 4.0
        #include "Fow.cginc"
        sampler2D _Nz, _RockC, _RockN; float4 _Pal[30];
        UNITY_INSTANCING_BUFFER_START(P)
            UNITY_DEFINE_INSTANCED_PROP(float4, _IA)
        UNITY_INSTANCING_BUFFER_END(P)
        struct Input { float3 worldPos; float3 op; float3 on; float4 col; float4 mx; float3 wn; };
        void vert(inout appdata_full v, out Input o) { UNITY_INITIALIZE_OUTPUT(Input, o); o.op = v.vertex.xyz; o.on = v.normal; o.col = v.color; o.mx = v.texcoord; o.wn = UnityObjectToWorldNormal(v.normal); }
        void surf(Input i, inout SurfaceOutputStandard o)
        {
            float4 ia = UNITY_ACCESS_INSTANCED_PROP(_IA, _IA); float3 w = i.worldPos; clip(ia.z < 90 ? ia.z - w.y : 1);
            float3 an = abs(i.on); an /= an.x + an.y + an.z + 1e-4; float3 L = i.op; float3 q = tex2D(_Nz, L.zy * .55).rgb * an.x + tex2D(_Nz, L.xz * .55).rgb * an.y + tex2D(_Nz, L.xy * .55).rgb * an.z; float3 q2 = tex2D(_Nz, L.xz * .13 + L.y * .09).rgb;
            float nt = floor(ia.w * .5 + .01), fire = ia.w - nt * 2, role = i.mx.w, em = i.mx.z; float3 c = GammaToLinearSpace(i.col.rgb);
            if (nt > .5 && role > .2 && role < .8) { int ix = (int)(nt - .5) * 3 + (role < .375 ? 0 : role < .625 ? 1 : 2); c = _Pal[ix].rgb; }
            float rock = step(.9, role); float rough = i.mx.x, metal = i.mx.y;
            if (rock > .5)
            {   // cliffs: a photographed rock from three sides
                float3 b = pow(abs(normalize(i.wn)), 4); b /= b.x + b.y + b.z; float3 p = w * .16; float3 t = tex2D(_RockC, p.zy).rgb * b.x + tex2D(_RockC, p.xz).rgb * b.y + tex2D(_RockC, p.xy).rgb * b.z; float3 t2 = tex2D(_RockC, p.zy * .31 + .3).rgb * b.x + tex2D(_RockC, p.xz * .31 + .3).rgb * b.y + tex2D(_RockC, p.xy * .31 + .3).rgb * b.z;
                float g = dot(t2, .333); c = lerp(t * 1.5, t2 * 1.6, .35) * lerp(float3(1.12, 1, .84), float3(.62, .66, .72), saturate(_MapN.z * .8)) * (.75 + g); rough = .94; metal = 0;
            }
            else
            {
                float gr = smoothstep(.42, .72, q.r * .6 + q2.g * .5); c *= lerp(1.18, .66, gr * (1 - em)); c = lerp(c, float3(.24, .188, .128) * (1 - .4 * _MapN.z), (1 - smoothstep(0, .9, w.y)) * .38 * (1 - em)); float sc = smoothstep(.62, .7, q.b) * (1 - metal) * (1 - em); c = lerp(c, c * 1.6 + .03, sc * .5);
            }
            float ao = lerp(1, i.col.a, .92); c *= lerp(1, ao, .55); float burn = saturate(ia.y); c = lerp(c, float3(.018, .015, .013), burn * (.72 + .28 * q.r));
            float sn = _MapN.z * smoothstep(.45, .8, i.wn.y + (q.g - .5) * .5) * (nt < .5 ? 1 : 0) * (1 - burn); c = lerp(c, .82, sn); rough = lerp(rough, .85, sn);
            float glow = em * 1.9 * (1 - burn); o.Emission = GammaToLinearSpace(i.col.rgb) * glow + float3(1, .5, .25) * ia.x * .12 + float3(1, .25, .04) * burn * smoothstep(.62, .75, q.b) * (.5 + .5 * sin(_MapN.w * 7 + L.x * 3)) * fire * 2.2; if (ia.z < 90) o.Emission += float3(1, .6, .15) * smoothstep(.22, 0, ia.z - w.y) * 2;
            o.Albedo = c; o.Smoothness = 1 - clamp(rough + (q.g - .5) * .35 + burn * .4, .12, 1); o.Metallic = metal * .7 * (1 - burn); o.Occlusion = ao;
        }
        void fin(Input i, SurfaceOutputStandard o, inout fixed4 c) { c.rgb *= FowAt(float2(i.worldPos.x, -i.worldPos.z)); }
        ENDCG
    }
}

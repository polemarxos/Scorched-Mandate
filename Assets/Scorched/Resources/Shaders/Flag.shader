Shader "Scorched/Flag"
{
    // cloth in the wind: the mesh is a flat grid, x from the pole outwards
    Properties { _MainTex ("", 2D) = "white" {} }
    SubShader
    {
        Tags { "RenderType"="Opaque" } Cull Off
        CGPROGRAM
        #pragma surface surf Standard fullforwardshadows addshadow vertex:vert finalcolor:fin
        #pragma target 4.0
        #include "Fow.cginc"
        sampler2D _MainTex; float _Ph; struct Input { float2 uv_MainTex; float3 worldPos; float fold; };
        float H(float2 u, float t) { return u.x * (.30 * sin(u.x * 7.5 - t * 6.2 + u.y * 1.3) + .13 * sin(u.x * 14 - t * 9.1 + u.y * 3.1) + .05 * sin(u.x * 23 + u.y * 9 - t * 13)); }
        void vert(inout appdata_full v, out Input o)
        {
            UNITY_INITIALIZE_OUTPUT(Input, o); float t = _MapN.w + _Ph; float2 u = v.texcoord.xy; float h = H(u, t), e = .02, hx = (H(u + float2(e, 0), t) - h) / e, hy = (H(u + float2(0, e), t) - h) / e;
            v.vertex.z += h; v.vertex.y -= u.x * u.x * .22 + .06 * sin(t * 2.3 + u.x * 4) * u.x; v.vertex.x *= .97; v.normal = normalize(float3(-hx * .33, -hy * .5, 1)); o.fold = hx; float4 wo = mul(unity_ObjectToWorld, float4(0, 0, 0, 1)); v.vertex.y += Hgt(float2(wo.x, -wo.z)) / max(.01, length(unity_ObjectToWorld._m01_m11_m21));
        }
        void surf(Input i, inout SurfaceOutputStandard o) { float3 c = tex2D(_MainTex, i.uv_MainTex).rgb; o.Albedo = c * (.86 - .10 * clamp(i.fold, -1.5, 1.5)); o.Smoothness = .18; o.Emission = c * (.30 - .10 * clamp(i.fold, -1.5, 1.5)); }
        void fin(Input i, SurfaceOutputStandard o, inout fixed4 c) { float2 p = float2(i.worldPos.x, -i.worldPos.z); c.rgb *= FowAt(p) * Clouds(p); }
        ENDCG
    }
}

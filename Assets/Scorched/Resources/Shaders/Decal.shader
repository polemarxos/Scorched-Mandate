Shader "Scorched/Decal"
{
    Properties { _MainTex ("", 2D) = "white" {} }
    SubShader
    {
        Tags { "Queue"="Geometry+10" "RenderType"="Transparent" } ZWrite Off Cull Off Blend SrcAlpha OneMinusSrcAlpha, Zero One Offset -2, -2
        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 4.0
            #include "UnityCG.cginc"
            #include "Fow.cginc"
            sampler2D _MainTex; struct ad { float4 v : POSITION; float4 c : COLOR; float3 u : TEXCOORD0; }; struct v2f { float4 p : SV_POSITION; float4 c : COLOR; float3 u : TEXCOORD0; float2 w : TEXCOORD1; };
            v2f vert(ad v) { v2f o; float3 w = Lift(v.v.xyz); w += normalize(_WorldSpaceCameraPos - w) * .22; o.p = UnityWorldToClipPos(w); o.c = v.c; o.u = v.u; o.w = float2(v.v.x, -v.v.z); return o; }
            float4 frag(v2f i) : SV_Target { float4 s = tex2D(_MainTex, i.u.xy); return float4(i.c.rgb * lerp(lerp(.1, 1, FowAt(i.w)), 1, i.u.z), s.a * i.c.a); }
            ENDCG
        }
    }
}

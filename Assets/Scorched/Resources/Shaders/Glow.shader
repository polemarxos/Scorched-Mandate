Shader "Scorched/Glow"
{
    // build previews and missile domes: see-through, brighter at the edge
    Properties { _Color ("", Color) = (.3,1,.3,.4) _Dome ("", Float) = 0 }
    SubShader
    {
        Tags { "Queue"="Transparent+5" "RenderType"="Transparent" } ZWrite Off Cull Back Blend SrcAlpha One, Zero One
        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 4.0
            #include "UnityCG.cginc"
            #include "Fow.cginc"
            float4 _Color; float _Dome, _GameT; struct v2f { float4 p : SV_POSITION; float3 n : TEXCOORD0; float3 w : TEXCOORD1; float3 o : TEXCOORD2; };
            v2f vert(appdata_base v) { v2f o; o.w = Lift(mul(unity_ObjectToWorld, v.vertex).xyz); o.p = UnityWorldToClipPos(o.w); o.n = UnityObjectToWorldNormal(v.normal); o.o = v.vertex.xyz; return o; }
            float4 frag(v2f i) : SV_Target { float3 V = normalize(_WorldSpaceCameraPos - i.w); float e = pow(1 - abs(dot(normalize(i.n), V)), 2.2); if (_Dome < .5) return float4(_Color.rgb, _Color.a * (.45 + e)); float a = atan2(i.o.z, i.o.x), g = smoothstep(.95, 1, sin(a * 24)) + smoothstep(.95, 1, sin(i.o.y * 30 - _GameT * 2)); return float4(_Color.rgb, (e * .6 + .06 + g * .13) * _Color.a); }
            ENDCG
        }
    }
}

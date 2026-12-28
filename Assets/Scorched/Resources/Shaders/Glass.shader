Shader "Scorched/Glass"
{
    // a panel of dark glass: the picture behind it, blurred, with round corners and a thin bright edge
    Properties { _MainTex ("", 2D) = "white" {} _Box ("size, radius", Vector) = (100,50,12,1) _Scr ("place on the screen", Vector) = (0,0,1,1) _Tint ("", Color) = (.012,.017,.022,.72) }
    SubShader
    {
        Tags { "Queue"="Overlay" } ZWrite Off ZTest Always Cull Off Blend SrcAlpha OneMinusSrcAlpha
        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"
            sampler2D _MainTex, _GlassT; float4 _Box, _Scr, _Tint; float _GlassOn; struct v2f { float4 p : SV_POSITION; float2 uv : TEXCOORD0; };
            v2f vert(appdata_img v) { v2f o; o.p = UnityObjectToClipPos(v.vertex); o.uv = v.texcoord; return o; }
            float4 frag(v2f i) : SV_Target
            {
                float2 q = (i.uv - .5) * _Box.xy; float r = _Box.z; float2 d2 = abs(q) - (_Box.xy * .5 - r); float d = length(max(d2, 0)) + min(max(d2.x, d2.y), 0) - r; float a = saturate(.5 - d * _Box.w); float2 s = _Scr.xy + i.uv * _Scr.zw;
                float3 g = tex2D(_GlassT, s).rgb; float3 c = lerp(_Tint.rgb * 1.4, lerp(g * float3(.92, .98, 1.05), _Tint.rgb, _Tint.a), _GlassOn); float up = saturate(i.uv.y); c += .010 * up * up; float edge = saturate(1.6 + d * _Box.w) * saturate(.5 - d * _Box.w); c = lerp(c, float3(.55, .62, .66), edge * lerp(.12, .38, up)); return float4(c, a * lerp(.95, 1, _GlassOn));
            }
            ENDCG
        }
    }
}

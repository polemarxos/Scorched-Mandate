// For DLSS and for a smaller inner picture: keeps the depth, works out how far every point has moved since the last picture, and makes the picture larger.
Shader "Scorched/Motion"
{
    Properties { _MainTex ("", 2D) = "black" {} }
    CGINCLUDE
    #include "UnityCG.cginc"
    #pragma target 3.0
    sampler2D _MainTex, _MvT, _OldT; float4 _MainTex_TexelSize; sampler2D_float _CameraDepthTexture, _KeepD; float4x4 _VPc, _VPp, _Cur, _Old; float4 _Eye, _Rt, _Up, _Fw, _Tan; // _Tan: half the view sideways and up, jitter of this picture
    struct v2f { float4 pos : SV_POSITION; float2 uv : TEXCOORD0; };
    v2f vert(appdata_img v) { v2f o; o.pos = UnityObjectToClipPos(v.vertex); o.uv = v.texcoord; return o; }
    struct b2f { float4 pos : SV_POSITION; float4 sp : TEXCOORD0; };
    float4x4 _Box; float4 _KeepD_TexelSize; // the box is placed by hand, so that it is the right way up in a texture with every graphics interface
    b2f vbox(appdata_base v) { b2f o; o.pos = mul(_VPc, mul(_Box, float4(v.vertex.xyz, 1))); o.sp = o.pos; o.pos.z = o.pos.w * .5;
        #if UNITY_UV_STARTS_AT_TOP
        o.pos.y = -o.pos.y;
        #endif
        return o; }
    float3 World(float2 uv) { float d = LinearEyeDepth(tex2Dlod(_KeepD, float4(uv, 0, 0)).r); float2 q = (uv * 2 - 1 + _Tan.zw) * _Tan.xy * d; return _Eye.xyz + _Rt.xyz * q.x + _Up.xyz * q.y + _Fw.xyz * d; }
    float2 Uv(float4x4 m, float3 p) { float4 c = mul(m, float4(p, 1)); return c.xy / max(c.w, 1e-4) * .5 + .5; }
    float4 keep(v2f i) : SV_Target { return tex2Dlod(_CameraDepthTexture, float4(i.uv, 0, 0)).r; }
    // the land: only the camera moves
    float4 land(v2f i) : SV_Target { float3 p = World(i.uv); return float4(Uv(_VPc, p) - Uv(_VPp, p), 0, 1); }
    // whatever stands inside the box of a unit moves with it
    float4 unit(b2f i) : SV_Target { float2 uv = i.sp.xy / i.sp.w * .5 + .5; float3 p = World(uv), l = mul(_Cur, float4(p, 1)).xyz; clip(.5 - max(abs(l.x), max(abs(l.y), abs(l.z)))); return float4(Uv(_VPc, p) - Uv(_VPp, mul(_Old, float4(l, 1)).xyz), 0, 1); }
    // sharper than plain stretching: Catmull-Rom with nine samples (Jimenez)
    float4 grow(v2f i) : SV_Target
    {
        float2 s = _MainTex_TexelSize.zw, t = _MainTex_TexelSize.xy, p = i.uv * s, c = floor(p - .5) + .5, f = p - c, w0 = f * (-.5 + f * (1 - .5 * f)), w1 = 1 + f * f * (-2.5 + 1.5 * f), w2 = f * (.5 + f * (2 - 1.5 * f)), w3 = f * f * (-.5 + .5 * f), w = w1 + w2, a = (c - 1) * t, b = (c + w2 / w) * t, d = (c + 2) * t;
        float3 r = tex2D(_MainTex, float2(b.x, a.y)).rgb * w.x * w0.y + tex2D(_MainTex, float2(a.x, b.y)).rgb * w0.x * w.y + tex2D(_MainTex, b).rgb * w.x * w.y + tex2D(_MainTex, float2(d.x, b.y)).rgb * w3.x * w.y + tex2D(_MainTex, float2(b.x, d.y)).rgb * w.x * w3.y; float k = w.x * w0.y + w0.x * w.y + w.x * w.y + w3.x * w.y + w.x * w3.y; return float4(max(0, r / k), 1);
    }
    // for the self-test: the last picture moved to where it should be now, against this one
    float4 diff(v2f i) : SV_Target { float2 u = i.uv - tex2D(_MvT, i.uv).xy; float3 a = tex2D(_MainTex, i.uv).rgb, b = tex2D(_OldT, u).rgb; float o = any(u < 0) || any(u > 1); return float4(o ? 0 : abs(a / (1 + a) - b / (1 + b)), 1); }
    ENDCG
    SubShader
    {
        Cull Off ZWrite Off ZTest Always
        Pass { CGPROGRAM
            #pragma vertex vert
            #pragma fragment keep
            ENDCG }
        Pass { CGPROGRAM
            #pragma vertex vert
            #pragma fragment land
            ENDCG }
        Pass { CGPROGRAM
            #pragma vertex vbox
            #pragma fragment unit
            ENDCG }
        Pass { CGPROGRAM
            #pragma vertex vert
            #pragma fragment grow
            ENDCG }
        Pass { CGPROGRAM
            #pragma vertex vert
            #pragma fragment diff
            ENDCG }
    }
}

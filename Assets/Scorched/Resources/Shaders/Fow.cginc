#ifndef FOW
#define FOW
sampler2D _FogT, _CloudT; float4 _MapN; float _Theme; // x size of the map, y fog on, z snow, w time. theme 0 desert 1 green 2 snow
// what the player can see here: 1 now, .4 seen before, dark = never
float FowAt(float2 p) { float2 u = p / _MapN.x; float a = tex2Dlod(_FogT, float4(u, 0, 0)).r; float2 e = smoothstep(-3, 4, p) * smoothstep(-3, 4, _MapN.x - p); return lerp(1, a * e.x * e.y, _MapN.y); }
// lamps, headlights and fires, seen from above. Weaker the higher something is
sampler2D _LitT; float _Night;
float3 LitAt(float2 p, float y) { return tex2Dlod(_LitT, float4(p / _MapN.x, 0, 0)).rgb * saturate(1.12 - y * .17) * step(0, p.x) * step(0, p.y) * step(p.x, _MapN.x) * step(p.y, _MapN.x); }
// slow shadows of clouds over everything
float Clouds(float2 p) { float2 w = _MapN.w * float2(.0021, .0013); float a = tex2Dlod(_CloudT, float4(p * .0062 + w, 0, 2)).r * .62 + tex2Dlod(_CloudT, float4(p * .015 - w * .6, 0, 2)).g * .38; return lerp(1, .68, smoothstep(.5, .66, a)); }
#endif

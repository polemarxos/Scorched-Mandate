#ifndef FOW
#define FOW
sampler2D _FogT; float4 _MapN; // x size of the map, y fog on, z snow, w time
// what the player can see here: 1 now, .4 seen before, dark = never
float FowAt(float2 p) { float2 u = p / _MapN.x; float a = tex2Dlod(_FogT, float4(u, 0, 0)).r; float2 e = smoothstep(-3, 4, p) * smoothstep(-3, 4, _MapN.x - p); return lerp(1, a * e.x * e.y, _MapN.y); }
#endif

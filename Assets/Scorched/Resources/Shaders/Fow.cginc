#ifndef FOW
#define FOW
// fog and lamps share one sampler: Direct3D 11 has only sixteen places
#if defined(SHADER_TARGET_SURFACE_ANALYSIS)
// this pass only looks at what the shader uses, and has room for fewer pictures
#define CLOD(t, u, l) float4((u).xyxy)
#define FLOD(t, u) float4((u).xyxy)
#else
Texture2D _FogT, _LitT, _CloudT; SamplerState sampler_FogT, sampler_CloudT;
#define CLOD(t, u, l) t.SampleLevel(sampler_CloudT, u, l)
#define FLOD(t, u) t.SampleLevel(sampler_FogT, u, 0)
#endif
 float4 _MapN; float _Theme; // x size of the map, y fog on, z snow, w time. theme 0 desert 1 green 2 snow
// what the player can see here: 1 now, .4 seen before, dark = never
float FowAt(float2 p) { float2 u = p / _MapN.x; float a = FLOD(_FogT, u).r; float2 e = smoothstep(-3, 4, p) * smoothstep(-3, 4, _MapN.x - p); return lerp(1, a * e.x * e.y, _MapN.y); }
// lamps, headlights and fires, seen from above. Weaker the higher something is
float _Night;
float3 LitAt(float2 p, float y) { return FLOD(_LitT, p / _MapN.x).rgb * saturate(1.12 - y * .17) * step(0, p.x) * step(0, p.y) * step(p.x, _MapN.x) * step(p.y, _MapN.x); }
// slow shadows of clouds over everything
float Clouds(float2 p) { float2 w = _MapN.w * float2(.0021, .0013); float a = CLOD(_CloudT, p * .0062 + w, 2).r * .62 + CLOD(_CloudT, p * .015 - w * .6, 2).g * .38; return lerp(1, .68, smoothstep(.5, .66, a)); }
#endif

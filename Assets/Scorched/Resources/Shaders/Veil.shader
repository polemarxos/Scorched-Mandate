Shader "Scorched/Veil"
{
    // drones, silent radars and stealth aircraft as their owner sees them. VeilZ has drawn their depth first, so that only the outer side shows through
    Properties { _Nz ("noise", 2D) = "gray" {} _MatC ("", 2DArray) = "" {} _MatN ("", 2DArray) = "" {} _IA ("hit burn clip side", Vector) = (0,0,99,0) _IB ("movement", Vector) = (0,0,0,0) _Sk ("1 soldier, 2 wheels", Float) = 0 _BoneT ("", 2D) = "black" {} _BoneN ("", Vector) = (0,0,0,0) }
    SubShader
    {
        Tags { "RenderType"="Transparent" "Queue"="Transparent-50" "IgnoreProjector"="True" } LOD 200 Cull Off ZWrite Off
        CGPROGRAM
        #pragma surface surf Standard alpha:fade noshadow vertex:vert finalcolor:fin
        #pragma multi_compile_instancing
        #pragma instancing_options assumeuniformscaling
        #pragma target 4.0
        #define VEIL
        #include "Fow.cginc"
        #include "Model.cginc"
        ENDCG
    }
}

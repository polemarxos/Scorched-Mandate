Shader "Scorched/Model"
{
    // every model has colours and a kind of material per corner; the photographed surface is laid on from the sides, in the space of the model
    Properties { _Nz ("noise", 2D) = "gray" {} _MatC ("", 2DArray) = "" {} _MatN ("", 2DArray) = "" {} _IA ("hit burn clip side", Vector) = (0,0,99,0) _IB ("movement", Vector) = (0,0,0,0) _Sk ("1 soldier, 2 wheels", Float) = 0 _BoneT ("", 2D) = "black" {} _BoneN ("", Vector) = (0,0,0,0) }
    SubShader
    {
        Tags { "RenderType"="Opaque" } LOD 200 Cull Off
        CGPROGRAM
        #pragma surface surf Standard fullforwardshadows addshadow vertex:vert finalcolor:fin
        #pragma multi_compile_instancing
        #pragma instancing_options assumeuniformscaling
        #pragma target 4.0
        #include "Fow.cginc"
        #include "Model.cginc"
        ENDCG
    }
}

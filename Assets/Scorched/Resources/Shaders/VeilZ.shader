Shader "Scorched/VeilZ"
{
    Properties { _Nz ("noise", 2D) = "gray" {} _MatC ("", 2DArray) = "" {} _MatN ("", 2DArray) = "" {} _IA ("hit burn clip side", Vector) = (0,0,99,0) _IB ("movement", Vector) = (0,0,0,0) _Sk ("1 soldier, 2 wheels", Float) = 0 _BoneT ("", 2D) = "black" {} _BoneN ("", Vector) = (0,0,0,0) }
    SubShader
    {
        Tags { "RenderType"="Transparent" "Queue"="Transparent-60" "IgnoreProjector"="True" } Cull Off ColorMask 0 ZWrite On Offset 1, 1
        Pass
        {
            CGPROGRAM
            #pragma vertex vz
            #pragma fragment fz
            #pragma multi_compile_instancing
            #pragma instancing_options assumeuniformscaling
            #pragma target 4.0
            #define DEPTH_ONLY
            #include "UnityCG.cginc"
            #include "Fow.cginc"
            #include "Model.cginc"
            float4 vz(ad v) : SV_POSITION { UNITY_SETUP_INSTANCE_ID(v); Input o; vert(v, o); return UnityObjectToClipPos(v.vertex.xyz); }
            float4 fz() : SV_Target { return 0; }
            ENDCG
        }
    }
}

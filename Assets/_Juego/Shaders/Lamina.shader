// Láminas transparentes: brillos, rayos de sol y manchas de sombra.
Shader "IntrepidBall/Lamina"
{
    Properties
    {
        _BaseMap("Forma", 2D) = "white" {}
        [HDR] _BaseColor("Color", Color) = (1,1,1,1)
        [Toggle] _Tapa("Oscurece en vez de iluminar", Float) = 0
        [Enum(UnityEngine.Rendering.BlendMode)] _Destino("Mezcla", Float) = 1
    }
    SubShader
    {
        Tags { "RenderType"="Transparent" "Queue"="Transparent" "RenderPipeline"="UniversalPipeline" }
        Pass
        {
            Tags { "LightMode"="UniversalForward" }
            Blend One [_Destino]
            ZWrite Off
            Cull Off
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Comun.hlsl"
            TEXTURE2D(_BaseMap); SAMPLER(sampler_BaseMap);
            CBUFFER_START(UnityPerMaterial)
                float4 _BaseMap_ST;
                half4 _BaseColor;
                half _Tapa, _Destino;
            CBUFFER_END
            struct Entrada { float4 p : POSITION; half4 c : COLOR; float2 uv : TEXCOORD0; };
            struct Paso { float4 clip : SV_POSITION; float2 uv : TEXCOORD0; half4 c : TEXCOORD1; };
            Paso Vert(Entrada e)
            {
                Paso o;
                o.clip = TransformObjectToHClip(e.p.xyz);
                o.uv = e.uv;
                o.c = half4(e.c.rgb * e.c.rgb, e.c.a) * _BaseColor;
                return o;
            }
            half4 Frag(Paso i) : SV_Target
            {
                half k = SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, i.uv).r * i.c.a;
                return half4(i.c.rgb * k * (1 - _Tapa), k);
            }
            ENDHLSL
        }
    }
}

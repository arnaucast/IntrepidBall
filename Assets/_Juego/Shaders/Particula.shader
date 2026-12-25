// Partículas de las estelas: dibujo por color. _Suma = 1 ilumina, 0 tapa.
Shader "IntrepidBall/Particula"
{
    Properties
    {
        _BaseMap("Dibujos", 2D) = "white" {}
        _Suma("Ilumina", Range(0,1)) = 0
        _Fuerza("Fuerza", Float) = 1
    }
    SubShader
    {
        Tags { "RenderType"="Transparent" "Queue"="Transparent" "RenderPipeline"="UniversalPipeline" }
        Pass
        {
            Tags { "LightMode"="UniversalForward" }
            Blend One OneMinusSrcAlpha
            ZWrite Off
            Cull Off
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Comun.hlsl"
            TEXTURE2D(_BaseMap); SAMPLER(sampler_BaseMap);
            CBUFFER_START(UnityPerMaterial)
                float4 _BaseMap_ST;
                half _Suma, _Fuerza;
            CBUFFER_END
            struct Entrada { float4 p : POSITION; half4 c : COLOR; float2 uv : TEXCOORD0; };
            struct Paso { float4 clip : SV_POSITION; float2 uv : TEXCOORD0; half4 c : TEXCOORD1; };
            Paso Vert(Entrada e) { Paso o; o.clip = TransformObjectToHClip(e.p.xyz); o.uv = e.uv; o.c = e.c; return o; }
            half4 Frag(Paso i) : SV_Target
            {
                half4 t = SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, i.uv);
                half a = t.a * i.c.a;
                return half4(t.rgb * i.c.rgb * a * _Fuerza, a * (1 - _Suma));
            }
            ENDHLSL
        }
    }
}

// Agua que corre: la textura avanza río abajo (uv.x va a lo largo del río, en metros)
// y encima pasan vetas de espuma alargadas, más rápidas, que marcan la corriente.
Shader "IntrepidBall/Agua"
{
    Properties
    {
        _BaseMap("Reflejos", 2D) = "black" {}
        _Fuerza("Fuerza de los reflejos", Range(0,1)) = .32
        _Corriente("Metros por segundo", Float) = 1.5
    }
    SubShader
    {
        Tags { "RenderType"="Transparent" "Queue"="Transparent-10" "RenderPipeline"="UniversalPipeline" }
        Pass
        {
            Tags { "LightMode"="UniversalForward" }
            Blend SrcAlpha OneMinusSrcAlpha
            ZWrite Off
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Comun.hlsl"
            TEXTURE2D(_BaseMap); SAMPLER(sampler_BaseMap);
            CBUFFER_START(UnityPerMaterial)
                float4 _BaseMap_ST;
                float _Corriente;
                half _Fuerza;
            CBUFFER_END
            struct Entrada { float4 p : POSITION; half4 c : COLOR; float2 uv : TEXCOORD0; };
            struct Paso { float4 clip : SV_POSITION; float3 mundo : TEXCOORD0; half4 c : TEXCOORD1; float4 pantalla : TEXCOORD2; float2 uv : TEXCOORD3; };
            Paso Vert(Entrada e)
            {
                Paso o;
                o.mundo = TransformObjectToWorld(e.p.xyz);
                o.clip = TransformWorldToHClip(o.mundo);
                o.c = half4(e.c.rgb * e.c.rgb, e.c.a);
                o.pantalla = ComputeScreenPos(o.clip);
                o.uv = e.uv;
                return o;
            }
            half4 Frag(Paso i) : SV_Target
            {
                float t = _Time.y * _Corriente;
                float2 onda = .12 * sin(i.uv.yx * 1.9 + _Time.y * float2(1.1, 1.7));
                half red = SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, (i.uv + onda - float2(t * .7, 0)) * float2(.15, .24)).r;
                half vetas = SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, (i.uv + onda * .5 - float2(t * 1.35, 0)) * float2(.05, .42) + .37).r;
                half r = red * .55 + vetas * .9;
                half s = SombraMapa(i.mundo) * .7 + .3;
                half3 c = i.c.rgb * (_IBCielo.rgb * .9 + _IBSol.rgb * .75 * s) + half3(.45, .8, .72) * r * _Fuerza * s;
                return half4(Tono(Atmosfera(c, i.mundo + float3(0, 2, 0), i.pantalla.xy / i.pantalla.w)), saturate(i.c.a + r * _Fuerza * .5));
            }
            ENDHLSL
        }
    }
}

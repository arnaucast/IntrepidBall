// Los modelos de Blender: textura de color (la transparencia dice cuánto brilla) y textura de relieve.
Shader "IntrepidBall/Modelo"
{
    Properties
    {
        [MainColor] _BaseColor("Color", Color) = (1,1,1,1)
        [MainTexture] _BaseMap("Color y brillo", 2D) = "white" {}
        [NoScaleOffset] _Relieve("Relieve", 2D) = "grey" {}
        _Sombra("Recibe la sombra dibujada", Range(0,1)) = 1
        _Viento("Viento y se aparta de la bola", Range(0,1)) = 0
        _Brillo("Fuerza de lo que brilla", Range(0,4)) = 1.6
        [Toggle(_DISOLVER)] _UsaDisolver("Se puede disolver", Float) = 0
        _Disolver("Disuelto", Range(0,1)) = 0
        [Enum(UnityEngine.Rendering.CullMode)] _Cull("Caras ocultas", Float) = 2
    }
    SubShader
    {
        Tags { "RenderType"="Opaque" "Queue"="Geometry" "RenderPipeline"="UniversalPipeline" }
        Pass
        {
            Tags { "LightMode"="UniversalForward" }
            Cull [_Cull]
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma shader_feature_local_fragment _DISOLVER
            #include "Comun.hlsl"
            TEXTURE2D(_BaseMap); SAMPLER(sampler_BaseMap);
            TEXTURE2D(_Relieve); SAMPLER(sampler_Relieve);
            CBUFFER_START(UnityPerMaterial)
                float4 _BaseMap_ST;
                half4 _BaseColor;
                half _Sombra, _Viento, _Brillo, _Disolver, _UsaDisolver, _Cull;
            CBUFFER_END

            struct Entrada { float4 p : POSITION; float3 n : NORMAL; half4 c : COLOR; float2 uv : TEXCOORD0; };
            struct Paso
            {
                float4 clip : SV_POSITION;
                float2 uv : TEXCOORD0; float3 mundo : TEXCOORD1; half3 color : TEXCOORD2;
                float3 n : TEXCOORD3; float4 pantalla : TEXCOORD4;
            };

            Paso Vert(Entrada e)
            {
                Paso o;
                float3 p = TransformObjectToWorld(e.p.xyz);
                half peso = e.c.a * _Viento;
                p.xz += peso * .07 * float2(sin(_Time.y * 1.7 + p.x * .6 + p.z * .5), cos(_Time.y * 1.3 + p.x * .4 - p.z * .7));
                float2 d = p.xz - _IBBola.xz;
                float l = max(length(d), .01);
                half f = saturate(1 - l / 1.15) * saturate(1.5 - abs(p.y - _IBBola.y)) * peso;
                p.xz += d / l * f * .5;
                p.y -= f * .25;
                o.clip = TransformWorldToHClip(p);
                o.mundo = p;
                o.uv = e.uv;
                o.color = e.c.rgb * e.c.rgb * _BaseColor.rgb;
                o.n = TransformObjectToWorldNormal(e.n);
                o.pantalla = ComputeScreenPos(o.clip);
                return o;
            }

            // El relieve se orienta con lo que cambian la posición y la textura entre píxeles: la malla no guarda tangentes.
            half3 ConRelieve(float3 n, float3 p, float2 uv)
            {
                half3 t = SAMPLE_TEXTURE2D(_Relieve, sampler_Relieve, uv).xyz * 2 - 1;
                float3 px = ddx(p), py = ddy(p); float2 ux = ddx(uv), uy = ddy(uv);
                float3 a = cross(py, n), b = cross(n, px);
                float s = sign(dot(px, a));
                float3 T = (a * ux.x + b * uy.x) * s, B = (a * ux.y + b * uy.y) * s;
                float k = rsqrt(max(max(dot(T, T), dot(B, B)), 1e-20));
                return normalize(T * k * t.x + B * k * t.y + n * max(t.z, .2));
            }

            half4 Frag(Paso i) : SV_Target
            {
                #ifdef _DISOLVER
                half grano = frac(sin(dot(floor(i.mundo.xz * 7), float2(12.98, 78.23))) * 437.5);
                clip(grano - _Disolver * 1.01 + .005);
                #endif
                half4 tex = SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, i.uv);
                half3 n = ConRelieve(normalize(i.n), i.mundo, i.uv);
                half sombra = lerp(1, SombraMapa(i.mundo), _Sombra);
                half3 luz = lerp(_IBSuelo.rgb, _IBCielo.rgb, n.y * .5 + .5) + _IBSol.rgb * saturate(dot(n, _IBSolDir.xyz)) * sombra;
                half3 base = tex.rgb * i.color;
                half3 c = Atmosfera(base * luz, i.mundo, i.pantalla.xy / i.pantalla.w) + tex.rgb * saturate(1 - tex.a) * _Brillo;
                return half4(Tono(c), 1);
            }
            ENDHLSL
        }
    }
}

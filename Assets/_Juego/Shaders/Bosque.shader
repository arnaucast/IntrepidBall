// Material único del escenario: color por vértice, sol, sombra dibujada, viento y niebla baja.
Shader "IntrepidBall/Bosque"
{
    Properties
    {
        [MainColor] _BaseColor("Color", Color) = (1,1,1,1)
        [MainTexture] _BaseMap("Textura", 2D) = "white" {}
        [Toggle] _Mundo("Textura según el mapa", Float) = 0
        _Sombra("Recibe la sombra dibujada", Range(0,1)) = 1
        _Viento("Viento y se aparta de la bola", Range(0,1)) = 0
        _Reflejo("Brillo del sol", Range(0,1)) = 0
        [HDR] _EmissionColor("Luz propia", Color) = (0,0,0,1)
        [Toggle(_DISOLVER)] _UsaDisolver("Se puede disolver", Float) = 0
        _Disolver("Disuelto", Range(0,1)) = 0
        _Vida("Vida: 0 = enfermo y sin color", Range(0,1)) = 1
        _Firme("Se ve entero: ni niebla ni oscuridad", Range(0,1)) = 0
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
            CBUFFER_START(UnityPerMaterial)
                float4 _BaseMap_ST;
                half4 _BaseColor, _EmissionColor;
                half _Mundo, _Sombra, _Viento, _Reflejo, _Disolver, _UsaDisolver, _Cull, _Vida, _Firme;
            CBUFFER_END

            struct Entrada { float4 p : POSITION; float3 n : NORMAL; half4 c : COLOR; float2 uv : TEXCOORD0; };
            struct Paso
            {
                float4 clip : SV_POSITION;
                float2 uv : TEXCOORD0; float3 mundo : TEXCOORD1; half3 color : TEXCOORD2;
                half3 n : TEXCOORD3; float4 pantalla : TEXCOORD4;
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
                o.uv = _Mundo > .5 ? p.xz * .24 : TRANSFORM_TEX(e.uv, _BaseMap);
                o.color = e.c.rgb * e.c.rgb * _BaseColor.rgb; // el color se guarda como raíz: menos escalones en lo oscuro
                o.n = TransformObjectToWorldNormal(e.n);
                o.pantalla = ComputeScreenPos(o.clip);
                return o;
            }

            half4 Frag(Paso i) : SV_Target
            {
                #ifdef _DISOLVER
                half grano = frac(sin(dot(floor(i.mundo.xz * 7), float2(12.98, 78.23))) * 437.5);
                clip(grano - _Disolver * 1.01 + .005);
                #endif
                half3 n = normalize(i.n);
                half sombra = lerp(1, SombraMapa(i.mundo), _Sombra);
                half3 luz = lerp(_IBSuelo.rgb, _IBCielo.rgb, n.y * .5 + .5) + _IBSol.rgb * saturate(dot(n, _IBSolDir.xyz)) * sombra;
                half3 tex = SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, i.uv).rgb;
                half3 base = (_Mundo > .5 ? tex.rrr : tex) * i.color;
                base = lerp((dot(base, half3(.3, .5, .2)) * .36 + half3(.043, .036, .057)) * .75, base, _Vida);
                half3 c = base * luz; // la textura del suelo es gris: un solo canal
                half3 h = normalize(_IBSolDir.xyz + normalize(_WorldSpaceCameraPos - i.mundo));
                c += _IBSol.rgb * pow(saturate(dot(n, h)), 60) * _Reflejo * sombra;
                c = lerp(Atmosfera(c, i.mundo, i.pantalla.xy / i.pantalla.w), c, _Firme) + _EmissionColor.rgb;
                return half4(Tono(c), 1);
            }
            ENDHLSL
        }
    }
}

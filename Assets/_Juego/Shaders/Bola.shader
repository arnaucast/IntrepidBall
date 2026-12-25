// Las bolas de la colección. Un solo material para todas: cada vértice trae su color, brillo, metal y luz propia.
// El reflejo es un cielo inventado (claro arriba, verde abajo y un sol): parece metal o cristal sin coste.
Shader "IntrepidBall/Bola"
{
    Properties { [MainColor] _BaseColor("Color", Color) = (1,1,1,1) _Estudio("En el menú: sin sombras ni niebla", Float) = 0 }
    SubShader
    {
        Tags { "RenderType"="Opaque" "Queue"="Geometry" "RenderPipeline"="UniversalPipeline" }
        Pass
        {
            Tags { "LightMode"="UniversalForward" }
            Cull Off
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Comun.hlsl"
            CBUFFER_START(UnityPerMaterial)
                half4 _BaseColor;
                half _Estudio;
            CBUFFER_END
            struct Entrada { float4 p : POSITION; float3 n : NORMAL; half4 c : COLOR; half3 m : TEXCOORD0; };
            struct Paso { float4 clip : SV_POSITION; float3 mundo : TEXCOORD0; half3 color : TEXCOORD1; half3 n : TEXCOORD2; float4 pantalla : TEXCOORD3; half3 m : TEXCOORD4; };
            Paso Vert(Entrada e)
            {
                Paso o;
                o.mundo = TransformObjectToWorld(e.p.xyz);
                o.clip = TransformWorldToHClip(o.mundo);
                o.color = e.c.rgb * e.c.rgb * _BaseColor.rgb;
                o.n = TransformObjectToWorldNormal(e.n);
                o.pantalla = ComputeScreenPos(o.clip);
                o.m = e.m;
                return o;
            }
            half4 Frag(Paso i, half cara : VFACE) : SV_Target
            {
                half3 n = normalize(i.n) * (cara > 0 ? 1 : -1);
                half3 v = normalize(_WorldSpaceCameraPos - i.mundo);
                half s = max(_Estudio, lerp(.6, 1, SombraMapa(i.mundo)));
                half3 luz = lerp(_IBSuelo.rgb, _IBCielo.rgb, n.y * .5 + .5) * 1.25 + _IBSol.rgb * saturate(dot(n, _IBSolDir.xyz) * .8 + .2) * s;
                luz = luz * 1.4 + .1;
                half3 r = reflect(-v, n);
                half3 cielo = lerp(half3(.05, .10, .07), half3(.55, .72, .80), smoothstep(-.35, .75, r.y)) + half3(1, .9, .7) * smoothstep(.12, 0, abs(r.y - .12)) * .25;
                half sol = pow(saturate(dot(r, _IBSolDir.xyz)), lerp(12, 90, i.m.x)) * s;
                half borde = pow(1 - saturate(dot(n, v)), 4);
                half3 c = i.color * luz * (1 - i.m.y * .75);
                c += lerp(half3(.04, .04, .04) + borde * .3, i.color * 1.5, i.m.y) * (cielo * i.m.x + _IBSol.rgb * sol * 1.6 * i.m.x);
                c = lerp(c, i.color * 1.15, i.m.z);
                if (_Estudio < .5) c = lerp(c, Atmosfera(c, i.mundo, i.pantalla.xy / i.pantalla.w), .55); // a oscuras se sigue viendo
                c = max(c, i.color * i.m.z * .8); // lo que brilla no se apaga en la cueva
                return half4(Tono(c), 1);
            }
            ENDHLSL
        }
    }
}

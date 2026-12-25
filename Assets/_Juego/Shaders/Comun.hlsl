#ifndef INTREPIDBALL_COMUN
#define INTREPIDBALL_COMUN
#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

// Los pone Ambiente.cs una vez para todos los materiales del nivel.
float4 _IBSolDir;     // hacia el sol
half4 _IBSol, _IBCielo, _IBSuelo, _IBNiebla, _IBBorde;
float4 _IBNieblaDatos; // altura, densidad, metros que alumbra tu luz de noche, 1 = lo hondo es negro
float4 _IBBola;       // xyz posición, w = 1 si hay bola
half _IBNoche;        // 0 día, 1 dentro de una cueva
float4 _IBSombraRect; // x, z, 1/ancho, 1/alto
TEXTURE2D(_IBSombra); SAMPLER(sampler_IBSombra);

// La sombra de los árboles está dibujada en una sola textura del mapa: no se calcula al jugar.
half SombraMapa(float3 p)
{
    float2 q = p.xz - _IBSolDir.xz / _IBSolDir.y * p.y;
    return SAMPLE_TEXTURE2D_LOD(_IBSombra, sampler_IBSombra, (q - _IBSombraRect.xy) * _IBSombraRect.zw, 0).r;
}

half3 Tono(half3 c)
{
    c *= 1.75;
    c = half3(dot(c, half3(.59719, .35458, .04823)), dot(c, half3(.07600, .90834, .01566)), dot(c, half3(.02840, .13383, .83777)));
    c = (c * (c + .0245786) - .000090537) / (c * (.983729 * c + .4329510) + .238081);
    return saturate(half3(dot(c, half3(1.60475, -.53108, -.07367)), dot(c, half3(-.10208, 1.10813, -.00605)), dot(c, half3(-.00327, -.07276, 1.07602))));
}

// Niebla baja, borde de pantalla y penumbra de cueva: dentro del material, sin efectos de pantalla.
half3 Atmosfera(half3 c, float3 p, float2 pantalla)
{
    // En las copas, lo que queda por encima de ti recibe más sol: así se distingue de lo que está abajo.
    c *= 1 + .4 * smoothstep(2, 6, p.y - _IBNieblaDatos.x) * (1 - _IBNieblaDatos.w);
    half n = 1 - exp(-max(0, _IBNieblaDatos.x - p.y) * _IBNieblaDatos.y);
    c = lerp(c, _IBNiebla.rgb, n);
    c = lerp(c, half3(.004, .018, .016), smoothstep(-2.4, -5.5, p.y) * _IBNieblaDatos.w); // los barrancos se pierden en la oscuridad
    half b = smoothstep(.72, 1.08, abs(pantalla.x * 2 - 1)) * .5;
    c = lerp(c, _IBBorde.rgb, b * (1 - n * .6));
    half cerca = saturate(1 - distance(p.xz, _IBBola.xz) / max(1, _IBNieblaDatos.z));
    half3 noche = c * half3(.10, .17, .34) + c * half3(1.0, .72, .42) * cerca * cerca * 1.1;
    return lerp(c, noche, _IBNoche);
}
#endif

using UnityEngine;

namespace IntrepidBall
{
    /// Luz, niebla y sombra dibujada del nivel. Cada mundo tendrá la suya con otros colores.
    [ExecuteAlways]
    public class Ambiente : MonoBehaviour
    {
        public Vector3 haciaElSol = new Vector3(-7, 11, 5);
        [ColorUsage(false, true)] public Color sol, cielo, suelo, niebla, borde;
        public float alturaNiebla = -1.2f, densidadNiebla = 0.35f;
        [Tooltip("1 = lo hondo se pierde en la oscuridad; 0 = se pierde en la niebla (en las copas)")] [Range(0f, 1f)] public float abismo = 1f;
        public Texture2D sombra;
        [Tooltip("Trozo de mapa que cubre la textura de sombra (x, z, ancho, largo)")] public Rect mapa;
        public Bola bola;
        [Tooltip("La bruma va siempre un poco por debajo de la bola: cuanto más abajo está algo, más se borra")] public bool sigue;
        [Tooltip("Cómo cambia la luz a lo largo del nivel (z = metro del camino)")] public Tramo[] tramos = new Tramo[0];
        [Tooltip("Lluvia de la tormenta y entre qué metros cae")] public ParticleSystem lluvia;
        public Vector2 tormenta;

        [System.Serializable]
        public struct Tramo
        {
            public float z;
            [ColorUsage(false, true)] public Color sol, cielo, suelo, niebla, borde;
        }

        float rayo = 4f;

        void Cambiar(Vector3 b)
        {
            int i = 1;
            while (i < tramos.Length - 1 && b.z > tramos[i].z) i++;
            Tramo p = tramos[i - 1], q = tramos[i];
            float k = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(p.z, q.z, b.z)), brillo = 1f;
            bool llueve = b.z > tormenta.x && b.z < tormenta.y;
            if (lluvia != null)
            {
                lluvia.transform.position = b + new Vector3(0f, 8f, 3f);
                var e = lluvia.emission;
                e.enabled = llueve;
            }
            if (llueve && (rayo -= Time.deltaTime) < 0f)
            {
                brillo = rayo > -0.07f || rayo < -0.13f ? 2.1f : 1f;
                if (rayo < -0.22f) { rayo = Random.Range(4.5f, 8f); Sonido.Tocar(Efecto.Derrumbe, 0.35f, 0.45f); }
            }
            Shader.SetGlobalVector("_IBSol", Color.Lerp(p.sol, q.sol, k) * brillo);
            Shader.SetGlobalVector("_IBCielo", Color.Lerp(p.cielo, q.cielo, k) * brillo);
            Shader.SetGlobalVector("_IBSuelo", Color.Lerp(p.suelo, q.suelo, k));
            Color n = Color.Lerp(p.niebla, q.niebla, k);
            Shader.SetGlobalVector("_IBNiebla", n);
            Shader.SetGlobalVector("_IBBorde", Color.Lerp(p.borde, q.borde, k));
            Juego.Instancia.camara.GetComponent<Camera>().backgroundColor = n.gamma;
        }

        float noche, nocheHasta, oscuridad, alcance = 5.5f;

        void OnEnable() => Aplicar();
        void OnValidate() { if (isActiveAndEnabled) Aplicar(); }

        public void Aplicar()
        {
            Shader.SetGlobalVector("_IBSolDir", haciaElSol.normalized);
            Shader.SetGlobalVector("_IBSol", sol);
            Shader.SetGlobalVector("_IBCielo", cielo);
            Shader.SetGlobalVector("_IBSuelo", suelo);
            Shader.SetGlobalVector("_IBNiebla", niebla);
            Shader.SetGlobalVector("_IBBorde", borde);
            Shader.SetGlobalVector("_IBNieblaDatos", new Vector4(alturaNiebla, densidadNiebla, alcance, abismo));
            Shader.SetGlobalTexture("_IBSombra", sombra != null ? sombra : Texture2D.whiteTexture);
            Shader.SetGlobalVector("_IBSombraRect", new Vector4(mapa.x, mapa.y, 1f / Mathf.Max(1f, mapa.width), 1f / Mathf.Max(1f, mapa.height)));
            Shader.SetGlobalFloat("_IBNoche", 0f);
        }

        /// Lo llaman la cueva, el río a oscuras y el zarzal mientras la bola está dentro.
        public void Oscurecer(float cuanto, float metros)
        {
            nocheHasta = Time.time + 0.2f;
            oscuridad = cuanto;
            alcance = metros;
        }

        void LateUpdate()
        {
            if (bola == null) return;
            Shader.SetGlobalVector("_IBBola", bola.transform.position);
            if (!Application.isPlaying) return;
            if (sigue) alturaNiebla = Mathf.Lerp(alturaNiebla, bola.AlturaSuelo - 1.3f, 1f - Mathf.Exp(-3f * Time.deltaTime));
            if (tramos.Length > 1) Cambiar(bola.transform.position);
            noche = Mathf.MoveTowards(noche, Time.time < nocheHasta ? oscuridad : 0f, Time.deltaTime * 0.9f);
            Shader.SetGlobalVector("_IBNieblaDatos", new Vector4(alturaNiebla, densidadNiebla, alcance, abismo));
            Shader.SetGlobalFloat("_IBNoche", noche);
        }
    }
}

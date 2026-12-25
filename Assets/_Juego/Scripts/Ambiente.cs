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
            noche = Mathf.MoveTowards(noche, Time.time < nocheHasta ? oscuridad : 0f, Time.deltaTime * 0.9f);
            Shader.SetGlobalVector("_IBNieblaDatos", new Vector4(alturaNiebla, densidadNiebla, alcance, abismo));
            Shader.SetGlobalFloat("_IBNoche", noche);
        }
    }
}

using System.Collections.Generic;
using UnityEngine;

namespace IntrepidBall
{
    /// Las estelas de partículas que siguen a la bola. Salen por metro recorrido: parada, no ensucia la pantalla.
    public class EstelaBola : MonoBehaviour
    {
        bool sinPausa; // en el menú el juego está parado, pero la muestra se mueve
        readonly List<ParticleSystem> sistemas = new List<ParticleSystem>();

        // Cinta de luz: los últimos puntos por los que ha pasado.
        LineRenderer cinta;
        float dura;
        readonly List<(Vector3 p, float t)> puntos = new List<(Vector3, float)>();

        const int Hoja = 0, Halo = 1, Grano = 2, Pluma = 3, Copo = 4, Estrella = 5, Rombo = 6, Arco = 7, Mariposa = 8, Runa = 12;

        static Color C(string h) { ColorUtility.TryParseHtmlString("#" + h, out Color c); return c; }

        public static EstelaBola Crear(int n, Transform bola, bool sinPausa)
        {
            var e = new GameObject("Estela").AddComponent<EstelaBola>();
            e.transform.SetParent(bola, false);
            e.transform.localPosition = Vector3.down * 0.2f;
            e.sinPausa = sinPausa;
            switch (n)
            {
                case 1:
                    e.Lanzar(Hoja, 1, false, 5f, 1.1f, .26f, .46f, .28f, 160f, "8FBF3C", "D3D35A", "E89632", "C85A28", "3F8A30").VelocidadCaida(-.25f);
                    break;
                case 2:
                    e.Lanzar(Halo, 1, true, 3.2f, 1.5f, .5f, .95f, .34f, 0f, "D8F04A", "F4F08A").Sube(.35f);
                    e.Lanzar(Grano, 1, true, 3.2f, 1.5f, .07f, .13f, .36f, 0f, "FFFFD0").Sube(.35f);
                    break;
                case 3:
                    e.Lanzar(Pluma, 1, false, 2.6f, 1.4f, .42f, .66f, .3f, 90f, "4A90E2", "78BEF5", "F0F6FC", "285AAA").VelocidadCaida(-.15f);
                    break;
                case 4:
                    e.Cinta("cinta", .62f, .5f, new Color(.45f, .8f, 1f, .5f));
                    e.Lanzar(Copo, 1, true, 5f, 1.1f, .16f, .36f, .3f, 80f, "BFE6FF", "FFFFFF", "8FD0FF");
                    break;
                case 5:
                    e.Lanzar(Grano, 1, false, 22f, .95f, .05f, .12f, .34f, 0f, "F6D696", "E6B468", "FFECBE", "C88C50").Gira(3.5f);
                    e.Lanzar(Arco, 1, false, 2.4f, .8f, .8f, 1.3f, .05f, 520f, "FFE8B4", "F0C880");
                    break;
                case 6:
                    e.Lanzar(Runa, 4, true, 1.9f, 1.7f, .34f, .5f, .3f, 0f, "6EFFD7", "A8FFE8");
                    e.Lanzar(Halo, 1, true, 3f, .7f, .5f, .8f, .1f, 0f, "1C7A66");
                    break;
                case 7:
                    e.Cinta("arcoiris", .85f, .75f, new Color(1f, 1f, 1f, .85f));
                    e.Lanzar(Rombo, 1, true, 2.6f, 1f, .14f, .3f, .4f, 120f, "FF6A90", "FFD24A", "6AF0A0", "6AB8FF", "C48AFF");
                    break;
                case 8:
                    e.Cinta("cinta", .8f, .45f, new Color(1f, .42f, .08f, .8f));
                    e.Lanzar(Grano, 1, true, 13f, .95f, .05f, .14f, .32f, 0f, "FFD070", "FF8A30", "FF5A18").Sube(.5f);
                    e.Lanzar(Halo, 1, true, 4f, .7f, .4f, .7f, .2f, 0f, "B03A08");
                    break;
                case 9:
                    e.Lanzar(Mariposa, 0, false, 1.9f, 2f, .36f, .56f, .36f, 25f, "FFC43C", "FF8C3C", "FFEBAA", "5AC8DC").Sube(.45f);
                    break;
                case 10:
                    e.Cinta("cinta", .95f, .7f, new Color(.62f, .62f, 1f, .75f));
                    e.Lanzar(Estrella, 1, true, 6f, 1.1f, .14f, .42f, .4f, 40f, "FFFFFF", "FFE28C", "AAC8FF");
                    break;
            }
            return e;
        }

        /// Luz que se escapa de algo herido.
        public static EstelaBola Fuga(Transform de)
        {
            var e = new GameObject("Luz que se escapa").AddComponent<EstelaBola>();
            e.transform.SetParent(de, false);
            e.Lanzar(Halo, 1, true, 0f, .9f, .4f, .75f, .25f, 0f, "FFC84A").PorSegundo(7f).Sube(.8f);
            e.Lanzar(Estrella, 1, true, 0f, .9f, .14f, .3f, .35f, 60f, "FFF2C0").PorSegundo(9f).Sube(1.1f);
            return e;
        }

        /// Las púas que pierde un erizo: saltan en todas direcciones y caen.
        public static void Puas(Vector3 donde)
        {
            var e = new GameObject("Púas").AddComponent<EstelaBola>();
            e.transform.position = donde;
            e.Lanzar(Rombo, 1, false, 0f, .9f, .22f, .4f, .3f, 700f, "F0C07A", "8A5A3C", "FFE0A0");
            ParticleSystem s = e.sistemas[0];
            var m = s.main;
            m.startSpeed = new ParticleSystem.MinMaxCurve(3f, 6f);
            m.gravityModifier = 1.1f;
            s.Emit(20);
            Destroy(e.gameObject, 1.5f);
        }

        // ---------- Montaje ----------

        EstelaBola Lanzar(int celda, int celdas, bool ilumina, float porMetro, float vida, float min, float max, float ancho, float giro, params string[] colores)
        {
            var g = new GameObject("Partículas");
            g.transform.SetParent(transform, false);
            var s = g.AddComponent<ParticleSystem>();
            s.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            var m = s.main;
            m.useUnscaledTime = sinPausa;
            m.simulationSpace = ParticleSystemSimulationSpace.World;
            m.startSpeed = 0f;
            m.startLifetime = new ParticleSystem.MinMaxCurve(vida * 0.7f, vida);
            m.startSize = new ParticleSystem.MinMaxCurve(min, max);
            m.startRotation = celda == Runa || celda == Mariposa ? new ParticleSystem.MinMaxCurve(-0.6f, 0.6f) : new ParticleSystem.MinMaxCurve(0f, 6.28f);
            m.maxParticles = 90;
            var gr = new Gradient { mode = GradientMode.Fixed };
            var k = new GradientColorKey[colores.Length];
            for (int i = 0; i < k.Length; i++) k[i] = new GradientColorKey(C(colores[i]), (i + 1f) / k.Length);
            gr.SetKeys(k, new[] { new GradientAlphaKey(1f, 0f), new GradientAlphaKey(1f, 1f) });
            m.startColor = new ParticleSystem.MinMaxGradient(gr) { mode = ParticleSystemGradientMode.RandomColor };

            var e = s.emission;
            e.rateOverTime = 0f;
            e.rateOverDistance = porMetro;
            var f = s.shape;
            f.shapeType = ParticleSystemShapeType.Sphere;
            f.radius = ancho;

            var c = s.colorOverLifetime;
            c.enabled = true;
            var va = new Gradient();
            va.SetKeys(new[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(Color.white, 1f) },
                new[] { new GradientAlphaKey(0f, 0f), new GradientAlphaKey(1f, 0.1f), new GradientAlphaKey(0.85f, 0.5f), new GradientAlphaKey(0f, 1f) });
            c.color = va;
            if (giro > 0f)
            {
                var r = s.rotationOverLifetime;
                r.enabled = true;
                r.z = new ParticleSystem.MinMaxCurve(-giro * Mathf.Deg2Rad, giro * Mathf.Deg2Rad);
            }

            var d = s.textureSheetAnimation;
            d.enabled = true;
            d.numTilesX = d.numTilesY = 4;
            if (celdas == 0) // aletea: los cuatro dibujos de su fila
            {
                d.animation = ParticleSystemAnimationType.SingleRow;
                d.rowMode = ParticleSystemAnimationRowMode.Custom;
                d.rowIndex = celda / 4;
                d.cycleCount = Mathf.RoundToInt(vida * 4f);
                d.frameOverTime = new ParticleSystem.MinMaxCurve(1f, AnimationCurve.Linear(0f, 0f, 1f, 1f));
            }
            else
            {
                d.frameOverTime = 0f;
                d.startFrame = new ParticleSystem.MinMaxCurve((celda + 0.01f) / 16f, (celda + celdas - 0.01f) / 16f);
            }

            var q = g.GetComponent<ParticleSystemRenderer>();
            q.sharedMaterial = Coleccion.Cargar<Material>(ilumina ? "ParticulaLuz" : "Particula");
            q.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            q.receiveShadows = false;
            sistemas.Add(s);
            s.Play();
            return this;
        }

        ParticleSystem Ultimo => sistemas[sistemas.Count - 1];

        EstelaBola PorSegundo(float n) { var e = Ultimo.emission; e.rateOverTime = n; return this; }
        EstelaBola VelocidadCaida(float v) => Empujar(v * 0.4f, v * 1.6f, 0f);
        EstelaBola Sube(float v) => Empujar(v * 0.4f, v * 1.5f, 0f);
        EstelaBola Gira(float v) => Empujar(0f, 0.1f, v);

        EstelaBola Empujar(float y0, float y1, float orbita)
        {
            var v = Ultimo.velocityOverLifetime;
            v.enabled = true;
            v.space = ParticleSystemSimulationSpace.World;
            // Las tres tienen que ir en el mismo modo o Unity protesta.
            v.x = new ParticleSystem.MinMaxCurve(-0.35f, 0.35f);
            v.y = new ParticleSystem.MinMaxCurve(y0, y1);
            v.z = new ParticleSystem.MinMaxCurve(-0.35f, 0.35f);
            if (orbita != 0f)
            {
                v.orbitalX = v.orbitalZ = new ParticleSystem.MinMaxCurve(0f, 0f);
                v.orbitalY = new ParticleSystem.MinMaxCurve(orbita * 0.6f, orbita);
            }
            return this;
        }

        void Cinta(string material, float ancho, float segundos, Color color)
        {
            cinta = new GameObject("Cinta").AddComponent<LineRenderer>();
            cinta.transform.SetParent(transform, false);
            cinta.useWorldSpace = true;
            cinta.sharedMaterial = Coleccion.Cargar<Material>(material);
            cinta.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            cinta.widthCurve = new AnimationCurve(new Keyframe(0f, 0.75f), new Keyframe(0.15f, 1f), new Keyframe(1f, 0.25f));
            cinta.widthMultiplier = ancho;
            cinta.numCornerVertices = 2;
            cinta.startColor = color;
            color.a = 0f;
            cinta.endColor = color;
            cinta.positionCount = 0;
            dura = segundos;
        }

        public void Cortar()
        {
            puntos.Clear();
            foreach (ParticleSystem s in sistemas) s.Clear();
        }

        void LateUpdate()
        {
            if (cinta == null) return;
            float t = sinPausa ? Time.unscaledTime : Time.time;
            Vector3 p = transform.position;
            if (puntos.Count == 0 || (puntos[puntos.Count - 1].p - p).sqrMagnitude > 0.02f) puntos.Add((p, t));
            puntos.RemoveAll(q => t - q.t > dura);
            cinta.positionCount = puntos.Count + 1;
            cinta.SetPosition(0, p);
            for (int i = 0; i < puntos.Count; i++) cinta.SetPosition(i + 1, puntos[puntos.Count - 1 - i].p);
        }
    }
}

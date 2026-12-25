using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace IntrepidBall
{
    /// Lo que has conseguido al terminar un nivel: las tres estrellas caen una a una, el tiempo se cuenta,
    /// y se ve qué te falta (gema, skin, rubí). Un toque acelera la animación; con todo a la vista, mandan los botones.
    public class PantallaFinal : MonoBehaviour
    {
        public CanvasGroup fondo;
        public RectTransform tarjeta, cinta;
        public Text nombre, tiempo, mejor, textoCinta;
        [Tooltip("Tiempo, luces y sin golpes")] public Image[] estrellas, brillos;
        public Text[] retos;
        [Tooltip("Gema, skin secreta y rubí")] public RectTransform[] premios;
        public Image[] iconos;
        public Text[] estadosPremio;
        public GameObject[] incognitas;
        public RectTransform botones;
        [Tooltip("Modelo de las chispas que saltan")] public Image chispa;

        static readonly Color oro = new Color(1f, 0.8f, 0.3f), vacio = new Color(0.17f, 0.28f, 0.28f), antes = new Color(0.62f, 0.52f, 0.27f);
        static readonly Color gris = new Color(0.62f, 0.73f, 0.71f), verde = new Color(0.2f, 0.89f, 0.57f), rosa = new Color(1f, 0.45f, 0.9f), rubi = new Color(1f, 0.25f, 0.35f);

        public bool Animando { get; private set; }
        bool prisa;

        /// Un toque mientras se cuenta todo: termina ya.
        public void Acabar() => prisa = true;

        public static string Formato(float t)
        {
            int c = Mathf.RoundToInt(t * 100f);
            return $"{c / 6000}:{c / 100 % 60:00},{c % 100:00}";
        }

        public void Mostrar(int ahora, int previas, float anterior, bool nuevo, bool gemaNueva, bool skinNueva)
        {
            gameObject.SetActive(true);
            StartCoroutine(Contar(ahora, previas, anterior, nuevo, gemaNueva, skinNueva));
        }

        IEnumerator Contar(int ahora, int previas, float anterior, bool nuevo, bool gemaNueva, bool skinNueva)
        {
            Animando = true;
            Juego j = Juego.Instancia;
            int q = Progreso.DeEscena(j.gameObject.scene.name);
            nombre.text = q >= 0 ? Progreso.Nombre(q) : "";
            tiempo.text = Formato(0f);
            mejor.text = "";
            retos[0].text = $"En {Formato(j.tiempoEstrella)}";
            retos[1].text = $"{j.Luces}/{j.LucesTotales} luces";
            retos[2].text = j.Fallos == 0 ? "Sin golpes" : j.Fallos == 1 ? "1 golpe" : $"{j.Fallos} golpes";
            for (int i = 0; i < 3; i++)
            {
                estrellas[i].color = (previas >> i & 1) == 1 ? antes : vacio; // la ganaste otro día
                brillos[i].gameObject.SetActive(false);
                retos[i].color = gris;
                premios[i].localScale = Vector3.zero;
            }
            cinta.localScale = Vector3.zero;
            botones.localScale = Vector3.zero;

            for (float t = 0f; t < 1f; t += Paso(0.35f))
            {
                fondo.alpha = t;
                tarjeta.anchoredPosition = Vector2.down * (70f * (1f - t) * (1f - t));
                yield return null;
            }
            fondo.alpha = 1f;
            tarjeta.anchoredPosition = Vector2.zero;

            float tic = 0f;
            for (float t = 0f; t < 1f; t += Paso(0.9f))
            {
                tiempo.text = Formato(j.Tiempo * (1f - (1f - t) * (1f - t)));
                if (!prisa && t > tic) { tic += 0.12f; Sonido.Tocar(Efecto.Luz, 0.16f, 0.8f + t); }
                yield return null;
            }
            tiempo.text = Formato(j.Tiempo);
            if (nuevo)
            {
                textoCinta.text = anterior > 0f ? $"¡Récord! {Formato(anterior - j.Tiempo)} menos" : "¡Tu primer récord!";
                StartCoroutine(Botar(cinta, 0.35f));
                Saltar(cinta, oro, 14);
                Sonido.Tocar(Efecto.Runa, 0.7f, 1.3f);
            }
            else mejor.text = $"Tu mejor tiempo: {Formato(anterior)}";
            yield return Espera(0.35f);

            for (int i = 0; i < 3; i++)
            {
                if ((ahora >> i & 1) == 0) continue;
                estrellas[i].color = oro;
                retos[i].color = Color.white;
                brillos[i].gameObject.SetActive(true);
                StartCoroutine(Botar(estrellas[i].rectTransform, 0.4f, 2.1f));
                Saltar(estrellas[i].rectTransform, oro, 9);
                Sonido.Tocar(Efecto.Runa, 0.75f, 0.9f + 0.18f * i);
                yield return Espera(0.42f);
            }

            bool gema = Guardado.Tiene("gema." + j.idNivel), skin = Guardado.Tiene("skin." + j.idNivel), tieneRubi = ((ahora | previas) & 8) != 0;
            Premio(0, gema, verde, gemaNueva ? "¡Encontrada!" : gema ? "La tienes" : "Te falta");
            Premio(1, skin, rosa, skinNueva ? "¡Encontrada!" : skin ? "La tienes" : "Te falta");
            Premio(2, tieneRubi, rubi, (ahora & ~previas & 8) != 0 ? "¡Conseguido!" : tieneRubi ? "Lo tienes" : $"3 estrellas en {Formato(j.tiempoRubi)}");
            for (int i = 0; i < 3; i++)
            {
                StartCoroutine(Botar(premios[i], 0.3f));
                bool estreno = i == 0 ? gemaNueva : i == 1 ? skinNueva : (ahora & ~previas & 8) != 0;
                if (estreno) { Saltar(iconos[i].rectTransform, iconos[i].color, 12); Sonido.Tocar(Efecto.Secreto, 0.7f); }
                yield return Espera(0.14f);
            }
            yield return Botar(botones, 0.25f);
            Animando = false;
        }

        void Premio(int i, bool tiene, Color c, string texto)
        {
            iconos[i].color = tiene ? c : vacio;
            incognitas[i].SetActive(!tiene);
            estadosPremio[i].text = texto;
            estadosPremio[i].color = tiene ? Color.white : gris;
        }

        float Paso(float segundos) => prisa ? 1f : Mathf.Min(0.05f, Time.unscaledDeltaTime) / segundos;

        IEnumerator Espera(float s)
        {
            for (float t = 0f; t < 1f; t += Paso(s)) yield return null;
        }

        /// Aparece pasándose un poco de tamaño y se asienta.
        IEnumerator Botar(RectTransform r, float segundos, float desde = 0f)
        {
            for (float t = 0f; t < 1f; t += Paso(segundos))
            {
                float k = desde > 0f ? Mathf.Lerp(desde, 1f, 1f - Mathf.Pow(1f - t, 4f)) : Mathf.Sin(t * Mathf.PI * 0.62f) / Mathf.Sin(Mathf.PI * 0.62f);
                r.localScale = Vector3.one * k;
                yield return null;
            }
            r.localScale = Vector3.one;
        }

        void Saltar(RectTransform de, Color c, int n)
        {
            if (!prisa) StartCoroutine(Chispas(de, c, n));
        }

        IEnumerator Chispas(RectTransform de, Color c, int n)
        {
            var l = new RectTransform[n];
            var v = new Vector2[n];
            for (int i = 0; i < n; i++)
            {
                Image im = Instantiate(chispa, tarjeta);
                im.gameObject.SetActive(true);
                im.color = c;
                l[i] = im.rectTransform;
                l[i].position = de.position;
                float a = (i + Random.value * 0.6f) * Mathf.PI * 2f / n;
                v[i] = new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * Random.Range(190f, 420f);
            }
            for (float t = 0f; t < 1f; t += Mathf.Min(0.05f, Time.unscaledDeltaTime) / 0.7f)
            {
                float dt = Mathf.Min(0.05f, Time.unscaledDeltaTime);
                for (int i = 0; i < n; i++)
                {
                    v[i] += Vector2.down * (620f * dt);
                    l[i].anchoredPosition += v[i] * dt;
                    l[i].localScale = Vector3.one * (1f - t);
                }
                yield return null;
            }
            foreach (RectTransform r in l) Destroy(r.gameObject);
        }
    }
}

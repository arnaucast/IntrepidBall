using System.Collections;
using UnityEngine;

namespace IntrepidBall
{
    /// Treinta segundos jugables: ruedas con el ciervo hasta el Gran Árbol, la zarza ataca
    /// y él te lanza lejos para salvarte. Solo sale la primera vez y no cuenta para ningún tiempo.
    public class Introduccion : MonoBehaviour
    {
        const string Secreto = "intro";
        public const string Escena = "Nivel00_Intro", Primero = "Nivel01_Bosque";

        public Ciervo ciervo;
        [Tooltip("Centro del camino")] public Vector3[] camino;
        [Tooltip("Metro en el que empieza el ataque")] public float llegada = 72f;
        [Tooltip("Arroyo que el ciervo cruza de un salto")] public float arroyo = 40f;
        [Tooltip("La luz del Gran Árbol")] public Transform corazon;
        [Tooltip("Zarzas que salen por las raíces, en orden")] public Transform[] zarzas;
        [Tooltip("Zarzas que se cierran alrededor de la bola")] public Transform cerco;
        [Tooltip("Luz dorada de las raíces, que se apaga")] public Renderer[] raices;

        [Header("La puerta al pie del Árbol")]
        [Tooltip("De aquí sale toda la zarza")] public Transform puerta;
        [Tooltip("Brillo de la rendija: crece al abrirse")] public Transform[] rendija;
        [Tooltip("Ramitas negras que asoman por el camino, antes de tiempo")] public Transform[] avisos;
        [Tooltip("Raíz de luz que parpadea justo antes de llegar")] public Renderer vena;

        [Header("Las cinco raíces")]
        public MundoMapa mundo;
        [Tooltip("Donde está el Árbol, dentro del mundo")] public Vector3 pie = new Vector3(0f, 0f, 12f);

        public static bool Vista => Guardado.Tiene(Secreto);
        public static void Ver() => Juego.Instancia.Ir(Escena);

        bool saliendo;
        Juego Juego => Juego.Instancia;

        /// Botón "Saltar" o tecla Escape.
        public void Saltar() => Salir(0.4f, 0.8f);

        void Salir(float segundos, float despertar)
        {
            if (saliendo) return;
            saliendo = true;
            bool repetida = Vista; // vista otra vez desde un nivel: vuelve al mapa
            Guardado.Conseguir(Secreto);
            Marcador.despertar = despertar;
            Juego.Ir(repetida ? Progreso.EscenaMapa : Primero, segundos);
        }

        Vector3 En(float z)
        {
            int i = 1;
            while (i < camino.Length - 1 && z > camino[i].z) i++;
            return Vector3.Lerp(camino[i - 1], camino[i], Mathf.InverseLerp(camino[i - 1].z, camino[i].z, z));
        }

        IEnumerator Start()
        {
            foreach (Transform z in zarzas) z.localScale = Vector3.zero;
            foreach (Transform z in cerco) z.localScale = Vector3.zero;
            foreach (Transform z in avisos) z.localScale = Vector3.zero;
            foreach (Transform r in rendija) r.gameObject.SetActive(false);
            yield return Paseo();
            yield return Ataque();
        }

        /// Va delante, a tu lado. Si te paras, se para y te mira.
        IEnumerator Paseo()
        {
            Transform b = Juego.bola.transform;
            float z = ciervo.transform.position.z, lado = 1f;
            int aviso = 0;
            while (b.position.z < llegada)
            {
                Juego.Instancia.RecuperarEscudo();
                // Algo va mal: ramitas negras que brotan a tu paso y una raíz cuya luz falla.
                if (aviso < avisos.Length && b.position.z > avisos[aviso].position.z - 6f)
                {
                    Sonido.TocarEn(Efecto.Espino, avisos[aviso].position, 0.35f, 1.3f);
                    StartCoroutine(Brotar(avisos[aviso++], 1f));
                }
                if (b.position.z > 58f) vena.enabled = Mathf.PerlinNoise(Time.time * 9f, 0.3f) > 0.42f;
                float meta = Mathf.Min(llegada + 4f, b.position.z + 3.7f + Mathf.Clamp(Juego.bola.Velocidad.z * 0.25f, 0f, 1.6f));
                float v = Juego.Empezado ? Mathf.Clamp((meta - z) * 2.6f, 0f, 10f) : 0f;
                if (v < 0.4f) v = 0f;
                z += v * Time.deltaTime;
                // Cambia de lado del camino de vez en cuando.
                lado = Mathf.MoveTowards(lado, Mathf.Sin(z * 0.11f + 1.2f) > 0f ? 1f : -1f, Mathf.Min(1f, v) * Time.deltaTime * 0.9f);
                Vector3 p = En(z) + Vector3.right * lado * 1.75f;
                float salto = Mathf.Clamp01(1f - Mathf.Abs(z - arroyo) / 2.7f);
                p.y = salto > 0f ? Mathf.Sin(salto * Mathf.PI / 2f) * 1.3f : 0f;
                Vector3 d = p - ciervo.transform.position;
                ciervo.transform.position = p;
                if (v > 0f) ciervo.Girar(d, 7f); else ciervo.Girar(b.position - p, 1.5f);
                ciervo.Mira = v < 3f ? b.position : (Vector3?)null;
                yield return null;
            }
        }

        IEnumerator Ataque()
        {
            Juego j = Juego;
            Transform b = j.bola.transform;
            j.EnEscena = true;
            StartCoroutine(Frenar());
            Vector3 arbol = corazon.position;
            j.camara.Mirar = new Vector3(0f, 0f, arbol.z - 7f);
            float ancho = corazon.localScale.x;

            // Saluda al Gran Árbol.
            Vector3 delante = puerta.position + new Vector3(0.9f, 0f, -3.4f);
            delante.y = 0f;
            ciervo.Mira = null;
            for (float t = 0f; t < 1.9f; t += Time.deltaTime)
            {
                if (ciervo.Ir(delante, 4f)) { ciervo.Girar(arbol - delante); ciervo.Agacha = 1f; }
                corazon.localScale = Vector3.one * ancho * (1f + 0.12f * Mathf.Sin(t * 5f));
                yield return null;
            }

            if (mundo != null) yield return Raices();

            // Aquí mismo: la puerta se agrieta y la zarza sale de ella, sube por el tronco y baja por las raíces.
            Sonido.Callar();
            Sonido.Tocar(Efecto.Derrumbe, 0.9f, 0.7f);
            j.camara.Temblar(0.5f);
            ciervo.Agacha = 0f;
            foreach (Transform r in rendija) StartCoroutine(Agrietar(r, 0.7f));
            ciervo.Mira = puerta.position;
            yield return new WaitForSeconds(0.75f);
            StartCoroutine(Anochecer(ancho));
            for (int i = 0; i < zarzas.Length; i++)
            {
                StartCoroutine(Brotar(zarzas[i], 1f));
                if (i % 5 == 0) Sonido.TocarEn(Efecto.Espino, zarzas[i].position, 0.7f, Random.Range(0.7f, 1f));
                ciervo.Mira = zarzas[i].position;
                yield return new WaitForSeconds(2.6f / zarzas.Length);
            }

            // Le atrapa una pata, y a ti te rodea.
            ciervo.Mira = b.position;
            ciervo.Bramar();
            ciervo.cojera = 0.8f;
            StartCoroutine(ciervo.Empeorar(0.7f));
            yield return ciervo.Encabritarse();
            cerco.position = new Vector3(b.position.x, 0f, b.position.z);
            foreach (Transform z in cerco) { StartCoroutine(Brotar(z, 1f)); Sonido.Tocar(Efecto.Espino, 0.35f, Random.Range(0.7f, 1f)); yield return new WaitForSeconds(0.07f); }
            yield return new WaitForSeconds(0.25f);

            // Rompe el cerco y te lanza lejos.
            Vector3 llega = b.position + (ciervo.transform.position - b.position).normalized * 1.5f;
            llega.y = 0f;
            ciervo.Agacha = 1f;
            ciervo.Bramar(0.7f);
            while (!ciervo.Ir(llega, 9f, 14f)) yield return null;
            StartCoroutine(ciervo.Cornada());
            yield return new WaitForSeconds(0.17f);
            ciervo.Agacha = 0f;
            Sonido.Tocar(Efecto.Golpe, 1f, 0.8f);
            Sonido.Tocar(Efecto.Planear, 0.8f, 0.7f);
            j.camara.Temblar(0.6f);
            j.bola.sombra.gameObject.SetActive(false);
            var vuelo = new Vector3(-b.position.x * 0.7f, 17f, -9f);
            bool sale = false;
            for (float t = 0f; t < 1.5f; t += Time.deltaTime)
            {
                j.bola.Soltar(vuelo * (1f - 0.45f * t));
                j.bola.visual.Rotate(-700f * Time.deltaTime, 0f, 90f * Time.deltaTime, Space.World);
                j.camara.Mirar = new Vector3(0f, 0f, Mathf.Lerp(arbol.z - 7f, b.position.z + 3f, t));
                ciervo.Mira = b.position;
                if (t > 0.55f && !sale) { sale = true; Salir(0.7f, 2.6f); }
                yield return null;
            }
        }

        static readonly Color bruma = new Color(0.86f, 0.9f, 0.76f), sombra = new Color(0.03f, 0.03f, 0.05f);

        /// La cámara sube y se entiende todo: una raíz por tierra. La luz las recorre, y luego se apagan una a una.
        IEnumerator Raices()
        {
            Juego j = Juego;
            Marcador mk = j.marcador;
            Camera cam = Camera.main;
            CamaraCenital c = j.camara;
            mk.Telon(bruma);
            mk.Fundir(1f, 0.4f);
            yield return new WaitForSeconds(0.45f);

            float inclina = c.inclinacion, lejos = cam.farClipPlane;
            Color fondo = cam.backgroundColor;
            j.ambiente.enabled = false;
            mundo.gameObject.SetActive(true);
            mundo.ambiente.gameObject.SetActive(true);
            for (int i = 0; i < 5; i++) { mundo.PonerVida(i, 1f); mundo.Enzarzar(i, 0f); mundo.Savia(i, false, false); }
            mundo.PonerPuerta(0);
            mundo.Brasa(0f);
            mundo.Ambientar();
            Vector3 o = mundo.transform.position;
            c.inclinacion = 52f;
            c.proporcion = 1.9f;
            cam.farClipPlane = 220f;
            c.Toma = (o + pie + new Vector3(0f, 2f, -5f), 24f);
            c.Cortar();
            c.Toma = (o + new Vector3(0f, 3f, -8.6f), 63f);
            c.lentitudToma = 0.75f;
            mk.Fundir(0f, 0.5f);
            Sonido.Tocar(Efecto.Runa, 0.8f, 0.8f);
            yield return new WaitForSeconds(0.5f);

            // La luz corre por las cinco a la vez, y cada tierra contesta.
            for (int i = 0; i < 5; i++) StartCoroutine(Recorrer(i));
            yield return new WaitForSeconds(3f);

            // Algo despierta debajo: la puerta brilla y las tierras caen, la del ciervo la última.
            Sonido.Callar();
            Sonido.Tocar(Efecto.Derrumbe, 0.9f, 0.6f);
            c.Temblar(1.2f);
            for (float t = 0f; t < 0.8f; t += Time.deltaTime) { mundo.Brasa(2.2f * t / 0.8f); yield return null; }
            foreach (int i in new[] { 4, 3, 2, 1 })
            {
                StartCoroutine(Invadir(i, 0.95f, 0.7f));
                Sonido.Tocar(Efecto.Espino, 0.7f, 0.75f + 0.08f * i);
                c.Temblar(0.5f);
                yield return new WaitForSeconds(0.42f);
            }
            StartCoroutine(Invadir(0, 1.3f, 1.3f));
            yield return new WaitForSeconds(0.7f);
            c.lentitudToma = 0.5f;
            c.Toma = (o + mundo.tierras[0].centro + new Vector3(0f, 0f, 2f), 22f);
            yield return new WaitForSeconds(1.5f);
            mk.Telon(sombra);
            mk.Fundir(1f, 0.4f);
            yield return new WaitForSeconds(0.45f);

            // De vuelta con el ciervo.
            mundo.gameObject.SetActive(false);
            mundo.ambiente.gameObject.SetActive(false);
            j.ambiente.enabled = true;
            c.inclinacion = inclina;
            c.proporcion = 0f;
            cam.farClipPlane = lejos;
            cam.backgroundColor = fondo;
            c.Toma = null;
            c.Cortar();
            mk.Fundir(0f, 0.3f);
        }

        IEnumerator Recorrer(int i)
        {
            MundoMapa.Tierra t = mundo.tierras[i];
            Transform g = Instantiate(mundo.resplandor, mundo.transform);
            g.localScale = Vector3.one * 8f;
            var estela = g.gameObject.AddComponent<TrailRenderer>();
            estela.time = 30f;
            estela.startWidth = estela.endWidth = 2.2f;
            estela.alignment = LineAlignment.View;
            estela.sharedMaterial = t.oro.GetComponent<Renderer>().sharedMaterial;
            estela.minVertexDistance = 0.3f;
            g.position = mundo.EnRaiz(i, 0f) + Vector3.up * 0.25f;
            estela.Clear();
            for (float k = 0f; k < 1f; k += Time.deltaTime / 1.7f)
            {
                g.position = mundo.EnRaiz(i, k * k * (3f - 2f * k)) + Vector3.up * 0.25f;
                yield return null;
            }
            t.oro.SetActive(true);
            Destroy(g.gameObject);
            if (i < 4) Sonido.Tocar(Efecto.Luz, 0.4f, 0.8f + 0.12f * i);
            for (float k = 0f; k < 1f; k += Time.deltaTime / 1.6f)
            {
                mundo.Destello(i, Mathf.Sin(k * Mathf.PI) * 1.5f);
                yield return null;
            }
            mundo.Destello(i, 0f);
        }

        /// La zarza sale de la puerta y recorre la raíz como antes la luz. Al llegar, la tierra se apaga.
        IEnumerator Invadir(int i, float segundos, float apaga)
        {
            GameObject mata = zarzas[0].GetChild(0).gameObject;
            var g = new GameObject("Zarza que avanza").transform;
            g.SetParent(mundo.transform);
            var estela = g.gameObject.AddComponent<TrailRenderer>();
            estela.time = 30f;
            estela.startWidth = estela.endWidth = 1.5f;
            estela.alignment = LineAlignment.View;
            estela.sharedMaterial = mata.GetComponent<Renderer>().sharedMaterial;
            estela.startColor = estela.endColor = new Color(0.1f, 0.03f, 0.08f);
            estela.minVertexDistance = 0.3f;
            Vector3 sale = mundo.puerta.position + Vector3.up * 0.6f;
            g.position = sale;
            estela.Clear();
            int hechas = 0;
            const int Matas = 11;
            for (float k = 0f; k < 1f; k += Time.deltaTime / segundos)
            {
                g.position = k < 0.2f ? Vector3.Lerp(sale, mundo.EnRaiz(i, 0f) + Vector3.up * 0.6f, k / 0.2f) : mundo.EnRaiz(i, (k - 0.2f) / 0.8f) + Vector3.up * 0.45f;
                while (hechas < k * Matas)
                {
                    Transform m = Instantiate(mata, mundo.transform).transform;
                    m.position = g.position;
                    m.rotation = Quaternion.Euler(0f, hechas * 77f, 0f);
                    StartCoroutine(Brotar(m, 1.7f));
                    hechas++;
                }
                yield return null;
            }
            yield return Apagar(i, apaga);
        }

        static IEnumerator Agrietar(Transform r, float segundos)
        {
            Vector3 tam = r.localScale;
            r.gameObject.SetActive(true);
            for (float t = 0f; t < 1f; t += Time.deltaTime / segundos)
            {
                r.localScale = new Vector3(tam.x * t * t, tam.y, tam.z * Mathf.Min(1f, 0.2f + t));
                yield return null;
            }
            r.localScale = tam;
        }

        IEnumerator Apagar(int i, float segundos)
        {
            mundo.Savia(i, false, false);
            for (float k = 0f; k < 1f; k += Time.deltaTime / segundos)
            {
                if (!mundo.gameObject.activeSelf) yield break;
                mundo.PonerVida(i, 1f - k);
                mundo.Enzarzar(i, k);
                mundo.Ambientar();
                yield return null;
            }
            mundo.PonerVida(i, 0f);
            mundo.Enzarzar(i, 1f);
        }

        /// Desde aquí manda la escena: la bola se detiene con suavidad en el claro.
        IEnumerator Frenar()
        {
            for (float t = 0f; t < 1.2f; t += Time.deltaTime)
            {
                Juego.bola.Direccion = -Vector2.ClampMagnitude(new Vector2(Juego.bola.Velocidad.x, Juego.bola.Velocidad.z) * 0.25f, 1f);
                yield return null;
            }
            Juego.bola.Direccion = Vector2.zero;
        }

        IEnumerator Anochecer(float ancho)
        {
            for (float t = 0f; ; t += Time.deltaTime)
            {
                float k = Mathf.Clamp01(t / 2.6f);
                Juego.ambiente.Oscurecer(0.72f * k, 11f);
                corazon.localScale = Vector3.one * ancho * Mathf.Lerp(1f, 0.16f, k) * (1f + 0.1f * Mathf.Sin(t * 19f) * (1f - k));
                foreach (Renderer r in raices) r.transform.localScale = new Vector3(1f, 1f, Mathf.Lerp(1f, 0.02f, k));
                yield return null;
            }
        }

        static IEnumerator Brotar(Transform z, float tam)
        {
            for (float t = 0f; t < 1f; t += Time.deltaTime / 0.45f)
            {
                z.localScale = Vector3.one * tam * (1f + 0.35f * Mathf.Sin(t * Mathf.PI)) * Mathf.Min(1f, t * 1.4f);
                yield return null;
            }
            z.localScale = Vector3.one * tam;
        }
    }
}

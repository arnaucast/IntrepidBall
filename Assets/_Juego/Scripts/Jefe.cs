using System.Collections;
using UnityEngine;

namespace IntrepidBall
{
    /// El ciervo guardián. No se le pega nunca: se le engaña, se engancha y se le rodea.
    /// 1 solo la savia; 2 la zarza saca erizos corruptos y la esfera los cura, y con ellos cae la coraza; un falso final; 3 el claro cambia y, con la hoja que él te regala, vuelas a regar las tres raíces que lo sueltan; el último círculo, en calma.
    public class Jefe : MonoBehaviour
    {
        public const int Circulos = 8;
        public CiervoCaza caza;
        [Tooltip("Fase 2: la flor que presta la esfera, y la luz que lleva dentro")] public Reseco flor;
        public Transform luzFlor;
        [Tooltip("Fase 2: erizos gigantes tomados por la zarza. Sale el primero y luego los demás")] public Enemigo[] corruptos;
        [Tooltip("Los mismos, ya curados: pequeños y con prisa")] public Transform[] sanos;
        [Tooltip("Fase 2: cristales que lo protegen mientras queden corruptos")] public GameObject coraza;
        public Onda onda;
        [Tooltip("Troncos en los que se engancha")] public Transform[] troncos;
        [Tooltip("Fase 3: tocones que asoman y zarza que cubre el suelo")] public Transform[] tocones;
        public Transform suelo;
        public Collider pincha;
        [Tooltip("Fase 3: brazo de zarza que da vueltas")] public Transform brazo;
        public float largoBrazo = 5.2f;
        [Tooltip("Fase 3: la planta que hace brotar el ciervo, y la hoja que lleva")] public Transform planta;
        public Transform hojaPlanta;
        [Tooltip("Fase 3: raíces que hay que regar volando, cada una sobre su tocón, y la savia que corre de ellas al ciervo")] public Reseco[] raices;
        public GameObject[] venas;
        [Tooltip("Raíz que lo vuelve a atrapar")] public Transform raiz;

        [Tooltip("Aro de rayas que señala lo que hay que rodear")] public Transform guia;
        [Tooltip("Luz en el suelo bajo cada tronco: ahí hay que llevarlo")] public Transform[] senales;

        /// Pasos dados para liberarlo: círculos a su alrededor y raíces regadas.
        public int Hechos { get; private set; }
        public int Parte { get; private set; }

        const float Hundido = -3f;
        readonly System.Collections.Generic.Dictionary<string, float> dudas = new System.Collections.Generic.Dictionary<string, float>();
        Vector3 centro;
        bool moria, subir, regalo, oleada;
        float gira, para;
        int alEmpezar;
        Ciervo C => caza.ciervo;
        Juego J => Juego.Instancia;

        void Start()
        {
            centro = transform.position;
            coraza.SetActive(false);
            onda.gameObject.SetActive(false);
            suelo.gameObject.SetActive(false);
            pincha.enabled = false;
            brazo.gameObject.SetActive(false);
            raiz.gameObject.SetActive(false);
            flor.gameObject.SetActive(false);
            planta.gameObject.SetActive(false);
            foreach (GameObject v in venas) v.SetActive(false);
            foreach (Transform t in tocones) Alto(t, Hundido);
            caza.corazon.AlCurar = Rodeado;
            flor.AlCurar = () => { Progresar(); J.esfera.Encender(true, luzFlor); };
            caza.AlFallar = () => { if (Parte == 2) { onda.Lanzar(C.transform.position); Sonido.TocarEn(Efecto.Derrumbe, C.transform.position, 0.6f, 1.2f); J.camara.Temblar(0.3f); } };
            Parte = 1;
            J.marcador.AvisoGrande();
        }

        static void Alto(Transform t, float y) => t.position = new Vector3(t.position.x, y, t.position.z);

        void Rodeado()
        {
            Hechos++;
            Progresar();
            C.Bramar(0.8f);
            J.camara.Temblar(0.25f);
            J.savia.Borrar();
            StartCoroutine(Paso());
        }

        IEnumerator Paso()
        {
            caza.corazon.Secar(0f);
            switch (Hechos)
            {
                case 1: // la primera capa: ahora se suelta antes y corre más
                    C.Enfermar(2);
                    caza.segundosEnganchado = 2.8f; caza.velocidad += 0.5f;
                    caza.Poner(CiervoCaza.Fase.Quieto, 1.2f);
                    break;
                case 2:
                    Parte = 2; alEmpezar = 2;
                    yield return Corruptos();
                    break;
                case 3:
                    C.Enfermar(1);
                    caza.segundosEnganchado = 3f; caza.velocidad += 0.4f;
                    caza.Poner(CiervoCaza.Fase.Quieto, 1.2f);
                    break;
                case 4:
                    yield return FalsoFinal();
                    break;
                case 8:
                    yield return Libre();
                    break;
            }
        }

        /// El ciervo se aparta y se cubre de cristal; la zarza saca sus erizos. No se mezclan: mientras queden, él no embiste.
        IEnumerator Corruptos()
        {
            oleada = true;
            caza.enabled = false;
            caza.corazon.cerrado = true;
            caza.franja.gameObject.SetActive(false);
            C.Agacha = 0f;
            StartCoroutine(C.Encabritarse());
            coraza.SetActive(true);
            Sonido.Tocar(Efecto.Cristal, 0.8f, 0.6f);
            yield return new WaitForSeconds(0.6f);
            flor.gameObject.SetActive(true);
            Sonido.Tocar(Efecto.Runa, 0.6f, 0.8f);
            Vector3 rincon = centro + new Vector3(0f, 0f, 8.4f);
            while (!J.esfera.Activa || !C.Ir(rincon, 6f)) { C.Ir(rincon, 6f); yield return null; }
            StartCoroutine(Mirar());
            for (int i = 0; i < corruptos.Length; i++)
            {
                StartCoroutine(Asomar(corruptos[i]));
                if (i == 0 || i == corruptos.Length - 1) while (Quedan(i)) yield return null;
            }
            oleada = false;
            yield return new WaitForSeconds(0.6f);
            coraza.SetActive(false);
            Sonido.Tocar(Efecto.Cristal, 1f);
            J.camara.Temblar(0.4f);
            Destello.Crear(C.transform.position + Vector3.up * 1.5f, coraza.GetComponentInChildren<Renderer>(true).sharedMaterial);
            C.Bramar();
            C.Mira = null;
            caza.enabled = true;
            caza.Poner(CiervoCaza.Fase.Quieto, 1.4f);
        }

        IEnumerator Mirar()
        {
            while (oleada)
            {
                C.Mira = J.bola.transform.position;
                C.Girar(J.bola.transform.position - C.transform.position, 3f);
                yield return null;
            }
        }

        bool Quedan(int hasta)
        {
            for (int i = 0; i <= hasta; i++) if (corruptos[i] != null) return true;
            return false;
        }

        /// Brota de la zarza, y al vencerlo queda el erizo de verdad, que se va corriendo.
        IEnumerator Asomar(Enemigo e)
        {
            int cual = System.Array.IndexOf(corruptos, e);
            Vector3 tam = e.transform.localScale;
            var choque = e.GetComponent<Collider>();
            e.gameObject.SetActive(true);
            e.enabled = choque.enabled = false;
            Sonido.TocarEn(Efecto.Derrumbe, e.transform.position, 0.8f, 0.9f);
            J.camara.Temblar(0.35f);
            for (float t = 0f; t < 1f; t += Time.deltaTime / 1.1f)
            {
                e.transform.localScale = tam * (0.1f + 0.9f * Mathf.Sin(t * 1.95f) / Mathf.Sin(1.95f));
                yield return null;
            }
            e.transform.localScale = tam;
            e.enabled = choque.enabled = true;
            e.Empezar();
            while (e.Vivo) yield return null;
            Transform s = sanos[cual];
            s.position = new Vector3(e.transform.position.x, centro.y, e.transform.position.z);
            s.gameObject.SetActive(true);
            Sonido.TocarEn(Efecto.Runa, s.position, 0.7f, 1.2f);
            corruptos[cual] = null;
            Progresar();
            yield return new WaitForSeconds(0.5f);
            e.gameObject.SetActive(false);
            Vector3 fuera = s.position - centro; fuera.z = 0f; fuera = fuera.x < 0f ? Vector3.left : Vector3.right;
            s.rotation = Quaternion.LookRotation(fuera);
            for (float t = 0f; t < 2.4f; t += Time.deltaTime)
            {
                s.position += fuera * (4.5f * Time.deltaTime);
                s.position = new Vector3(s.position.x, centro.y + Mathf.Abs(Mathf.Sin(t * 14f)) * 0.18f, s.position.z);
                yield return null;
            }
            s.gameObject.SetActive(false);
        }

        /// En la fase 3 está atado en el centro: no embiste. Lo suelta la savia.
        void Preparar()
        {
            caza.Poner(CiervoCaza.Fase.Enganchado, 9999f);
            caza.enabled = false;
        }

        IEnumerator FalsoFinal()
        {
            // Parece curado: silencio, te mira y se inclina.
            Parte = 0;
            caza.enabled = false;
            caza.corazon.cerrado = true;
            C.Enfermar(0);
            C.Agacha = 0f;
            Sonido.Tocar(Efecto.Runa, 0.9f, 0.6f);
            J.esfera.Encender(false, luzFlor);
            for (float t = 0f; t < 2.6f; t += Time.deltaTime)
            {
                Vector3 b = J.bola.transform.position;
                C.Mira = b;
                C.Girar(b - C.transform.position, 3f);
                C.Agacha = t > 1.1f ? 0.8f : 0f;
                yield return null;
            }
            // Su regalo: donde mira brota una planta, y la hoja que lleva es para ti. Hasta que la coges no pasa nada malo.
            planta.gameObject.SetActive(true);
            Sonido.Tocar(Efecto.Secreto, 0.7f, 1.1f);
            for (float t = 0f; t < 1f; t += Time.deltaTime / 0.9f)
            {
                planta.localScale = Vector3.one * (Mathf.Sin(t * 1.95f) / Mathf.Sin(1.95f));
                yield return null;
            }
            planta.localScale = Vector3.one;
            regalo = true;
            while (J.Muriendo || Lejos(J.bola.transform.position, planta.position) > 1.25f)
            {
                C.Mira = J.bola.transform.position;
                hojaPlanta.localRotation = Quaternion.Euler(0f, Time.time * 40f, 12f);
                yield return null;
            }
            regalo = false;
            Progresar();
            hojaPlanta.gameObject.SetActive(false);
            J.bola.DarHoja();
            yield return new WaitForSeconds(0.7f);
            // Una raíz sale del suelo, lo engancha y lo arrastra al centro.
            C.Agacha = 0f;
            C.Mira = null;
            raiz.gameObject.SetActive(true);
            Sonido.Tocar(Efecto.Derrumbe, 0.9f, 0.7f);
            J.camara.Temblar(0.7f);
            C.Bramar();
            StartCoroutine(C.Encabritarse());
            C.Enfermar(3);
            flor.gameObject.SetActive(false);
            Vector3 de = C.transform.position;
            for (float t = 0f; t < 1f; t += Time.deltaTime / 1.1f)
            {
                C.transform.position = Vector3.Lerp(de, centro, t * t * (3f - 2f * t));
                raiz.localScale = new Vector3(1f, Mathf.Clamp01(t * 2f), 1f);
                foreach (Transform q in troncos) Alto(q, centro.y - 3.5f * t);
                yield return null;
            }
            foreach (Transform q in troncos) q.gameObject.SetActive(false);
            yield return Tercera();
        }

        static float Lejos(Vector3 a, Vector3 b) => new Vector2(a.x - b.x, a.z - b.z).magnitude;

        IEnumerator Tercera()
        {
            // Primero asoman los tocones; luego la zarza, del centro a los bordes. Da tiempo a subirse.
            subir = true;
            planta.gameObject.SetActive(false);
            // Suben con la física, para llevarse arriba a la bola si está encima.
            var paso = new WaitForFixedUpdate();
            for (float t = 0f; t < 1f; t += Time.fixedDeltaTime / 1.1f)
            {
                foreach (Transform q in tocones)
                    q.GetComponent<Rigidbody>().MovePosition(new Vector3(q.position.x, centro.y + Mathf.Lerp(Hundido, 0.75f, t * (2f - t)), q.position.z));
                yield return paso;
            }
            foreach (Transform q in tocones) Alto(q, centro.y + 0.75f);
            suelo.gameObject.SetActive(true);
            for (float t = 0f; t < 1f; t += Time.deltaTime / 3f)
            {
                CrecerSuelo(t);
                yield return null;
            }
            CrecerSuelo(1f);
            J.PuntoDeControl(tocones[0].position + Vector3.up * 0.8f);
            pincha.enabled = true;
            brazo.gameObject.SetActive(true);
            alEmpezar = 4;
            gira = 0f;
            para = Time.time + 4f;
            Preparar();
            Parte = 3;
            subir = false;
        }

        void CrecerSuelo(float k)
        {
            foreach (Transform z in suelo)
                z.localScale = Vector3.one * Mathf.Clamp01(k * 2f - z.localPosition.magnitude / 9f);
        }

        /// Al posarte en un tocón con raíz, la savia que llevas la riega y corre hasta el ciervo.
        void Regar(int i)
        {
            raices[i].Curar();
            venas[i].SetActive(true);
            Hechos++;
            Progresar();
            alEmpezar = Hechos; // lo regado, regado queda
            Sonido.Tocar(Efecto.Runa, 0.9f, 0.9f + 0.15f * (Hechos - 4));
            J.camara.Temblar(0.35f);
            J.PuntoDeControl(raices[i].transform.position + Vector3.up * 0.8f);
            C.Bramar(0.8f);
            C.Enfermar(Mathf.Max(1, 7 - Hechos));
            raiz.localScale = new Vector3(1f, 1f - 0.2f * (Hechos - 4), 1f);
            para = Time.time + 3f;
            if (Hechos == 7) StartCoroutine(Calma());
        }

        IEnumerator Calma()
        {
            Parte = 0;
            yield return new WaitForSeconds(1f);
            foreach (GameObject v in venas) v.SetActive(false);
            C.Enfermar(1);
            brazo.gameObject.SetActive(false);
            pincha.enabled = false;
            caza.corazon.cerrado = true;
            Sonido.Tocar(Efecto.Derrumbe, 0.5f, 1.2f);
            for (float t = 1f; t > 0f; t -= Time.deltaTime / 1.6f)
            {
                CrecerSuelo(t);
                raiz.localScale = new Vector3(1f, t * 0.4f, 1f);
                foreach (Transform q in tocones) Alto(q, centro.y + Mathf.Lerp(Hundido, 0.75f, t));
                yield return null;
            }
            foreach (Transform q in tocones) q.gameObject.SetActive(false);
            suelo.gameObject.SetActive(false);
            raiz.gameObject.SetActive(false);
            J.PuntoDeControl(centro + new Vector3(0f, 0.7f, -6f));
            C.Agacha = 1f;
            C.cojera = 1f;
            alEmpezar = 7;
            caza.corazon.cerrado = false; // sin ataques y sin prisa: solo queda rodearlo
            Parte = 4;
        }

        IEnumerator Libre()
        {
            Parte = 5;
            caza.corazon.cerrado = true;
            C.Agacha = 0f;
            C.cojera = 0f;
            C.Enfermar(0);
            J.altarFinal.gameObject.SetActive(true);
            Sonido.Tocar(Efecto.Secreto, 0.8f, 0.8f);
            yield return new WaitForSeconds(0.5f);
            C.Bramar();
            yield return C.Encabritarse();
            for (float t = 0f; t < 1.3f; t += Time.deltaTime)
            {
                Vector3 b = J.bola.transform.position;
                C.Mira = b;
                C.Girar(b - C.transform.position, 4f);
                C.Agacha = 0.8f;
                yield return null;
            }
            J.Meta();
        }

        void Update()
        {
            if (J.Terminado) return;
            Explicar();
            if (J.Muriendo) { moria = true; return; }
            if (moria) { moria = false; Repetir(); }
            if (Parte != 3) return;
            Vector3 b = J.bola.transform.position;
            Sonido.Tensar();
            for (int i = 0; i < raices.Length; i++)
                if (!raices[i].Curado && J.bola.EnSuelo && Lejos(b, raices[i].transform.position) < 1.35f && b.y > centro.y + 0.9f) { Regar(i); return; }
            // Cada pocos segundos el ciervo tira de la zarza y para el brazo: te está ayudando.
            if (Time.time > para + 9f) { para = Time.time + 2.4f; C.Bramar(0.6f); }
            bool quieto = Time.time < para;
            C.transform.rotation = Quaternion.Euler(0f, 180f + Mathf.Sin(Time.time * (quieto ? 26f : 5f)) * (quieto ? 7f : 3f), 0f);
            if (!quieto) gira -= (34f + 7f * (Hechos - 4)) * Time.deltaTime;
            brazo.SetPositionAndRotation(centro + Vector3.up * 1.05f, Quaternion.Euler(0f, gira, 0f));
            Vector3 e = b - brazo.position, x = brazo.right;
            float a = Mathf.Clamp(Vector3.Dot(e, x), 1.4f, largoBrazo);
            if (!quieto && (e - x * a).magnitude < 0.72f) J.Golpe(b - Vector3.Cross(Vector3.up, x), 3.5f);
        }

        /// La ayuda (una frase y una señal) solo sale si llevas un rato sin avanzar en lo que toca, y se va en cuanto lo pillas.
        void Progresar() => dudas.Clear();

        void Explicar()
        {
            bool libre = !J.Muriendo, preso = caza.Estado == CiervoCaza.Fase.Enganchado, luz = J.esfera.Activa;
            string que = "";
            Vector3 donde = C.transform.position;
            float aro = 0f, espera = 6f;
            bool alTronco = false;
            if (regalo) { que = "Coge la hoja: es un regalo"; donde = planta.position; aro = 1.6f; }
            else if (subir) { espera = 1.2f; que = "¡Súbete a un tocón!"; donde = tocones[0].position; aro = 1.7f; }
            else if (Parte == 2 && oleada)
            {
                if (!luz) { que = "Rodea la flor y coge su luz"; espera = 5f; donde = flor.transform.position; aro = flor.gameObject.activeSelf ? 2f : 0f; }
                else { que = "Cuando se maree, dale con tu luz"; espera = 9f; }
            }
            else if (Parte == 1 || Parte == 2)
            {
                if (preso) { que = "Está enganchado: ¡rodéalo!"; espera = 3f; aro = 2.7f; }
                else if (onda.gameObject.activeSelf) { que = "¡Salta la onda!"; espera = 2.5f; }
                else { que = "Haz que choque con un tronco"; espera = 11f; alTronco = true; }
            }
            else if (Parte == 3)
            {
                que = "Vuela a las raíces rojas"; espera = 8f;
                float cerca = 99f;
                foreach (Reseco r in raices)
                {
                    float d = Lejos(J.bola.transform.position, r.transform.position);
                    if (r.Curado || d > cerca) continue;
                    cerca = d; donde = r.transform.position + Vector3.up * 0.1f; aro = 1.6f;
                }
            }
            else if (Parte == 4) { que = "Rodéalo por última vez"; aro = 2.7f; }
            bool ayuda = false;
            // Mientras duerme o no te has movido, no cuenta: aún no ha empezado.
            if (que != "" && libre && J.Empezado && caza.Estado != CiervoCaza.Fase.Dormido)
            {
                dudas.TryGetValue(que, out float lleva);
                dudas[que] = lleva += Time.deltaTime;
                ayuda = lleva > espera;
            }
            if (ayuda) J.marcador.Avisar(que, 0.2f);
            guia.gameObject.SetActive(ayuda && aro > 0f);
            guia.SetPositionAndRotation(new Vector3(donde.x, Mathf.Max(donde.y, centro.y) + 0.1f, donde.z), Quaternion.Euler(0f, Time.time * 200f / Mathf.Max(aro, 1f), 0f));
            guia.localScale = new Vector3(aro, 1f, aro);
            foreach (Transform s in senales)
            {
                s.gameObject.SetActive(ayuda && alTronco);
                s.localScale = Vector3.one * (5.2f + 0.7f * Mathf.Sin(Time.time * 5f));
            }
        }

        /// Al morir se repite solo la fase en la que estabas.
        void Repetir()
        {
            if (Parte == 0 || Parte == 5) return;
            Hechos = alEmpezar;
            onda.gameObject.SetActive(false);
            if (Parte == 1) C.Enfermar(3);
            if (Parte == 2) C.Enfermar(2);
            if (Parte == 3) { C.Enfermar(Mathf.Max(1, 7 - Hechos)); para = Time.time + 2f; Preparar(); }
            if (Parte == 4) caza.corazon.cerrado = false;
        }
    }
}

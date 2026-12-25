using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace IntrepidBall
{
    /// El menú: la bola rueda de verdad por el mapa. Se puede inclinar para ir donde quieras
    /// o tocar una parada para que vaya sola por el camino.
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
    public class Mapa : MonoBehaviour
    {
        public MundoMapa mundo;
        [Header("Pantalla")]
        public Text contador;
        public RectTransform ficha, jugar, verTodo;
        [Tooltip("Borrar los datos: el botón, la ventana que lo confirma y sus respuestas")] public RectTransform borrar, ventana, siBorrar, noBorrar;
        public Text titulo, detalle, rotuloJugar, textoGema;
        public Image[] estrellas;
        public Image gema;
        [Tooltip("Los diez huecos de la puerta, dentro de la ficha")] public Image[] fila;
        public Color llena = Color.white, vacia = Color.gray, gemaLlena = Color.green;

        const int Puerta = Progreso.Paradas;
        /// La bola va sola o hay una animación: no obedece al jugador.
        public bool Ocupado => viaje != null || novedades || Preguntando;
        /// Está abierta la ventana de borrar los datos.
        public bool Preguntando { get; private set; }
        /// Parada en la que está la bola. -1 = ninguna.
        public int Aqui { get; private set; } = -1;

        Juego juego;
        Bola bola;
        Coroutine viaje;
        bool novedades, entero, prisa;
        int gemasVistas, rellena = -2;
        float fichaA;
        CanvasGroup grupo;
        Vector3 plaza;

        static int Bits(string clave) => PlayerPrefs.GetInt(clave, 0);

        IEnumerator Start()
        {
            juego = Juego.Instancia;
            bola = juego.bola;
            grupo = ficha.GetComponent<CanvasGroup>();
            grupo.alpha = 0f;
            plaza = mundo.puerta.position;

            int hechosAntes = Bits("mapa.hechos"), gemasAntes = Bits("mapa.gemas"), hechos = 0, gemas = 0;
            for (int q = 0; q < Progreso.Paradas; q++)
            {
                if (Progreso.Hecho(q)) hechos |= 1 << q;
                if (Progreso.Gema(q)) gemas |= 1 << q;
            }
            hechosAntes &= hechos;
            gemasAntes &= gemas;
            Pintar(hechosAntes, gemasAntes);

            int inicio = Mathf.Max(0, Progreso.DeEscena(Guardado.UltimaEscena));
            bola.Colocar(Arriba(mundo.paradas[inicio].p));
            juego.PuntoDeControl(Arriba(mundo.paradas[inicio].p));
            Aqui = inicio;
            Posar(0.8f);
            yield return null;
            juego.camara.Cortar();

            PlayerPrefs.SetInt("mapa.hechos", hechos);
            PlayerPrefs.SetInt("mapa.gemas", gemas);
            PlayerPrefs.Save();
            if (hechos != hechosAntes || gemas != gemasAntes) yield return Novedades(hechosAntes, hechos, gemasAntes, gemas, inicio);
            else if (Bits("mapa.pista") == 0)
            {
                PlayerPrefs.SetInt("mapa.pista", 1);
                juego.marcador.Avisar(Dispositivo.Movil ? "Inclina para rodar, o toca un nivel" : "WASD para rodar, o haz clic en un nivel", 5f);
            }
        }

        static bool Tiene(int bits, int q) => (bits >> q & 1) == 1;
        static int Cuenta(int bits) { int n = 0; for (; bits != 0; bits &= bits - 1) n++; return n; }

        void Pintar(int hechos, int gemas)
        {
            for (int i = 0; i < 5; i++)
            {
                bool abierta = i == 0 || Tiene(hechos, i * 4 - 1), curada = Tiene(hechos, i * 4 + 3);
                int n = 0;
                for (int k = 0; k < 4; k++) if (Tiene(hechos, i * 4 + k)) n++;
                mundo.PonerVida(i, curada ? 1f : abierta ? 0.5f + 0.1f * n : 0f);
                mundo.Enzarzar(i, abierta ? 0f : 1f);
                mundo.Savia(i, curada, abierta && !curada);
                for (int k = 0; k < 4; k++)
                {
                    int q = i * 4 + k;
                    mundo.PonerParada(q, Tiene(hechos, q), abierta && (k == 0 || Tiene(hechos, q - 1)));
                    mundo.PonerGema(q, Tiene(gemas, q));
                }
            }
            Contar(Cuenta(gemas));
            mundo.Ambientar();
        }

        void Contar(int n)
        {
            gemasVistas = n;
            contador.text = $"{n}/{Progreso.GemasPuerta}";
            mundo.PonerPuerta(n);
            for (int i = 0; i < fila.Length; i++) fila[i].color = i < n ? gemaLlena : vacia;
        }

        // ---------- Lo nuevo desde la última vez ----------

        IEnumerator Novedades(int hechosAntes, int hechos, int gemasAntes, int gemas, int inicio)
        {
            novedades = true;
            prisa = false;
            yield return Espera(0.9f);
            for (int q = 0; q < Progreso.Paradas; q++)
            {
                if (!Tiene(gemas, q) || Tiene(gemasAntes, q)) continue;
                yield return VolarGema(q, gemasAntes);
                gemasAntes |= 1 << q;
            }
            if (hechos != hechosAntes)
            {
                Pintar(hechos, gemas);
                Sonido.Tocar(Efecto.Runa, 0.8f);
                Destello.Crear(Arriba(mundo.paradas[inicio].p), mundo.gemas[0].GetComponentInChildren<Renderer>(true).sharedMaterial);
                yield return Espera(0.6f);
            }
            novedades = false;
            if (Progreso.Hecho(inicio) && inicio + 1 < Progreso.Paradas && !Tiene(hechosAntes, inicio)) Viajar(inicio + 1);
        }

        IEnumerator Espera(float s)
        {
            for (float t = 0f; t < s; t += Time.deltaTime * (prisa ? 4f : 1f)) yield return null;
        }

        /// La gema viaja por la raíz y se encaja en la puerta: así se ve para qué sirve.
        IEnumerator VolarGema(int q, int gemas)
        {
            int i = Progreso.Tierra(q);
            GameObject g = Instantiate(mundo.gemas[0], mundo.transform);
            g.SetActive(true);
            Vector3 a = mundo.paradas[q].p + Vector3.up * 0.6f, fin = mundo.huecos[Mathf.Min(gemasVistas, mundo.huecos.Length - 1)].transform.position;
            mundo.PonerGema(q, true);
            Sonido.Tocar(Efecto.Secreto, 0.7f);
            Vector3 raiz = mundo.EnRaiz(i, 1f), llega = mundo.EnRaiz(i, 0f);
            for (float t = 0f; t < 1f; t += Time.deltaTime * (prisa ? 4f : 1f) / 3.2f)
            {
                float k = Mathf.SmoothStep(0f, 1f, t);
                Vector3 p = k < 0.2f ? Vector3.Lerp(a, raiz, k / 0.2f) : k < 0.85f ? mundo.EnRaiz(i, 1f - (k - 0.2f) / 0.65f) : Vector3.Lerp(llega, fin, (k - 0.85f) / 0.15f);
                g.transform.position = p + Vector3.up * (1.6f * Mathf.Sin(Mathf.PI * k));
                g.transform.Rotate(0f, 260f * Time.deltaTime, 0f);
                g.transform.localScale = Vector3.one * (1f + 0.8f * Mathf.Sin(Mathf.PI * k));
                juego.camara.Mirar = new Vector3(0f, 0f, p.z + 2f);
                yield return null;
            }
            Destroy(g);
            Contar(Cuenta(gemas | 1 << q));
            Sonido.Tocar(Efecto.Puerta, 0.8f);
            juego.camara.Temblar(0.35f);
            for (float t = 0f; t < 1f; t += Time.deltaTime * (prisa ? 4f : 1f) / 1.4f)
            {
                mundo.Brasa(0.35f + 0.065f * gemasVistas + 1.1f * Mathf.Sin(Mathf.PI * t));
                yield return null;
            }
            int faltan = Progreso.GemasPuerta - gemasVistas;
            juego.marcador.Avisar(faltan > 0 ? $"Faltan {faltan} gemas para abrir la puerta" : "La puerta se abre", 3f);
            yield return Espera(0.7f);
            juego.camara.Mirar = null;
            yield return Espera(0.8f);
        }

        // ---------- Mandar ----------

        bool posada = true;
        Vector2 reposo;
        float reposoEn;

        /// Lo que pide el jugador. Parada en un nivel, la bola no se escapa por el pulso de la mano:
        /// hay que inclinar a propósito. Y mientras va sola, un gesto claro la recupera.
        public Vector2? Mandar(Vector2 pedido)
        {
            if (novedades) return null;
            if (Preguntando) return Vector2.zero;
            if (reposoEn > 0f) { reposoEn -= Time.deltaTime; reposo = pedido; }
            bool gesto = (pedido - reposo).magnitude > (viaje != null ? 0.6f : 0.35f) && reposoEn <= 0f;
            if (viaje != null)
            {
                if (!gesto) return null;
                StopCoroutine(viaje);
                viaje = null;
                posada = false;
            }
            if (posada && gesto) posada = false;
            return posada ? Vector2.zero : pedido;
        }

        void Posar(float segundos)
        {
            posada = true;
            reposoEn = segundos;
        }

        /// Los botones responden al apoyar el dedo; las paradas, al levantarlo, para poder arrastrar encima.
        public bool EsBoton(Vector2 pos) => Preguntando || Dentro(verTodo, pos) || Dentro(borrar, pos) || fichaA > 0.5f && Dentro(ficha, pos);

        // ---------- Tocar ----------

        static bool Dentro(RectTransform r, Vector2 pos) => r.gameObject.activeInHierarchy && RectTransformUtility.RectangleContainsScreenPoint(r, pos, null);

        /// Un toque en la pantalla. Devuelve falso si no ha dado en nada: entonces la bola salta.
        public bool Tocar(Vector2 pos)
        {
            if (novedades) { prisa = true; return true; }
            if (Preguntando)
            {
                if (Dentro(siBorrar, pos)) Borrar();
                else if (Dentro(noBorrar, pos)) Preguntar(false);
                return true;
            }
            if (Dentro(borrar, pos)) { Preguntar(true); return true; }
            if (Dentro(verTodo, pos)) { VerEntero(!entero); return true; }
            if (fichaA > 0.5f && Dentro(jugar, pos)) { Jugar(); return true; }
            if (fichaA > 0.5f && Dentro(ficha, pos)) return true;

            Camera c = Camera.main;
            int mejor = -1;
            float d = Screen.height * (entero ? 0.028f : 0.05f);
            for (int q = 0; q <= Puerta; q++)
            {
                float e = ((Vector2)c.WorldToScreenPoint(q == Puerta ? plaza : mundo.paradas[q].p + Vector3.up * 0.3f) - pos).magnitude * (q == Puerta ? 0.6f : 1f);
                if (e < d) { d = e; mejor = q; }
            }
            if (mejor < 0 && entero)
            {
                // Desde lejos basta con tocar la tierra: vas al primer nivel que te falta.
                d = Screen.height * 0.085f;
                for (int i = 0; i < 5; i++)
                {
                    float e = ((Vector2)c.WorldToScreenPoint(mundo.transform.TransformPoint(mundo.tierras[i].centro)) - pos).magnitude;
                    if (e >= d) continue;
                    d = e;
                    mejor = i * 4;
                    for (int k = 3; k > 0; k--) if (Progreso.Abierto(i * 4 + k)) { mejor = i * 4 + k; break; }
                }
            }
            if (mejor < 0)
            {
                if (!entero) return false;
                VerEntero(false);
                return true;
            }
            VerEntero(false);
            if (mejor == Aqui && viaje == null) Jugar();
            else Viajar(mejor);
            return true;
        }

        public void Preguntar(bool si)
        {
            if (si && viaje != null) { StopCoroutine(viaje); viaje = null; }
            Preguntando = si;
            ventana.gameObject.SetActive(si);
            Posar(0.3f);
        }

        /// Todo como el primer día: se vuelve a la introducción.
        void Borrar()
        {
            Preguntar(false);
            Guardado.BorrarTodo();
            EntradaJugador.Olvidar();
            juego.Ir(Introduccion.Escena, 0.5f);
        }

        public void VerEntero(bool si)
        {
            entero = si;
            juego.camara.Toma = si ? (new Vector3(0f, 3f, -8.6f), 63f) : ((Vector3, float)?)null;
            verTodo.GetComponentInChildren<Text>().text = si ? "Acercar" : "Ver todo";
        }

        /// Entra en el nivel de la parada en la que estás.
        public bool Jugar()
        {
            if (Aqui < 0 || Aqui == Puerta || Ocupado || !Progreso.Existe(Aqui) || !Progreso.Abierto(Aqui)) return false;
            Sonido.Tocar(Efecto.Seta, 0.6f);
            juego.Ir(Progreso.Escena(Aqui), 0.5f);
            return true;
        }

        // ---------- Ir solo ----------

        static Vector3 Arriba(Vector3 p) => p + Vector3.up * 0.85f;
        static float Plano(Vector3 a, Vector3 b) => new Vector2(a.x - b.x, a.z - b.z).magnitude;
        static int Entrada(int i) => i == 0 ? 3 : i * 4; // parada de la que sale la raíz

        public void Viajar(int q)
        {
            if (viaje != null) StopCoroutine(viaje);
            reposoEn = 0.15f;
            viaje = StartCoroutine(Ir(Ruta(q, out bool cerrado), cerrado));
        }

        /// Los puntos del camino, siempre por sendas y raíces.
        List<Vector3> Ruta(int q, out bool cerrado)
        {
            var r = new List<Vector3>();
            Vector3 b = bola.transform.position;
            cerrado = false;
            // ¿Dónde está la bola? En una tierra, en una raíz o en la plaza.
            int tierra = -1, raiz = -1, tramo = 0;
            float cerca = Plano(b, plaza) < 4.4f ? 0f : 99f;
            if (cerca > 0f)
                for (int i = 0; i < 5; i++)
                {
                    for (int k = 0; k < 4; k++) { float d = Plano(b, mundo.paradas[i * 4 + k].p) * 0.6f; if (d < cerca) { cerca = d; tierra = i; raiz = -1; } }
                    Vector3[] c = mundo.tierras[i].camino;
                    for (int k = 0; k < c.Length; k++) { float d = Plano(b, mundo.transform.TransformPoint(c[k])); if (d < cerca) { cerca = d; raiz = i; tramo = k; tierra = -1; } }
                }
            int destino = q == Puerta ? -1 : Progreso.Tierra(q);
            void Sendas(int desde, int hasta) { for (int k = desde; ; k += hasta > desde ? 1 : -1) { r.Add(mundo.paradas[k].p); if (k == hasta) break; } }
            void Raiz(int i, int desde, int hasta) { for (int k = desde; ; k += hasta > desde ? 1 : -1) { r.Add(mundo.transform.TransformPoint(mundo.tierras[i].camino[k])); if (k == hasta) break; } }

            if (tierra >= 0)
            {
                int n = tierra * 4;
                for (int k = 1; k < 4; k++) if (Plano(b, mundo.paradas[tierra * 4 + k].p) < Plano(b, mundo.paradas[n].p)) n = tierra * 4 + k;
                if (tierra == destino) { Sendas(n, q); return r; }
                Sendas(n, Entrada(tierra));
                Raiz(tierra, 0, mundo.tierras[tierra].camino.Length - 1);
            }
            else if (raiz >= 0)
            {
                if (raiz == destino) { Raiz(raiz, tramo, 0); Sendas(Entrada(raiz), q); return r; }
                Raiz(raiz, tramo, mundo.tierras[raiz].camino.Length - 1);
            }
            if (destino < 0) { r.Add(plaza + Vector3.back * 1.2f); return r; }
            int fin = mundo.tierras[destino].camino.Length - 1;
            if (!Progreso.TierraAbierta(destino))
            {
                cerrado = true;
                Raiz(destino, fin, Mathf.Max(0, fin - 1));
                r.Add(mundo.tierras[destino].zarzas[0].position);
                return r;
            }
            Raiz(destino, fin, 0);
            Sendas(Entrada(destino), q);
            return r;
        }

        IEnumerator Ir(List<Vector3> r, bool cerrado)
        {
            float atasco = 0f;
            Vector3 antes = bola.transform.position;
            for (int i = 0; i < r.Count;)
            {
                if (juego.Muriendo) break;
                Vector3 b = bola.transform.position;
                bool ultimo = i == r.Count - 1;
                float d = Plano(b, r[i]);
                if (d < (ultimo ? 0.22f : 0.75f)) { i++; atasco = 0f; continue; }
                Vector2 v = new Vector2(r[i].x - b.x, r[i].z - b.z) / d;
                bola.Direccion = v * (ultimo ? Mathf.Clamp(d * 0.75f, 0.16f, 0.9f) : 0.9f);
                atasco = Plano(b, antes) < 0.6f * Time.deltaTime ? atasco + Time.deltaTime : Mathf.Max(0f, atasco - Time.deltaTime);
                antes = b;
                if (cerrado && ultimo && (d < 1.5f || atasco > 0.12f)) break;
                if (atasco > 1.2f) { bola.Colocar(Arriba(r[i]) + Vector3.up * 0.4f); atasco = 0f; }
                yield return null;
            }
            bola.Direccion = Vector2.zero;
            if (cerrado && !juego.Muriendo)
            {
                Vector3 fuera = bola.transform.position - r[r.Count - 1];
                fuera.y = 0f;
                bola.Empujar(fuera.normalized * 5f + Vector3.up * 3f);
                Sonido.Tocar(Efecto.Espino, 0.8f);
                juego.marcador.Avisar("Las zarzas cierran el paso: libera antes al guardián anterior", 3.5f);
                yield return new WaitForSeconds(0.5f);
            }
            viaje = null;
            if (cerrado) posada = false; else Posar(0.25f);
        }

        // ---------- Ficha ----------

        void Update()
        {
            if (juego == null) return;
            if (!juego.Muriendo && bola.EnSuelo)
            {
                int antes = Aqui;
                Aqui = -1;
                Vector3 b = bola.transform.position;
                if (Plano(b, plaza) < 3f) Aqui = Puerta;
                else
                    for (int q = 0; q < Progreso.Paradas; q++)
                        if (Plano(b, mundo.paradas[q].p) < (Progreso.EsJefe(q) ? 1.6f : 1.25f)) Aqui = q;
                if (Aqui >= 0 && Aqui != antes) juego.PuntoDeControl(Aqui == Puerta ? plaza + new Vector3(0f, 1.2f, -1.2f) : Arriba(mundo.paradas[Aqui].p));
            }
            bool ver = Aqui >= 0 && !Ocupado && !entero && (rellena == Aqui || fichaA <= 0f);
            if (ver && rellena != Aqui) Rellenar();
            if (!ver && fichaA <= 0f) rellena = -2;
            fichaA = Mathf.MoveTowards(fichaA, ver ? 1f : 0f, Time.deltaTime * 5f);
            grupo.alpha = fichaA;
            ficha.anchoredPosition = new Vector2(0f, 24f - 60f * (1f - fichaA) * (1f - fichaA));
        }

        void Rellenar()
        {
            rellena = Aqui;
            bool puerta = Aqui == Puerta;
            foreach (Image h in fila) h.gameObject.SetActive(puerta);
            bool existe = !puerta && Progreso.Existe(Aqui), abierto = !puerta && Progreso.Abierto(Aqui);
            foreach (Image e in estrellas) e.gameObject.SetActive(existe);
            gema.gameObject.SetActive(existe);
            textoGema.gameObject.SetActive(existe);
            jugar.gameObject.SetActive(existe && abierto);
            if (puerta)
            {
                int faltan = Progreso.GemasPuerta - gemasVistas;
                titulo.text = "La puerta de brasa";
                detalle.text = faltan > 0 ? $"Faltan {faltan} gemas para abrirla" : "Algo late ahí abajo. Muy pronto";
                return;
            }
            int n = Aqui % 4;
            titulo.text = Progreso.Nombre(Aqui);
            detalle.text = Progreso.NombreTierra(Progreso.Tierra(Aqui)) + (n == 3 ? ", guardián" : $", nivel {n + 1}") + (!existe ? ". Muy pronto" : !abierto ? ". Cerrado: supera antes el anterior" : "");
            if (!existe) return;
            int s = Guardado.Estrellas(Progreso.Id(Aqui));
            for (int i = 0; i < estrellas.Length; i++) estrellas[i].color = (s >> i & 1) == 1 ? llena : vacia;
            bool tiene = Progreso.Gema(Aqui);
            gema.color = tiene ? gemaLlena : vacia;
            textoGema.text = tiene ? "Gema encontrada" : "Falta la gema";
        }
    }
}

using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace IntrepidBall
{
    /// La semilla que guarda las bolas y las estelas. En el mapa solo se usan las conseguidas; el resto se intuye por su silueta.
    /// Se dibuja la primera vez que se abre, así no pesa en los niveles.
    public class MenuColeccion : MonoBehaviour
    {
        static readonly Color Noche = new Color(.047f, .125f, .12f, 1f), Caja = new Color(.094f, .22f, .2f, 1f), CajaVacia = new Color(.055f, .15f, .14f, 1f),
            Oro = new Color(1f, .84f, .35f), Gris = new Color(.65f, .77f, .74f), Tinta = new Color(.08f, .16f, .13f);
        static readonly Vector2 Medio = new Vector2(.5f, .5f), Arriba = new Vector2(.5f, 1f);

        public bool Abierto { get; private set; }

        Marcador marcador;
        RectTransform boton, tapa, volver, lista, ficha, usar;
        Text aviso, cuenta, titulo, donde, texto, rotulo, nota;
        readonly RectTransform[] pestanas = new RectTransform[2];
        readonly RectTransform[] celdas = new RectTransform[Coleccion.Bolas];
        readonly RectTransform[] tarjetas = new RectTransform[Coleccion.Estelas];
        RawImage silueta, muestra;
        bool estelas;
        int elegida;
        Vector2Int pantalla;

        /// En los niveles, mientras se prueba el juego, está todo a mano.
        static bool Todas => Coleccion.TodasEnLosNiveles && Juego.Instancia.mapa == null;
        static bool Tiene(bool estela, int n) => Todas || Coleccion.Tiene(estela, n);

        public static MenuColeccion Crear(Marcador m)
        {
            var c = m.gameObject.AddComponent<MenuColeccion>();
            c.marcador = m;
            bool mapa = Juego.Instancia.mapa != null;
            // El botón: la semilla cerrada, en la esquina.
            c.boton = Imagen(m.transform, "Bolas", null, new Vector2(0f, 1f), mapa ? new Vector2(76f, -76f) : new Vector2(58f, -202f), Vector2.one * (mapa ? 124f : 88f)).rectTransform;
            Destroy(c.boton.GetComponent<Image>());
            Dibujo(c.boton, "semilla", new Rect(0f, 0f, .5f, 1f), Medio, Vector2.zero, c.boton.sizeDelta);
            c.aviso = c.Letra(c.boton, "Nuevas", new Vector2(1f, 1f), new Vector2(-10f, -12f), new Vector2(80f, 40f), mapa ? 34 : 28, TextAnchor.MiddleCenter, Oro, true);
            var o = c.aviso.gameObject.AddComponent<Outline>();
            o.effectColor = Tinta;
            o.effectDistance = Vector2.one * 2f;
            if (mapa)
            {
                Juego.Instancia.mapa.borrar.anchoredPosition = new Vector2(84f, -254f);
                m.centrar.anchoredPosition = new Vector2(84f, -184f);
            }
            c.boton.SetSiblingIndex(m.telon.transform.GetSiblingIndex());
            c.Contar();
            return c;
        }

        void Contar()
        {
            int n = Bits(Coleccion.SinVer(false)) + Bits(Coleccion.SinVer(true));
            aviso.text = n > 0 ? n.ToString() : "";
        }

        static int Bits(int b) { int n = 0; for (; b != 0; b &= b - 1) n++; return n; }

        void Update()
        {
            if (Time.frameCount % 30 == 0) Contar();
            bool cabe = !Juego.Instancia.Terminado && !Juego.Instancia.EnEscena;
            if (boton.gameObject.activeSelf != cabe) boton.gameObject.SetActive(cabe);
            if (!Abierto) return;
            if (pantalla.x != Screen.width || pantalla.y != Screen.height) Colocar();
            Mover();
        }

        // ---------- Tocar ----------

        static bool Dentro(RectTransform r, Vector2 pos) => r != null && r.gameObject.activeInHierarchy && RectTransformUtility.RectangleContainsScreenPoint(r, pos, null);

        /// Devuelve verdadero si el toque era para el menú.
        public bool Pulsar(Vector2 pos)
        {
            if (!Abierto)
            {
                if (!Dentro(boton, pos)) return false;
                Abrir();
                return true;
            }
            if (Dentro(volver, pos)) { Cerrar(); return true; }
            for (int i = 0; i < 2; i++) if (Dentro(pestanas[i], pos) && estelas != (i == 1)) { Pestana(i == 1); return true; }
            RectTransform[] r = estelas ? tarjetas : celdas;
            for (int i = 0; i < r.Length; i++) if (Dentro(r[i], pos)) { Elegir(i + 1); return true; }
            if (Dentro(usar, pos)) Usar();
            return true;
        }

        void Abrir()
        {
            if (tapa == null) Dibujar();
            Abierto = true;
            tapa.gameObject.SetActive(true);
            Time.timeScale = 0f;
            Juego.Instancia.bola.Direccion = Vector2.zero;
            Sonido.Silencio();
            Sonido.Tocar(Efecto.Cristal, .35f, 1.3f);
            Preparar();
            Colocar();
            Pestana(false);
        }

        public void Cerrar()
        {
            Abierto = false;
            tapa.gameObject.SetActive(false);
            if (escenario != null) Destroy(escenario.gameObject);
            if (foto != null) { foto.Release(); Destroy(foto); }
            Time.timeScale = 1f;
            Contar();
        }

        void Pestana(bool e)
        {
            estelas = e;
            Coleccion.DarPorVistas(e);
            for (int i = 0; i < 2; i++)
            {
                bool si = i == 1 == e;
                pestanas[i].GetComponent<Image>().color = si ? Oro : new Color(0f, 0f, 0f, .28f);
                pestanas[i].GetComponentInChildren<Text>().color = si ? Tinta : Gris;
            }
            foreach (RectTransform c in celdas) c.gameObject.SetActive(!e);
            foreach (RectTransform c in tarjetas) c.gameObject.SetActive(e);
            Elegir(Mathf.Max(1, Coleccion.Puesta(e)));
        }

        void Elegir(int n)
        {
            if (n != elegida) Sonido.Tocar(Efecto.Luz, .3f, 1.2f);
            elegida = n;
            Pintar();
            Mostrar();
        }

        void Usar()
        {
            if (!Tiene(estelas, elegida)) return;
            bool puesta = Coleccion.Puesta(estelas) == elegida;
            Coleccion.Poner(estelas, puesta ? 0 : elegida);
            Sonido.Tocar(puesta ? Efecto.Luz : Efecto.Runa, .6f, 1.2f);
            Pintar();
            Mostrar();
        }

        void Pintar()
        {
            int total = estelas ? Coleccion.Estelas : Coleccion.Bolas, mias = 0, puesta = Coleccion.Puesta(estelas);
            for (int n = 1; n <= total; n++)
            {
                if (Coleccion.Tiene(estelas, n)) mias++;
                bool tiene = Tiene(estelas, n);
                RectTransform r = (estelas ? tarjetas : celdas)[n - 1];
                r.GetComponent<Image>().color = n == elegida ? Oro : puesta == n ? new Color(.35f, .75f, .55f) : tiene ? Caja : CajaVacia;
                r.GetChild(0).GetComponent<Image>().color = tiene ? Caja : CajaVacia;
                var d = r.GetComponentInChildren<RawImage>();
                int i = n - 1;
                if (estelas)
                {
                    d.uvRect = new Rect(i % 5 / 5f, 1f - (i / 5 + (tiene ? 1 : 3)) / 4f, .2f, .25f);
                    Text t = r.GetComponentInChildren<Text>();
                    t.text = tiene ? Coleccion.Nombre(true, n) : "¿?";
                    t.color = tiene ? Color.white : Gris;
                }
                else
                {
                    d.texture = Coleccion.Cargar<Texture2D>(tiene ? "bolas" : "siluetas");
                    d.uvRect = new Rect(i % 5 / 5f, 1f - (i / 5 + 1) / 4f, .2f, .25f);
                }
            }
            cuenta.text = $"{mias}/{total}";

            bool si = Tiene(estelas, elegida), lleva = puesta == elegida;
            titulo.text = si ? Coleccion.Nombre(estelas, elegida) : "¿?";
            donde.text = estelas ? (Coleccion.Tiene(true, elegida) ? "Conseguida" : "Reto") : Coleccion.Donde(elegida);
            texto.text = estelas ? Coleccion.Cuenta(true, elegida) : si ? Coleccion.Cuenta(false, elegida) : $"«{Coleccion.Pista(elegida)}»";
            usar.gameObject.SetActive(si);
            usar.GetComponent<Image>().color = lleva ? new Color(.16f, .36f, .33f) : Oro;
            rotulo.text = lleva ? "Quitar" : estelas ? "Usar esta estela" : "Usar esta bola";
            rotulo.color = lleva ? Color.white : Tinta;
            nota.text = Todas ? "En los niveles puedes probarlas todas" : "";
        }

        // ---------- La muestra: la bola rueda en un escenario aparte ----------

        Transform escenario, rueda;
        EstelaBola rastro;
        RenderTexture foto;
        Vector3 antes;

        void Preparar()
        {
            foto = new RenderTexture(384, 384, 16);
            escenario = new GameObject("Muestra de la colección").transform;
            escenario.position = new Vector3(600f, 40f, 0f);
            var c = new GameObject("Cámara").AddComponent<Camera>();
            c.transform.SetParent(escenario, false);
            c.transform.localPosition = new Vector3(0f, 8f, -2.2f);
            c.transform.localRotation = Quaternion.Euler(74f, 0f, 0f);
            c.orthographic = true;
            c.orthographicSize = 1.4f;
            c.farClipPlane = 20f;
            c.clearFlags = CameraClearFlags.SolidColor;
            c.backgroundColor = new Color(.075f, .19f, .17f);
            c.targetTexture = foto;
            muestra.texture = foto;
        }

        void Mostrar()
        {
            bool si = Tiene(estelas, elegida);
            muestra.gameObject.SetActive(si);
            silueta.gameObject.SetActive(!si);
            if (rueda != null) Destroy(rueda.gameObject);
            rueda = null;
            int i = elegida - 1;
            if (!si)
            {
                silueta.texture = Coleccion.Cargar<Texture2D>(estelas ? "estelas" : "siluetas");
                silueta.uvRect = new Rect(i % 5 / 5f, 1f - (i / 5 + (estelas ? 3 : 1)) / 4f, .2f, .25f);
                return;
            }
            rueda = new GameObject("Bola").transform;
            rueda.SetParent(escenario, false);
            rueda.localPosition = antes = Sitio(Time.unscaledTime);
            int b = estelas ? Coleccion.Puesta(false) : elegida, e = estelas ? elegida : Coleccion.Puesta(true);
            var forma = new GameObject("Forma").transform;
            forma.SetParent(rueda, false);
            if (b > 0) Coleccion.Modelo(b, forma, true);
            else
            {
                Transform o = Instantiate(Juego.Instancia.bola.visual.GetComponentInChildren<Renderer>(true).gameObject, forma).transform;
                o.gameObject.SetActive(true);
                o.localPosition = Vector3.zero;
            }
            if (e > 0) rastro = EstelaBola.Crear(e, rueda, true);
        }

        static Vector3 Sitio(float t) => new Vector3(Mathf.Sin(t * 1.9f) * .62f, 0f, Mathf.Sin(t * .95f) * .7f);

        void Mover()
        {
            if (rueda == null) return;
            Vector3 p = Sitio(Time.unscaledTime), d = p - antes;
            antes = p;
            rueda.localPosition = p;
            if (d.sqrMagnitude > 1e-8f) rueda.GetChild(0).Rotate(Vector3.Cross(Vector3.up, d.normalized), d.magnitude / Bola.Radio * Mathf.Rad2Deg, Space.World);
        }

        // ---------- Dibujo ----------

        void Colocar()
        {
            pantalla = new Vector2Int(Screen.width, Screen.height);
            Vector2 s = ((RectTransform)marcador.transform).rect.size;
            bool alto = s.y > s.x * 1.2f;
            // De pie: lista arriba y ficha debajo. En pantalla ancha, una al lado de la otra.
            float k = alto ? Mathf.Min(1f, s.y / 1290f, s.x / 700f) : Mathf.Min(s.y / 900f, s.x / 1400f);
            float sobra = Mathf.Clamp((s.y - 1290f * k) * .4f, 0f, 110f);
            lista.localScale = ficha.localScale = Vector3.one * k;
            lista.anchoredPosition = alto ? new Vector2(0f, s.y / 2f - 28f * k - sobra) : new Vector2(-350f * k, 435f * k);
            ficha.anchoredPosition = alto ? new Vector2(0f, Mathf.Max(-s.y / 2f + 22f, s.y / 2f - 1290f * k - sobra)) : new Vector2(350f * k, -270f * k);
        }

        void Dibujar()
        {
            tapa = Imagen(marcador.transform, "Colección", null, Medio, Vector2.zero, Vector2.zero).rectTransform;
            tapa.anchorMin = Vector2.zero;
            tapa.anchorMax = Vector2.one;
            tapa.GetComponent<Image>().color = Noche;
            tapa.SetSiblingIndex(marcador.telon.transform.GetSiblingIndex());

            lista = Marco("Lista", 690f, 880f, 1f);
            volver = Boton(lista, "Volver", new Vector2(0f, 1f), new Vector2(92f, -44f), new Vector2(168f, 72f), Caja, Color.white, 28);
            Dibujo(lista, "semilla", new Rect(.5f, 0f, .5f, 1f), Arriba, new Vector2(0f, -50f), Vector2.one * 116f);
            cuenta = Letra(lista, "Cuenta", new Vector2(1f, 1f), new Vector2(-82f, -44f), new Vector2(150f, 60f), 36, TextAnchor.MiddleRight, Oro, true);
            for (int i = 0; i < 2; i++) pestanas[i] = Boton(lista, i == 0 ? "Bolas" : "Estelas", Arriba, new Vector2(i == 0 ? -170f : 170f, -150f), new Vector2(328f, 66f), Caja, Color.white, 30);
            for (int i = 0; i < celdas.Length; i++)
            {
                celdas[i] = Celda(new Vector2((i % 4 - 1.5f) * 170f, -262f - i / 4 * 136f), new Vector2(160f, 128f));
                Dibujo(celdas[i], "bolas", new Rect(0f, 0f, .2f, .25f), Medio, Vector2.zero, Vector2.one * 122f);
            }
            for (int i = 0; i < tarjetas.Length; i++)
            {
                tarjetas[i] = Celda(new Vector2((i % 2 - .5f) * 340f, -262f - i / 2 * 136f), new Vector2(330f, 128f));
                Dibujo(tarjetas[i], "estelas", new Rect(0f, 0f, .2f, .25f), new Vector2(0f, .5f), new Vector2(82f, 0f), new Vector2(148f, 112f));
                Letra(tarjetas[i], "Nombre", new Vector2(1f, .5f), new Vector2(-86f, 0f), new Vector2(156f, 110f), 25, TextAnchor.MiddleLeft, Color.white, true);
            }

            ficha = Marco("Ficha", 690f, 356f, 0f);
            Image f = Imagen(ficha, "Fondo", Panel, Medio, Vector2.zero, new Vector2(690f, 356f));
            f.color = new Color(.03f, .085f, .085f);
            muestra = Dibujo(ficha, null, new Rect(0f, 0f, 1f, 1f), new Vector2(0f, .5f), new Vector2(172f, 0f), Vector2.one * 312f);
            silueta = Dibujo(ficha, "siluetas", new Rect(0f, 0f, .2f, .25f), new Vector2(0f, .5f), new Vector2(172f, 0f), Vector2.one * 236f);
            var ar = new Vector2(0f, 1f);
            titulo = Letra(ficha, "Nombre", ar, new Vector2(510f, -48f), new Vector2(336f, 56f), 36, TextAnchor.MiddleLeft, Color.white, true);
            donde = Letra(ficha, "Dónde", ar, new Vector2(510f, -92f), new Vector2(336f, 34f), 23, TextAnchor.MiddleLeft, Oro, false);
            texto = Letra(ficha, "Texto", ar, new Vector2(510f, -164f), new Vector2(336f, 104f), 24, TextAnchor.UpperLeft, Gris, false);
            usar = Boton(ficha, "Usar", ar, new Vector2(506f, -262f), new Vector2(328f, 84f), Oro, Tinta, 28);
            rotulo = usar.GetComponentInChildren<Text>();
            nota = Letra(ficha, "Nota", ar, new Vector2(506f, -326f), new Vector2(340f, 30f), 18, TextAnchor.MiddleCenter, Gris, false);
        }

        RectTransform Marco(string nombre, float ancho, float alto, float pivote)
        {
            var r = new GameObject(nombre, typeof(RectTransform)).GetComponent<RectTransform>();
            r.SetParent(tapa, false);
            r.sizeDelta = new Vector2(ancho, alto);
            r.pivot = new Vector2(.5f, pivote);
            return r;
        }

        /// Un marco fino que se ilumina al elegirla y la caja de dentro.
        RectTransform Celda(Vector2 pos, Vector2 tam)
        {
            Image b = Imagen(lista, "Hueco", Panel, Arriba, pos, tam);
            b.pixelsPerUnitMultiplier = 1.6f;
            Image d = Imagen(b.transform, "Caja", Panel, Medio, Vector2.zero, tam - Vector2.one * 8f);
            d.pixelsPerUnitMultiplier = 1.8f;
            return b.rectTransform;
        }

        // El panel redondeado y la letra son los mismos del resto del juego.
        Sprite Panel => marcador.sonido.GetComponent<Image>().sprite;

        static Image Imagen(Transform padre, string nombre, Sprite s, Vector2 ancla, Vector2 pos, Vector2 tam)
        {
            var im = new GameObject(nombre).AddComponent<Image>();
            im.transform.SetParent(padre, false);
            im.sprite = s;
            im.raycastTarget = false;
            if (s != null) im.type = Image.Type.Sliced;
            Poner(im.rectTransform, ancla, pos, tam);
            return im;
        }

        static void Poner(RectTransform r, Vector2 ancla, Vector2 pos, Vector2 tam)
        {
            r.anchorMin = r.anchorMax = ancla;
            r.anchoredPosition = pos;
            r.sizeDelta = tam;
        }

        static RawImage Dibujo(Transform padre, string textura, Rect trozo, Vector2 ancla, Vector2 pos, Vector2 tam)
        {
            var im = new GameObject("Dibujo").AddComponent<RawImage>();
            im.transform.SetParent(padre, false);
            im.raycastTarget = false;
            if (textura != null) im.texture = Coleccion.Cargar<Texture2D>(textura);
            im.uvRect = trozo;
            Poner(im.rectTransform, ancla, pos, tam);
            return im;
        }

        RectTransform Boton(Transform padre, string palabra, Vector2 ancla, Vector2 pos, Vector2 tam, Color fondo, Color letra, int cuerpo)
        {
            Image b = Imagen(padre, palabra, Panel, ancla, pos, tam);
            b.color = fondo;
            Letra(b.transform, "Texto", Medio, Vector2.zero, tam, cuerpo, TextAnchor.MiddleCenter, letra, true).text = palabra;
            return b.rectTransform;
        }

        Text Letra(Transform padre, string nombre, Vector2 ancla, Vector2 pos, Vector2 tam, int cuerpo, TextAnchor alinea, Color c, bool gorda)
        {
            var t = new GameObject(nombre).AddComponent<Text>();
            t.transform.SetParent(padre, false);
            t.font = marcador.aviso.font;
            t.fontSize = cuerpo;
            t.alignment = alinea;
            t.color = c;
            t.raycastTarget = false;
            if (gorda) t.fontStyle = FontStyle.Bold;
            Poner(t.rectTransform, ancla, pos, tam);
            return t;
        }
    }
}

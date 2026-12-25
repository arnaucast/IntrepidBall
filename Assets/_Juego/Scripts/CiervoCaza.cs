using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace IntrepidBall
{
    /// El ciervo te da caza: sigue tu rastro de savia, avisa, embiste en línea recta y,
    /// si le has puesto un tronco delante, se le enganchan las astas.
    public class CiervoCaza : MonoBehaviour
    {
        [System.Serializable]
        public class Estorbo
        {
            public Transform cosa;
            [Tooltip("Medio ancho y medio fondo")] public Vector2 medio = Vector2.one * 0.8f;
            [Tooltip("Se rompe con la embestida y abre el paso. Si no, se queda enganchado")] public bool rompe;
        }

        public enum Fase { Dormido, Sigue, Avisa, Embiste, Enganchado, Quieto }

        public Ciervo ciervo;
        [Tooltip("Por dónde se mueve (x, z)")] public Rect zona;
        [Tooltip("Metro en el que lo despiertas")] public float despierta;
        public float velocidad = 4.2f, embestida = 13f, vista = 7f;
        public float segundosAviso = 0.8f, segundosEnganchado = 3f, descanso = 1.3f;
        public List<Estorbo> estorbos = new List<Estorbo>();
        [Tooltip("Franja del suelo que avisa de por dónde va a embestir")] public Transform franja;
        [Tooltip("Lo que se rodea para calmarlo")] public Reseco corazon;
        [Tooltip("Por dónde se va cuando acaba")] public Vector3[] huida = new Vector3[0];
        [Tooltip("Al romper la barrera se marcha")] public bool seVaAlRomper = true;
        [Tooltip("Aro de rayas que dice: rodéalo")] public Transform guia;
        [Tooltip("Al rodearlo: zarza que se abre")] public Transform abre;

        public Fase Estado { get; private set; }
        public bool Acabado { get; private set; }
        /// Lo que hace el jefe cuando una embestida falla o se engancha.
        public System.Action AlFallar, AlEnganchar;

        Vector3 casa, rumbo;
        float hasta, listo, corrido, dudas;
        Quaternion giroCasa;

        void Start()
        {
            casa = ciervo.transform.position;
            giroCasa = ciervo.transform.rotation;
            franja.gameObject.SetActive(false);
            corazon.cerrado = true;
            if (abre != null) corazon.AlCurar = () => StartCoroutine(Reconocer());
        }

        public void Poner(Fase f, float segundos = 0f)
        {
            Estado = f;
            hasta = Time.time + segundos;
            corazon.cerrado = f != Fase.Enganchado;
            franja.gameObject.SetActive(f == Fase.Avisa);
            ciervo.Agacha = f == Fase.Avisa || f == Fase.Enganchado ? 1f : 0f;
        }

        public void Volver()
        {
            StopAllCoroutines();
            ciervo.transform.SetPositionAndRotation(casa, giroCasa);
            Poner(Fase.Dormido);
        }

        static float Plano(Vector3 a, Vector3 b) => new Vector2(a.x - b.x, a.z - b.z).magnitude;

        Vector3 Dentro(Vector3 p) => new Vector3(Mathf.Clamp(p.x, zona.xMin, zona.xMax), casa.y, Mathf.Clamp(p.z, zona.yMin, zona.yMax));

        void Update()
        {
            Juego j = Juego.Instancia;
            if (guia != null)
            {
                bool rodear = !Acabado && Estado == Fase.Enganchado && !corazon.cerrado;
                if (rodear) dudas += Time.deltaTime; // solo ayuda si ya se te ha escapado una vez
                guia.gameObject.SetActive(rodear && dudas > segundosEnganchado);
                guia.SetPositionAndRotation(ciervo.transform.position + Vector3.up * 0.1f, Quaternion.Euler(0f, Time.time * 70f, 0f));
            }
            if (Acabado || j.Terminado) return;
            if (j.Muriendo) { if (Estado != Fase.Dormido) Volver(); return; }
            Vector3 b = j.bola.transform.position, c = ciervo.transform.position;
            float lejos = Plano(b, c);
            bool cerca = Mathf.Abs(b.y - casa.y) < 2.2f;
            ciervo.Mira = Estado == Fase.Embiste || Estado == Fase.Enganchado ? null : b;
            if (Estado != Fase.Dormido && cerca && lejos < 14f) Sonido.Tensar();
            switch (Estado)
            {
                case Fase.Dormido:
                    if (b.z < despierta || !cerca) return;
                    ciervo.Bramar();
                    listo = Time.time + 1.2f;
                    Poner(Fase.Sigue);
                    break;
                case Fase.Sigue:
                    ciervo.Ir(Dentro(Esquivar(c, Olfatear(c, b))), velocidad);
                    if (cerca && lejos < vista && Time.time > listo) { Poner(Fase.Avisa, segundosAviso); ciervo.Bramar(0.7f); }
                    else if (cerca && lejos < 1.3f) { j.Golpe(c); listo = Time.time + descanso; Poner(Fase.Quieto, 0.9f); }
                    break;
                case Fase.Avisa:
                    // Apunta hasta el último momento: ahí es cuando hay que apartarse.
                    if (hasta - Time.time > 0.25f) { rumbo = b - c; rumbo.y = 0f; rumbo.Normalize(); }
                    ciervo.Girar(rumbo, 16f);
                    franja.SetPositionAndRotation(c + Vector3.up * 0.08f + rumbo * 6f, Quaternion.LookRotation(rumbo));
                    if (Time.time > hasta) { corrido = 0f; Poner(Fase.Embiste); }
                    break;
                case Fase.Embiste:
                    Embestir(j, b, c, cerca);
                    break;
                case Fase.Enganchado:
                    ciervo.transform.rotation = Quaternion.LookRotation(rumbo) * Quaternion.Euler(0f, Mathf.Sin(Time.time * 17f) * 5f, 0f);
                    if (Time.time > hasta) { listo = Time.time + descanso; Poner(Fase.Sigue); ciervo.Bramar(0.6f); }
                    break;
                case Fase.Quieto:
                    ciervo.Girar(b - c, 3f);
                    if (Time.time > hasta) Poner(Fase.Sigue);
                    break;
            }
        }

        /// Sigue tu rastro hacia lo más nuevo. Si no hay, va hacia ti.
        Vector3 Olfatear(Vector3 c, Vector3 b)
        {
            List<Vector3> r = Juego.Instancia.savia.Puntos;
            int mejor = -1;
            float menos = 99f;
            for (int i = 0; i < r.Count; i++)
            {
                if (Mathf.Abs(r[i].y - casa.y) > 1f) continue;
                float d = Plano(r[i], c);
                if (d < 1.4f) { mejor = i; menos = 0f; } // lo más nuevo que tiene al lado
                else if (d < menos) { menos = d; mejor = i; }
            }
            if (mejor < 0 || mejor > r.Count - 5) return b;
            return r[Mathf.Min(r.Count - 1, menos == 0f ? mejor + 4 : mejor)];
        }

        /// Andando rodea los troncos: solo se engancha si embiste.
        Vector3 Esquivar(Vector3 c, Vector3 meta)
        {
            foreach (Estorbo e in estorbos)
            {
                if (e.cosa == null || !e.cosa.gameObject.activeInHierarchy) continue;
                Vector3 d = c - e.cosa.position; d.y = 0f;
                float lim = e.medio.magnitude + 0.9f;
                if (!e.rompe && d.magnitude < lim && Vector3.Dot(meta - c, d) < 0f) return c + (d.normalized * 0.6f + Vector3.Cross(Vector3.up, d).normalized) * 2f;
            }
            return meta;
        }

        void Embestir(Juego j, Vector3 b, Vector3 c, bool cerca)
        {
            float paso = embestida * Time.deltaTime;
            corrido += paso;
            Vector3 p = c + rumbo * paso;
            ciervo.transform.position = p;
            ciervo.Girar(rumbo, 20f);
            Vector3 morro = p + rumbo * 1.5f;
            if (cerca && Plano(b, p + rumbo * 0.8f) < 1.35f && b.y < casa.y + 2f) { StartCoroutine(ciervo.Cornada()); j.Golpe(p, 9f); }
            foreach (Estorbo e in estorbos)
            {
                if (e.cosa == null || !e.cosa.gameObject.activeInHierarchy) continue;
                Vector3 d = morro - e.cosa.position;
                if (Mathf.Abs(d.x) > e.medio.x + 0.35f || Mathf.Abs(d.z) > e.medio.y + 0.35f) continue;
                j.camara.Temblar(0.5f);
                if (e.rompe)
                {
                    StartCoroutine(ciervo.Cornada());
                    j.StartCoroutine(Romper(e.cosa));
                    estorbos.Remove(e);
                    if (seVaAlRomper) { Acabado = true; franja.gameObject.SetActive(false); StartCoroutine(Irse()); }
                    else { zona.yMax += 5f; listo = Time.time + 2f; Poner(Fase.Quieto, 1.4f); }
                    return;
                }
                Sonido.TocarEn(Efecto.Derrumbe, p, 0.7f, 1.4f);
                Poner(Fase.Enganchado, segundosEnganchado);
                AlEnganchar?.Invoke();
                return;
            }
            if (corrido < 12f && zona.Contains(new Vector2(p.x + rumbo.x * 0.5f, p.z + rumbo.z * 0.5f))) return;
            ciervo.transform.position = Dentro(p);
            listo = Time.time + descanso;
            Poner(Fase.Quieto, 0.7f);
            AlFallar?.Invoke();
        }

        static IEnumerator Romper(Transform g)
        {
            Sonido.TocarEn(Efecto.Derrumbe, g.position, 0.9f, 1.1f);
            foreach (Collider c in g.GetComponentsInChildren<Collider>()) c.enabled = false;
            var pies = new Vector3[g.childCount];
            for (int i = 0; i < pies.Length; i++) pies[i] = g.GetChild(i).localPosition;
            for (float t = 0f; t < 1f; t += Time.deltaTime / 0.8f)
            {
                for (int i = 0; i < pies.Length; i++)
                {
                    Transform h = g.GetChild(i);
                    h.localPosition = pies[i] + new Vector3((i % 2 * 2 - 1) * 4f * t, 5f * t - 8f * t * t, (3f + i % 3 * 2f) * t);
                    h.Rotate(320f * Time.deltaTime, 90f * Time.deltaTime, 0f, Space.World);
                    h.localScale = Vector3.one * (1f - t * t);
                }
                yield return null;
            }
            g.gameObject.SetActive(false);
        }

        IEnumerator Irse()
        {
            ciervo.Mira = null;
            ciervo.Agacha = 0f;
            foreach (Vector3 p in huida) while (!ciervo.Ir(p, 9f)) yield return null;
            ciervo.gameObject.SetActive(false);
        }

        /// Un segundo te reconoce. Luego la zarza le puede y se lo lleva.
        IEnumerator Reconocer()
        {
            Acabado = true;
            franja.gameObject.SetActive(false);
            ciervo.Agacha = 0f;
            ciervo.Enfermar(1);
            for (float t = 0f; t < 1.8f; t += Time.deltaTime)
            {
                Vector3 b = Juego.Instancia.bola.transform.position;
                ciervo.Mira = b;
                ciervo.Girar(b - ciervo.transform.position, 4f);
                ciervo.Agacha = t > 0.7f ? 0.7f : 0f;
                yield return null;
            }
            ciervo.Agacha = 0f;
            ciervo.Bramar();
            StartCoroutine(ciervo.Encabritarse());
            yield return ciervo.Empeorar(0.6f);
            yield return ciervo.Empeorar(0.6f);
            StartCoroutine(Irse());
            yield return EtapaSavia.Retirar(abre);
        }
    }
}

using UnityEngine;

namespace IntrepidBall
{
    /// Tronco que flota y lleva encima a la bola.
    /// En cadena: cruza el río una y otra vez.
    /// Balsa: sale cuando te subes, sigue las curvas del río y se va hacia el lado donde te pones.
    [RequireComponent(typeof(Rigidbody))]
    public class Tronco : MonoBehaviour
    {
        public float velocidad = 1.4f;
        [Tooltip("En cadena: al llegar a esta x vuelve a la otra punta")] public float limite = 12f;
        [Tooltip("Balsa: puntos por los que pasa. Vacío = tronco en cadena")] public Vector3[] camino = new Vector3[0];
        [Tooltip("Balsa: segundos encima antes de salir")] public float arranque = 0.5f;
        [Tooltip("Balsa: metros que se puede apartar del centro del río")] public float desvioMaximo = 1.7f;
        [Tooltip("Balsa: rocas del río. Chocar la frena y la aparta, nada más")] public Vector3[] rocas = new Vector3[0];
        [Tooltip("Balsa: por dónde llega otra si te has caído, y por dónde se va la que dejaste")] public Vector3[] llegada = new Vector3[0], salida = new Vector3[0];
        [Tooltip("Balsa: lo que se inclina con tu peso")] public Transform visual;

        Rigidbody cuerpo;
        float hundido, encima, abandonada, avance, marcha, largo;
        Vector3 inicio, lineal;
        float giro; // radianes por segundo
        bool pisado;
        float peso, desvio, lateral; // -1 a 1 según dónde estés; metros y metros por segundo hacia la derecha
        int ultimaRoca = -1;

        void Awake()
        {
            cuerpo = GetComponent<Rigidbody>();
            inicio = transform.position;
            for (int i = 1; i < camino.Length; i++) largo += Vector3.Distance(camino[i - 1], camino[i]);
        }

        /// Velocidad del punto del tronco que pisa la bola, contando el giro.
        public Vector3 VelocidadEn(Vector3 p)
        {
            Vector3 r = p - cuerpo.position;
            return lineal + new Vector3(r.z, 0f, -r.x) * giro;
        }

        /// Lo llama la bola en cada paso mientras está encima.
        public void Pisar(Vector3 p)
        {
            pisado = true;
            peso = Mathf.Clamp(ALocal(p).x / 1.1f, -1f, 1f);
        }

        public Vector3 ALocal(Vector3 p) => Quaternion.Inverse(cuerpo.rotation) * (p - cuerpo.position);
        public Vector3 AMundo(Vector3 l) => cuerpo.position + cuerpo.rotation * l;

        void FixedUpdate()
        {
            float dt = Time.fixedDeltaTime;
            // Se hunde un poco con tu peso y se balancea: así se nota que flota.
            hundido = Mathf.MoveTowards(hundido, pisado ? 0.1f : 0f, dt * 0.6f);
            float y = inicio.y - hundido + Mathf.Sin(Time.time * 1.6f + inicio.z) * 0.03f;
            Vector3 antes = cuerpo.position, p = antes;
            if (camino.Length == 0)
            {
                p.x += velocidad * dt;
                lineal = Vector3.right * velocidad;
                if (Mathf.Abs(p.x) > limite && p.x * velocidad > 0f)
                {
                    p = new Vector3(-Mathf.Sign(velocidad) * limite, y, p.z);
                    transform.position = p; // vuelve de golpe, tapado por los árboles
                    cuerpo.position = p;
                }
                else cuerpo.MovePosition(new Vector3(p.x, y, p.z));
                pisado = false;
                return;
            }

            encima = pisado ? encima + dt : 0f;
            abandonada = pisado ? 0f : abandonada + dt;
            if (viniendo >= 0f) { Venir(dt); return; }
            Bola quien = Juego.Instancia.bola;
            // Donde la dejas se queda. Solo si te has caído y estás otra vez en la orilla de salida viene otra por el río.
            if (!pisado && abandonada > 0.4f && avance > 0f && quien.EnSuelo && quien.transform.position.z < camino[0].z)
            {
                StartCoroutine(Perderse(Instantiate(visual.gameObject, visual.position, visual.rotation).transform, avance));
                avance = marcha = desvio = lateral = 0f;
                ultimaRoca = -1;
                viniendo = 0f;
                transform.position = llegada[0];
                cuerpo.position = llegada[0];
                lineal = Vector3.zero;
                giro = 0f;
                return;
            }
            bool sigue = avance < largo && (avance > 0f || encima > arranque);
            // Arranca y frena con suavidad.
            float tope = Mathf.Min(velocidad, Mathf.Sqrt(2f * 1.6f * Mathf.Max(0f, largo - avance)) + 0.05f);
            marcha = sigue ? Mathf.Min(marcha + 1.4f * dt, tope) : 0f;

            // Tu peso la lleva a un lado. En los embarcaderos vuelve sola al centro.
            if (!pisado) peso = 0f;
            lateral = Mathf.MoveTowards(lateral, sigue ? peso * 2.3f : 0f, 5f * dt);
            for (int i = 0; i < rocas.Length; i++)
            {
                Vector3 r = ALocal(rocas[i]);
                if (Mathf.Abs(r.z) > 2.8f || Mathf.Abs(r.x) > 2.45f) continue;
                lateral = r.x > 0f ? -2.6f : 2.6f;
                marcha = Mathf.Min(marcha, 1f);
                if (ultimaRoca == i) continue;
                ultimaRoca = i;
                Sonido.Tocar(Efecto.Golpe, 0.5f, 0.8f);
            }
            avance = Mathf.Min(largo, avance + marcha * dt);
            float cabe = desvioMaximo * Mathf.Clamp01(Mathf.Min(avance / 4f, (largo - avance) / 6f));
            desvio = Mathf.Clamp(desvio + lateral * dt, -cabe, cabe);
            Punto(avance, out Vector3 destino, out Quaternion rot);
            destino += rot * Vector3.right * desvio;
            if (visual != null) visual.localRotation = Quaternion.Slerp(visual.localRotation, Quaternion.Euler(0f, 0f, -4f * peso), 6f * dt);
            destino.y = y;
            Vector3 mov = (destino - antes) / dt;
            lineal = new Vector3(mov.x, 0f, mov.z);
            giro = Mathf.DeltaAngle(cuerpo.rotation.eulerAngles.y, rot.eulerAngles.y) * Mathf.Deg2Rad / dt;
            cuerpo.MovePosition(destino);
            cuerpo.MoveRotation(rot);
            pisado = false;
        }

        float viniendo = -1f;

        /// Otra balsa baja por el río y se arrima al embarcadero.
        void Venir(float dt)
        {
            viniendo = Mathf.Min(1f, viniendo + dt / 2.6f);
            float k = 1f - (1f - viniendo) * (1f - viniendo);
            Vector3 antes = cuerpo.position, p = En(llegada, k * Largo(llegada));
            Punto(0f, out _, out Quaternion g);
            p.y = inicio.y - hundido + Mathf.Sin(Time.time * 1.6f + inicio.z) * 0.03f;
            lineal = new Vector3(p.x - antes.x, 0f, p.z - antes.z) / dt;
            giro = 0f;
            cuerpo.MovePosition(p);
            cuerpo.MoveRotation(Quaternion.Euler(0f, 50f * (1f - k), 0f) * g);
            pisado = false;
            if (viniendo >= 1f) viniendo = -1f;
        }

        /// La que dejaste sigue río abajo hasta perderse.
        System.Collections.IEnumerator Perderse(Transform t, float s)
        {
            float fin = Largo(camino), total = fin + Largo(salida);
            for (; s < total; s += velocidad * Time.deltaTime)
            {
                Vector3 p = s < fin ? En(camino, s) : En(salida, s - fin), d = p - t.position;
                p.y = t.position.y;
                d.y = 0f;
                t.position = Vector3.MoveTowards(t.position, p, velocidad * 2f * Time.deltaTime);
                if (d.sqrMagnitude > 0.0001f) t.rotation = Quaternion.Slerp(t.rotation, Quaternion.LookRotation(d), 2f * Time.deltaTime);
                yield return null;
            }
            Destroy(t.gameObject);
        }

        static float Largo(Vector3[] l)
        {
            float r = 0f;
            for (int i = 1; i < l.Length; i++) r += Vector3.Distance(l[i - 1], l[i]);
            return r;
        }

        void Punto(float s, out Vector3 p, out Quaternion q)
        {
            p = En(s);
            Vector3 d = En(Mathf.Min(largo, s + 1.5f)) - En(Mathf.Max(0f, s - 1.5f));
            d.y = 0f;
            q = Quaternion.LookRotation(d);
        }

        Vector3 En(float s) => En(camino, s);

        static Vector3 En(Vector3[] camino, float s)
        {
            for (int i = 1; i < camino.Length; i++)
            {
                float l = Vector3.Distance(camino[i - 1], camino[i]);
                if (s <= l) return Vector3.Lerp(camino[i - 1], camino[i], s / l);
                s -= l;
            }
            return camino[camino.Length - 1];
        }
    }
}

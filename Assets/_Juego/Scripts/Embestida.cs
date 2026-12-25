using System.Collections;
using UnityEngine;

namespace IntrepidBall
{
    /// El final de las copas: el ciervo te persigue por la gran rama, duda al alcanzarte
    /// y, cuando saltas al vacío, corre a tu lado derribando árboles.
    public class Embestida : MonoBehaviour
    {
        public Ciervo ciervo;
        [Tooltip("La gran rama, por la que te persigue")] public Vector3[] rama;
        [Tooltip("La rama de al lado, por la que corre mientras vuelas")] public Vector3[] carril;
        [Tooltip("Metro en el que aparece y metro donde se acaba la rama")] public float despierta, borde;
        public Derribo[] arboles;
        public float velocidad = 7.4f;

        enum Fase { Oculto, Persigue, Duda, Carril }
        Fase fase;
        float cambia, z;
        bool dudo, moria;
        int arbol;

        void Start() => ciervo.gameObject.SetActive(false);

        static Vector3 En(Vector3[] l, float z)
        {
            int i = 1;
            while (i < l.Length - 1 && z > l[i].z) i++;
            return Vector3.Lerp(l[i - 1], l[i], Mathf.InverseLerp(l[i - 1].z, l[i].z, z));
        }

        void Salir(Fase f, float metro)
        {
            fase = f;
            z = metro;
            dudo = false;
            cambia = Time.time;
            ciervo.transform.SetPositionAndRotation(En(f == Fase.Carril ? carril : rama, z), Quaternion.identity);
            ciervo.gameObject.SetActive(true);
            ciervo.Bramar();
        }

        void Update()
        {
            Juego j = Juego.Instancia;
            if (j.Muriendo) { moria = true; return; }
            if (moria)
            {
                moria = false;
                fase = Fase.Oculto;
                arbol = 0;
                ciervo.gameObject.SetActive(false);
                foreach (Derribo d in arboles) d.Levantar();
            }
            Vector3 b = j.bola.transform.position;
            float dt = Time.deltaTime, ultimo = carril[carril.Length - 1].z;
            if (b.z < despierta) return;
            Sonido.Tensar();
            if (b.z > borde && fase != Fase.Carril)
            {
                if (fase == Fase.Oculto) Salir(Fase.Carril, Mathf.Max(carril[0].z, b.z - 8f));
                else { fase = Fase.Carril; z = Mathf.Max(carril[0].z, ciervo.transform.position.z); }
            }
            else if (fase == Fase.Oculto) Salir(Fase.Persigue, Mathf.Max(rama[0].z, b.z - 9f));

            ciervo.Mira = b;
            float lejos = b.z - z;
            switch (fase)
            {
                case Fase.Persigue:
                    ciervo.Agacha = lejos < 5f ? 0.8f : 0f;
                    z = Mathf.Min(borde - 0.6f, z + (lejos > 6f ? velocidad + 1.4f : velocidad) * dt);
                    Andar(rama, dt);
                    // La primera vez que te alcanza, frena: algo de él todavía te conoce.
                    if (!dudo && lejos < 3.4f) Dudar(1.5f);
                    else if (lejos < 1.7f && Mathf.Abs(b.x - ciervo.transform.position.x) < 1.4f && Mathf.Abs(b.y - ciervo.transform.position.y) < 2f)
                    {
                        StartCoroutine(ciervo.Cornada());
                        j.Golpe(ciervo.transform.position);
                        Dudar(1.2f);
                    }
                    break;
                case Fase.Duda:
                    ciervo.Agacha = 0f;
                    ciervo.Girar(b - ciervo.transform.position, 5f);
                    if (Time.time > cambia) fase = Fase.Persigue;
                    break;
                case Fase.Carril:
                    ciervo.Agacha = 0f;
                    while (arbol < arboles.Length && arboles[arbol].Hecho) arbol++;
                    float meta = b.z - 3.5f;
                    if (arbol < arboles.Length && b.z > arboles[arbol].dispara - 5f) meta = arboles[arbol].transform.position.z - 1.4f;
                    z = Mathf.MoveTowards(z, Mathf.Clamp(meta, z, ultimo), 11.5f * dt);
                    Andar(carril, dt);
                    if (arbol < arboles.Length && b.z > arboles[arbol].dispara && z > arboles[arbol].transform.position.z - 2.6f)
                    {
                        StartCoroutine(ciervo.Cornada());
                        arboles[arbol].Caer();
                    }
                    break;
            }
        }

        void Dudar(float segundos)
        {
            dudo = true;
            fase = Fase.Duda;
            cambia = Time.time + segundos;
            ciervo.Bramar();
            StartCoroutine(ciervo.Encabritarse());
        }

        void Andar(Vector3[] l, float dt)
        {
            Vector3 p = En(l, z), d = p - ciervo.transform.position;
            ciervo.transform.position = (d.magnitude > 2f) ? Vector3.MoveTowards(ciervo.transform.position, p, 14f * dt) : p;
            ciervo.Girar(d.sqrMagnitude > 0.0004f ? d : Vector3.forward, 8f);
        }
    }
}

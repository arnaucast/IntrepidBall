using System.Collections;
using UnityEngine;

namespace IntrepidBall
{
    public enum PapelCiervo
    {
        Asoma, // te mira y se va
        Abre,  // te reconoce y aparta con los cuernos lo que te cierra el paso
        Final  // solo sale al terminar el nivel: las zarzas le crecen y huye
    }

    /// Apariciones cortas del ciervo. Nunca te quita el control ni te hace esperar.
    public class CiervoGuion : MonoBehaviour
    {
        public PapelCiervo papel;
        public Ciervo ciervo;
        [Tooltip("Metro del camino en el que la bola lo despierta")] public float despierta;
        [Tooltip("Por dónde se va")] public Vector3[] huida;
        public float velocidad = 5f;
        [Tooltip("Abre: lo que aparta y desde dónde lo empuja")] public Derribo estorbo;
        public Vector3 empujaDesde;

        void Start()
        {
            if (papel == PapelCiervo.Final) ciervo.gameObject.SetActive(false);
            else StartCoroutine(Vivir());
        }

        Transform Bola => Juego.Instancia.bola.transform;

        IEnumerator Vivir()
        {
            while (Bola.position.z < despierta)
            {
                if (Bola.position.z > despierta - 12f) ciervo.Mira = Bola.position;
                yield return null;
            }
            if (papel == PapelCiervo.Abre)
            {
                ciervo.Bramar(0.8f);
                while (!ciervo.Ir(empujaDesde, velocidad)) { ciervo.Mira = estorbo.transform.position; yield return null; }
                Vector3 frente = estorbo.transform.position - ciervo.transform.position;
                for (float t = 0f; t < 0.12f; t += Time.deltaTime) { ciervo.Girar(frente, 20f); yield return null; }
                StartCoroutine(ciervo.Cornada());
                yield return new WaitForSeconds(0.18f);
                estorbo.Caer();
                // Un instante cara a cara: te ha reconocido.
                for (float t = 0f; t < 1.1f; t += Time.deltaTime)
                {
                    ciervo.Mira = Bola.position;
                    ciervo.Girar(Bola.position - ciervo.transform.position, 4f);
                    ciervo.Agacha = t > 0.4f ? 0.7f : 0f;
                    yield return null;
                }
                ciervo.Agacha = 0f;
            }
            else
                for (float t = 0f; t < 0.5f; t += Time.deltaTime) { ciervo.Mira = Bola.position; yield return null; }
            yield return Huir();
        }

        IEnumerator Huir()
        {
            ciervo.Mira = null;
            foreach (Vector3 p in huida)
                while (!ciervo.Ir(p, velocidad)) yield return null;
            ciervo.gameObject.SetActive(false);
        }

        /// Al terminar el nivel: sale a verte, las zarzas le pueden y se marcha.
        public IEnumerator Despedida()
        {
            ciervo.gameObject.SetActive(true);
            for (float t = 0f; t < 0.9f; t += Time.deltaTime)
            {
                ciervo.Ir(empujaDesde, 3f);
                ciervo.Mira = Bola.position;
                yield return null;
            }
            ciervo.Bramar();
            StartCoroutine(ciervo.Encabritarse());
            yield return ciervo.Empeorar(1.3f);
            StartCoroutine(Huir());
            yield return new WaitForSeconds(0.8f);
        }
    }
}

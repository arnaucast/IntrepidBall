using UnityEngine;

namespace IntrepidBall
{
    /// Surco del suelo que se llena de luz al pasar la bola. Guía sin palabras.
    public class Veta : MonoBehaviour
    {
        public float distancia = 4.5f;
        [Tooltip("Cuánto se ve antes de encenderse")] public float apagada = 0.1f;

        static readonly int ColorBase = Shader.PropertyToID("_BaseColor");
        Renderer dibujo;
        MaterialPropertyBlock bloque;
        Color color;
        float luz, meta;

        void Awake()
        {
            dibujo = GetComponent<Renderer>();
            bloque = new MaterialPropertyBlock();
            color = dibujo.sharedMaterial.GetColor(ColorBase);
            meta = apagada;
            Pintar();
        }

        public void Encender(float fuerza) => meta = Mathf.Max(meta, fuerza);

        void Update()
        {
            if (meta < 1f && (Juego.Instancia.bola.transform.position - transform.position).sqrMagnitude < distancia * distancia) meta = 1f;
            if (Mathf.Approximately(luz, meta)) return;
            luz = Mathf.MoveTowards(luz, meta, Time.deltaTime * 1.4f);
            Pintar();
        }

        void Pintar()
        {
            Color c = color * luz;
            c.a = 1f;
            bloque.SetColor(ColorBase, c);
            dibujo.SetPropertyBlock(bloque);
        }
    }
}

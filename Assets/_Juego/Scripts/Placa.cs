using UnityEngine;

namespace IntrepidBall
{
    public class Placa : MonoBehaviour
    {
        public PuzzleOrden puzzle;
        public Renderer pintura;

        public void Pintar(Material material) => pintura.sharedMaterial = material;

        void OnTriggerEnter(Collider otro)
        {
            if (otro.TryGetComponent(out Bola _)) puzzle.Pisar(this);
        }
    }
}

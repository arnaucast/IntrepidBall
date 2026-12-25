using UnityEngine;

namespace IntrepidBall
{
    /// Barra que gira y golpea.
    [RequireComponent(typeof(Rigidbody))]
    public class Giro : MonoBehaviour
    {
        public float gradosPorSegundo = 110f;
        Rigidbody cuerpo;

        void Awake() => cuerpo = GetComponent<Rigidbody>();

        void FixedUpdate() =>
            cuerpo.MoveRotation(cuerpo.rotation * Quaternion.Euler(0f, gradosPorSegundo * Time.fixedDeltaTime, 0f));
    }
}

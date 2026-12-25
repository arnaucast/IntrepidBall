using UnityEngine;

namespace IntrepidBall
{
    /// Pájaro que aguanta contra el viento batiendo las alas: se pisa para coger altura.
    public class Ave : MonoBehaviour
    {
        public Transform alaIzquierda, alaDerecha;

        void Update()
        {
            float a = Mathf.Sin(Time.time * 15f + transform.position.z) * 38f + 8f;
            alaIzquierda.localRotation = Quaternion.Euler(0f, 0f, -a);
            alaDerecha.localRotation = Quaternion.Euler(0f, 0f, a);
        }
    }
}

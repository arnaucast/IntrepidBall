using UnityEngine;
#if UNITY_WEBGL && !UNITY_EDITOR
using System.Runtime.InteropServices;
#endif

namespace IntrepidBall
{
    public enum EstadoSensor { Esperando = 0, Funciona = 1, NoHay = 2 }

    /// Lo que cuenta la página web sobre el aparato: si es un móvil, cómo está inclinado y si está girado.
    public static class Dispositivo
    {
#if UNITY_WEBGL && !UNITY_EDITOR
        [DllImport("__Internal")] static extern int IB_Movil();
        [DllImport("__Internal")] static extern int IB_Estado();
        [DllImport("__Internal")] static extern int IB_Girado();
        [DllImport("__Internal")] static extern float IB_GravedadX();
        [DllImport("__Internal")] static extern float IB_GravedadY();
        [DllImport("__Internal")] static extern float IB_GravedadZ();
        [DllImport("__Internal")] static extern float IB_Postura(int eje);

        public static bool Movil => IB_Movil() == 1;
        public static EstadoSensor Sensor => (EstadoSensor)IB_Estado();
        public static bool Girado => IB_Girado() == 1;
        /// Hacia dónde queda el suelo visto desde el móvil. Tumbado boca arriba: (0, 0, -1).
        public static Vector3 Gravedad => new Vector3(IB_GravedadX(), IB_GravedadY(), IB_GravedadZ());
        /// Cómo está girado el móvil en el espacio, también alrededor de la vertical.
        public static Quaternion Postura => new Quaternion(IB_Postura(0), IB_Postura(1), IB_Postura(2), IB_Postura(3));
#else
        public static bool Movil => Application.isMobilePlatform;
        public static EstadoSensor Sensor => EstadoSensor.NoHay;
        public static bool Girado => false;
        public static Vector3 Gravedad => Vector3.back;
        public static Quaternion Postura => Quaternion.identity;
#endif
    }
}

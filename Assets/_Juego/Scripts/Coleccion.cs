using System.Collections.Generic;
using UnityEngine;

namespace IntrepidBall
{
    /// Las 20 bolas y las 10 estelas: qué son, cómo se consiguen y cuáles llevas puestas. El 0 es siempre la de toda la vida.
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
    public static class Coleccion
    {
        /// Mientras se prueba el juego, dentro de los niveles están todas disponibles. En la versión final: false.
        public const bool TodasEnLosNiveles = true;

        public const int Bolas = 20, Estelas = 10;

        static readonly (string nombre, string cuenta, string pista, string suena)[] bolas =
        {
            ("Castaña", "Un erizo entreabierto, con la castaña brillando dentro.", "Pincha por fuera y es dulce por dentro.", "ramas"),
            ("Diente de león", "Hilos y vilanos: casi todo es aire.", "Pide un deseo y sopla.", "lana"),
            ("Nido", "Ramas trenzadas y un huevo dentro.", "Alguien lo tejió rama a rama y dejó dentro un secreto azul.", "ramas"),
            ("Cochinilla", "El bicho que se hace bola, placa a placa.", "Si la tocas, se cierra.", "piedra"),
            ("Copo de nieve", "Un cristal de hielo en tres dimensiones.", "No hay dos iguales, y ninguno dura.", "cristal"),
            ("Cascabel", "Metal con una ranura, y dentro baila una bolita.", "Nunca llega sin avisar.", "cascabel"),
            ("Ovillo", "Lana enrollada, con el cabo suelto.", "Tira de la punta y desaparece.", "lana"),
            ("Rodamiento", "La pieza que hace girar unos patines.", "Un aro lleno de bolas.", "metal"),
            ("Rosa del desierto", "Flor de láminas de yeso.", "Una flor que nadie ha regado.", "piedra"),
            ("Cactus", "Costillas, púas y una flor arriba.", "Bebe una vez al año y aun así florece.", "lana"),
            ("Amonite", "Una concha fósil irisada.", "El mar estuvo aquí, y dejó su espiral.", "piedra"),
            ("Saturno", "Un planeta con su anillo.", "Lleva puesto lo que otros llevan en el dedo.", "metal"),
            ("Esfera armilar", "Los aros con los que se estudiaba el cielo.", "El cielo entero, en aros de bronce.", "metal"),
            ("Marfil calado", "Esferas talladas una dentro de otra.", "Una dentro de otra, dentro de otra.", "piedra"),
            ("Dodecaedro romano", "Bronce de hace 1.800 años.", "Doce caras. Nadie sabe para qué servía.", "metal"),
            ("Pelota de ratán", "Tiras trenzadas y huecos.", "Se juega con los pies y casi no pesa.", "ramas"),
            ("Geoda", "Piedra por fuera, amatista por dentro.", "Parece una piedra cualquiera, hasta que se parte.", "piedra"),
            ("Fulereno", "Una molécula de 60 átomos de carbono.", "Sesenta átomos cogidos de la mano.", "cristal"),
            ("Bola de espejos", "Destella al rodar.", "Donde ella gira, la gente baila.", "cristal"),
            ("Corazón de lava", "Roca agrietada con el fuego debajo.", "Late muy abajo, detrás de una puerta con diez huecos.", "piedra"),
        };

        static readonly (string nombre, string reto)[] estelas =
        {
            ("Hojas al viento", "Las tres estrellas en los tres niveles del Bosque"),
            ("Luciérnagas", "Todas las luces de «La luz dormida»"),
            ("Plumas", "Cruza la bandada de «Las copas» sin que te toquen"),
            ("Escarcha", "Pasa un nivel de Nieve sin frenar nunca"),
            ("Remolino de arena", "Encuentra el oasis escondido del Desierto"),
            ("Runas", "Resuelve el puzzle oculto de las Ruinas"),
            ("Prisma", "Une los siete rayos en Cristal"),
            ("Brasas", "Abre la puerta de fuego con 10 gemas"),
            ("Mariposas", "Libera al ciervo sin perder el escudo"),
            ("Cometa", "Consigue diez estrellas rubí"),
        };

        public static string Nombre(bool estela, int n) => estela ? estelas[n - 1].nombre : bolas[n - 1].nombre;
        public static string Cuenta(bool estela, int n) => estela ? estelas[n - 1].reto : bolas[n - 1].cuenta;
        public static string Pista(int n) => bolas[n - 1].pista;
        public static string Suena(int n) => n > 0 ? bolas[n - 1].suena : "";
        public static string Donde(int n) { int q = n - 1; return Progreso.NombreTierra(Progreso.Tierra(q)) + (Progreso.EsJefe(q) ? ", guardián" : $", nivel {q % 4 + 1}"); }

        /// La bola escondida en un nivel es la de su parada en el mapa.
        public static int DelNivel(string escena) => Progreso.DeEscena(escena) + 1;

        public static bool Tiene(bool estela, int n)
        {
            if (n == 0) return true;
            int q = n - 1;
            if (!estela) return Progreso.Id(q) != "" && (Progreso.EsJefe(q) ? Progreso.Hecho(q) : Guardado.Tiene("skin." + Progreso.Id(q)));
            int gemas = 0, rubis = 0, bosque = 0;
            for (int i = 0; i < Progreso.Paradas; i++)
            {
                if (!Progreso.Existe(i)) continue;
                int e = Guardado.Estrellas(Progreso.Id(i));
                if (Progreso.Gema(i)) gemas++;
                if ((e & 8) != 0) rubis++;
                if (i < 3 && (e & 7) == 7) bosque++;
            }
            switch (n)
            {
                case 1: return bosque == 3;
                case 2: return (Guardado.Estrellas(Progreso.Id(0)) & 2) != 0;
                case 8: return gemas >= Progreso.GemasPuerta;
                case 9: return (Guardado.Estrellas(Progreso.Id(3)) & 4) != 0;
                case 10: return rubis >= 10;
                default: return Guardado.Tiene("estela." + n);
            }
        }

        public static int Puesta(bool estela) => PlayerPrefs.GetInt(estela ? "estela" : "bola", 0);

        public static void Poner(bool estela, int n)
        {
            PlayerPrefs.SetInt(estela ? "estela" : "bola", n);
            PlayerPrefs.Save();
            if (Juego.Instancia != null && Juego.Instancia.bola.TryGetComponent(out Traje t)) t.Vestir();
        }

        static int Tengo(bool estela) { int b = 0; for (int n = 1; n <= (estela ? Estelas : Bolas); n++) if (Tiene(estela, n)) b |= 1 << n; return b; }

        /// Las que has conseguido y aún no has visto en el menú, un bit por cada una.
        public static int SinVer(bool estela) => Tengo(estela) & ~PlayerPrefs.GetInt(estela ? "vistas.estela" : "vistas.bola", 0);
        public static void DarPorVistas(bool estela) => PlayerPrefs.SetInt(estela ? "vistas.estela" : "vistas.bola", Tengo(estela));

        // ---------- Archivos: se cargan solo cuando hacen falta ----------

        static readonly Dictionary<string, Object> cargados = new Dictionary<string, Object>();
        public static T Cargar<T>(string nombre) where T : Object
        {
            if (!cargados.TryGetValue(nombre, out Object o) || o == null) cargados[nombre] = o = Resources.Load<T>("Coleccion/" + nombre);
            return (T)o;
        }
        public static Mesh Forma(int n) => Cargar<Mesh>($"b{n:00}");

        /// Una bola suelta, para enseñarla.
        public static Transform Modelo(int n, Transform padre, bool estudio = false)
        {
            var g = new GameObject(n > 0 ? bolas[n - 1].nombre : "Bola");
            g.transform.SetParent(padre, false);
            g.AddComponent<MeshFilter>().sharedMesh = Forma(n);
            var r = g.AddComponent<MeshRenderer>();
            r.sharedMaterial = Cargar<Material>(estudio ? "MaterialEstudio" : "MaterialBola");
            r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            return g.transform;
        }
    }
}

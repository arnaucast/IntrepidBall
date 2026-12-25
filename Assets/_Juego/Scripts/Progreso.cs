namespace IntrepidBall
{
    /// Qué niveles hay, cuáles están hechos y cuáles abiertos. Cinco tierras de cuatro paradas: tres niveles y el guardián.
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
    public static class Progreso
    {
        public const int Paradas = 20, GemasPuerta = 10;
        public const string EscenaMapa = "Mapa";
        static readonly string[] tierras = { "Bosque", "Nieve", "Desierto", "Ruinas", "Cristal" };
        static readonly (string id, string escena, string nombre)[] hechos =
        {
            ("bosque1c", "Nivel01_Bosque", "La luz dormida"),
            ("bosque2b", "Nivel02_Copas", "Las copas"),
            ("bosque3", "Nivel03_Savia", "La savia"),
            ("bosque4", "Nivel04_Ciervo", "El ciervo guardián"),
        };

        public static int Tierra(int q) => q / 4;
        public static bool EsJefe(int q) => q % 4 == 3;
        public static string NombreTierra(int i) => tierras[i];
        public static string Id(int q) => q < hechos.Length ? hechos[q].id : "";
        public static string Escena(int q) => q < hechos.Length ? hechos[q].escena : "";
        public static string Nombre(int q) => q < hechos.Length ? hechos[q].nombre : NombreTierra(Tierra(q));
        public static bool Existe(int q) => Escena(q) != "";
        public static bool Hecho(int q) => Id(q) != "" && Guardado.Record(Id(q)) > 0f;
        public static bool Abierto(int q) => q == 0 || Hecho(q - 1);
        public static bool TierraAbierta(int i) => Abierto(i * 4);
        public static bool Gema(int q) => Id(q) != "" && Guardado.Tiene("gema." + Id(q));

        public static int DeEscena(string escena)
        {
            for (int q = 0; q < hechos.Length; q++) if (escena != "" && hechos[q].escena == escena) return q;
            return -1;
        }
    }
}

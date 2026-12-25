using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace IntrepidBall.Editor
{
    /// Genera la versión web en la carpeta Builds/Web, lista para GitHub Pages.
    public static class GenerarWeb
    {
        public const string Destino = "Builds/Web";

        [MenuItem("IntrepidBall/Generar versión web")]
        public static void Generar()
        {
            PlayerSettings.WebGL.template = "PROJECT:IntrepidBall";
            // GitHub Pages comprime por su cuenta y no admite los archivos ya comprimidos de Unity.
            PlayerSettings.WebGL.compressionFormat = WebGLCompressionFormat.Disabled;
            // Nombre distinto en cada versión: el móvil nunca mezcla archivos viejos y nuevos.
            PlayerSettings.WebGL.nameFilesAsHashes = true;
            PlayerSettings.WebGL.dataCaching = false; // ya guarda los archivos ServiceWorker.js

            AssetDatabase.SaveAssets();

            if (Directory.Exists(Destino)) Directory.Delete(Destino, true);
            BuildReport r = BuildPipeline.BuildPlayer(new BuildPlayerOptions
            {
                scenes = System.Array.FindAll(ConstructorNivel1.Escenas, File.Exists),
                locationPathName = Destino,
                target = BuildTarget.WebGL
            });
            string texto = $"{r.summary.result} errores={r.summary.totalErrors} tiempo={r.summary.totalTime}";
            File.WriteAllText("Builds/resultado.txt", texto);
            Debug.Log("Versión web: " + texto);
        }
    }
}

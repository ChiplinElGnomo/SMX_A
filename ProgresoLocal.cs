using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

namespace SMX_A
{
    // Guarda EN ESTE ORDENADOR qué actividades ha marcado como hechas el usuario.
    // No se sube a Firebase: cada persona tiene su propia lista, y sigue ahí al cerrar y volver a abrir la app.
    public static class ProgresoLocal
    {
        // Carpeta de datos locales del usuario de Windows (funciona tanto si la app va empaquetada como si no)
        private static readonly string RutaArchivo = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "SMX_A",
            "actividades_hechas.json");

        // IDs de las actividades marcadas como hechas. Se lee del archivo una sola vez, al usar la clase por primera vez.
        private static readonly HashSet<string> _hechas = Cargar();

        public static bool EstaHecha(string? id)
        {
            return !string.IsNullOrEmpty(id) && _hechas.Contains(id);
        }

        // Marca (hecha = true) o desmarca (hecha = false) una actividad y guarda el cambio en el archivo
        public static void Marcar(string id, bool hecha)
        {
            bool cambio = hecha ? _hechas.Add(id) : _hechas.Remove(id);
            if (cambio)
            {
                Guardar();
            }
        }

        private static HashSet<string> Cargar()
        {
            try
            {
                if (File.Exists(RutaArchivo))
                {
                    string[]? ids = JsonSerializer.Deserialize<string[]>(File.ReadAllText(RutaArchivo));
                    if (ids != null)
                    {
                        return new HashSet<string>(ids);
                    }
                }
            }
            catch (Exception ex)
            {
                // Si el archivo está dañado o no se puede leer, empezamos con la lista vacía en vez de romper la app
                System.Diagnostics.Debug.WriteLine($"No se pudo leer el progreso local: {ex.Message}");
            }
            return new HashSet<string>();
        }

        private static void Guardar()
        {
            try
            {
                Directory.CreateDirectory(Path.GetDirectoryName(RutaArchivo)!);
                File.WriteAllText(RutaArchivo, JsonSerializer.Serialize(_hechas));
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"No se pudo guardar el progreso local: {ex.Message}");
            }
        }
    }
}

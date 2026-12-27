using Microsoft.UI;
using Microsoft.UI.Xaml.Media;
using System;
using Windows.UI;

namespace SMX_A.Models
{
    public class Actividad
    {
        public string? Id { get; set; } // ID del documento en Firestore (lo necesitamos para poder borrarla)
        public string? Titulo { get; set; }
        public string? Asignatura { get; set; }
        public string? Url { get; set; }
        public DateTime FechaInicio { get; set; }
        public DateTime FechaEntrega { get; set; }
        public string? Descripcion { get; set; }

        public SolidColorBrush ColorBorde
        {
            get
            {
                return Asignatura switch
                {
                    "SOM" => new SolidColorBrush(Color.FromArgb(255, 0, 180, 255)),
                    "MME" => new SolidColorBrush(Color.FromArgb(255, 255, 80, 150)),
                    "XLPX" => new SolidColorBrush(Color.FromArgb(255, 80, 220, 120)),
                    _ => new SolidColorBrush(Colors.Gray)
                };
            }
        }

        public SolidColorBrush ColorBrillo
        {
            get
            {
                return Asignatura switch
                {
                    "SOM" => new SolidColorBrush(Color.FromArgb(50, 0, 180, 255)),
                    "MME" => new SolidColorBrush(Color.FromArgb(50, 255, 80, 150)),
                    "XLPX" => new SolidColorBrush(Color.FromArgb(50, 80, 220, 120)),
                    _ => new SolidColorBrush(Color.FromArgb(40, 150, 150, 150))
                };
            }
        }
    }
}

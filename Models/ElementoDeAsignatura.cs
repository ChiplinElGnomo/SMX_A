using Microsoft.UI;
using Microsoft.UI.Xaml.Media;
using System;
using Windows.UI;

namespace SMX_A.Models
{
    // Lo que tienen en común las actividades y los exámenes: un ID, una asignatura y los colores que se derivan de ella.
    // Actividad y Examen "heredan" de esta clase, así que los colores de cada asignatura se definen en un único sitio.
    public abstract class ElementoDeAsignatura
    {
        public string? Id { get; set; } // ID del documento en Firestore (lo necesitamos para poder borrarlo)
        public string? Asignatura { get; set; }

        // AQUÍ se define el color de cada asignatura (el nombre debe coincidir exactamente con el que hay en Firebase).
        // Para añadir una asignatura nueva basta con añadir una línea. Devuelve null si la asignatura no tiene color asignado.
        private Color? ColorDeAsignatura
        {
            get
            {
                return Asignatura switch
                {
                    "SOM" => Color.FromArgb(255, 0, 180, 255),     // azul cian
                    "MME" => Color.FromArgb(255, 255, 80, 150),    // rosa
                    "XLPX" => Color.FromArgb(255, 230, 60, 220),   // fucsia
                    "SEG" => Color.FromArgb(255, 255, 140, 0),     // naranja
                    "IPO" => Color.FromArgb(255, 160, 90, 255),    // morado
                    "AW" => Color.FromArgb(255, 190, 30, 60),      // granate
                    "IPRO" => Color.FromArgb(255, 255, 214, 10),   // amarillo
                    "AO" => Color.FromArgb(255, 0, 210, 180),      // turquesa
                    _ => null
                };
            }
        }

        // Color del borde del cuadrado: el color de la asignatura, o gris si no tiene
        public virtual SolidColorBrush ColorBorde
        {
            get
            {
                return new SolidColorBrush(ColorDeAsignatura ?? Colors.Gray);
            }
        }

        // Color del brillo al pasar el ratón: el mismo color pero con transparencia (50 de 255), o un gris suave si no tiene
        public virtual SolidColorBrush ColorBrillo
        {
            get
            {
                if (ColorDeAsignatura is Color color)
                {
                    return new SolidColorBrush(Color.FromArgb(50, color.R, color.G, color.B));
                }
                return new SolidColorBrush(Color.FromArgb(40, 150, 150, 150));
            }
        }
    }
}

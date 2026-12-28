using System;

namespace SMX_A.Models
{
    // Hereda Id, Asignatura y los colores de ElementoDeAsignatura. Aquí solo van los datos propios de una actividad.
    public class Actividad : ElementoDeAsignatura
    {
        public string? Titulo { get; set; }
        public string? Url { get; set; }
        public DateTime FechaInicio { get; set; }
        public DateTime FechaEntrega { get; set; }
        public string? Descripcion { get; set; }
    }
}

using System;

namespace SMX_A.Models
{
    // Un examen solo tiene lo heredado (Id y Asignatura) más su fecha
    public class Examen : ElementoDeAsignatura
    {
        public DateTime Fecha { get; set; }
    }
}

using System;

namespace SMX_A.Models
{
    // Un examen tiene lo heredado (Id y Asignatura), su fecha y una información extra opcional
    public class Examen : ElementoDeAsignatura
    {
        public DateTime Fecha { get; set; }
        public string? ExtraInfo { get; set; } // En Firestore se guarda en el campo "extra_info"
    }
}

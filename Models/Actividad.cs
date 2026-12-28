using Microsoft.UI.Xaml.Media;
using System;
using System.ComponentModel;
using Windows.UI;

namespace SMX_A.Models
{
    // Hereda Id, Asignatura y los colores de ElementoDeAsignatura. Aquí solo van los datos propios de una actividad.
    // Implementa INotifyPropertyChanged para poder avisar a la interfaz cuando cambia "Hecha" y que el cuadrado cambie de color al momento.
    public class Actividad : ElementoDeAsignatura, INotifyPropertyChanged
    {
        public string? Titulo { get; set; }
        public string? Url { get; set; }
        public DateTime FechaInicio { get; set; }
        public DateTime FechaEntrega { get; set; }
        public string? Descripcion { get; set; }

        // Color verde de "check" para las actividades marcadas como hechas
        private static readonly Color VerdeHecha = Color.FromArgb(255, 34, 197, 94);

        public event PropertyChangedEventHandler? PropertyChanged;

        // Si el usuario la ha marcado como hecha (dato local de este ordenador, no viene de Firebase)
        private bool _hecha;
        public bool Hecha
        {
            get => _hecha;
            set
            {
                if (_hecha == value) return;
                _hecha = value;

                // Avisamos a la interfaz de que los colores han cambiado
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Hecha)));
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(ColorBorde)));
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(ColorBrillo)));
            }
        }

        // Si está hecha, el borde es verde; si no, el color normal de su asignatura (el de la clase base)
        public override SolidColorBrush ColorBorde
        {
            get
            {
                return Hecha ? new SolidColorBrush(VerdeHecha) : base.ColorBorde;
            }
        }

        // Igual con el brillo: el mismo verde, con la misma transparencia que usan las demás asignaturas
        public override SolidColorBrush ColorBrillo
        {
            get
            {
                return Hecha ? new SolidColorBrush(Color.FromArgb(50, VerdeHecha.R, VerdeHecha.G, VerdeHecha.B)) : base.ColorBrillo;
            }
        }
    }
}

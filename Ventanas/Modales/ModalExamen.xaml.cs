using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using System;

namespace SMX_A.Ventanas.Modales
{
    // Modal de detalle de un examen: solo muestra la asignatura y la fecha
    public sealed partial class ModalExamen : UserControl
    {
        public event EventHandler? Cerrar;

        public ModalExamen()
        {
            InitializeComponent();
        }

        private void Cerrar_Click(object sender, RoutedEventArgs e)
        {
            Cerrar?.Invoke(this, EventArgs.Empty);
        }
    }
}

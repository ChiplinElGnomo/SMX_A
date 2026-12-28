using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using SMX_A.Models;
using System;

namespace SMX_A.Ventanas.Modales
{
    // Formulario para añadir un examen: asignatura, fecha e información extra (opcional)
    public sealed partial class Modal_Añadir_Examen : UserControl
    {
        public event EventHandler? Cerrar;
        public event EventHandler? ExamenAñadido; // se lanza cuando el examen se ha subido correctamente

        public Modal_Añadir_Examen()
        {
            InitializeComponent();
            ModalEstado.AjustarEsquinas(16); // para que el fondo oscuro siga las esquinas redondeadas del formulario
        }

        private void Cerrar_Click(object sender, RoutedEventArgs e)
        {
            Cerrar?.Invoke(this, EventArgs.Empty);
        }

        private async void BotonAñadir_Click(object sender, RoutedEventArgs e)
        {
            // Quitamos espacios sobrantes: "SOM " no coincidiría con "SOM" y saldría sin color
            string asignatura = input_asignatura.Text.Trim();

            // La información extra es opcional; la asignatura y la fecha son obligatorias
            if (string.IsNullOrWhiteSpace(asignatura) || input_fecha.Date == null)
            {
                ModalEstado.Mostrar(CodigoEstado.FaltanDatosExamen);
                return;
            }

            var examen = new Examen
            {
                Asignatura = asignatura,
                Fecha = input_fecha.Date.Value.UtcDateTime,
                ExtraInfo = input_extra_info.Text
            };

            btn_confirmar.IsEnabled = false; // evita pulsar dos veces y crear el examen duplicado mientras sube
            Resultado resultado = await Firebasethings.SubirExamenAsync("examenes", examen);
            btn_confirmar.IsEnabled = true;

            if (resultado.Ok)
            {
                // Vaciamos el formulario para que, al abrirlo otra vez, esté limpio
                input_asignatura.Text = "";
                input_extra_info.Text = "";
                input_fecha.Date = null;

                ExamenAñadido?.Invoke(this, EventArgs.Empty); // avisa a la ventana para que recargue la lista
                Cerrar?.Invoke(this, EventArgs.Empty);
            }
            else
            {
                ModalEstado.Mostrar(resultado.Error ?? CodigoEstado.ErrorDesconocido);
            }
        }
    }
}

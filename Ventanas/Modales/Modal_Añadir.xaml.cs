using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using SMX_A.Models;
using System;




namespace SMX_A.Ventanas.Modales
{
    public sealed partial class Modal_Añadir : UserControl
    {
        public event EventHandler? Cerrar;
        public event EventHandler? ActividadAñadida; // se lanza cuando la actividad se ha subido correctamente
        public Modal_Añadir()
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
            if (string.IsNullOrWhiteSpace(input_titulo.Text) ||
                input_fecha_inicio.Date == null ||
                input_fecha_entrega.Date == null)
            {
                ModalEstado.Mostrar(CodigoEstado.FaltanDatosActividad);
                return;
            }

            // La entrega no puede ser antes del inicio
            if (input_fecha_entrega.Date.Value.Date < input_fecha_inicio.Date.Value.Date)
            {
                ModalEstado.Mostrar(CodigoEstado.FechasIncoherentes);
                return;
            }

            var actividad = new Actividad
            {
                Titulo = input_titulo.Text,
                Asignatura = input_asignatura.Text,
                Descripcion = input_descripcion.Text,
                Url = input_url.Text,
                FechaInicio = input_fecha_inicio.Date.Value.UtcDateTime,
                FechaEntrega = input_fecha_entrega.Date.Value.UtcDateTime
            };

            btn_confirmar.IsEnabled = false; // evita pulsar dos veces y crear la actividad duplicada mientras sube
            Resultado resultado = await Firebasethings.SubirActividadAsync("activities", actividad);
            btn_confirmar.IsEnabled = true;

            // Reaccionar
            if (resultado.Ok)
            {
                // Vaciamos el formulario para que, al abrirlo otra vez, esté limpio
                input_titulo.Text = "";
                input_asignatura.Text = "";
                input_descripcion.Text = "";
                input_url.Text = "";
                input_fecha_inicio.Date = null;
                input_fecha_entrega.Date = null;

                ActividadAñadida?.Invoke(this, EventArgs.Empty); // avisa a la ventana para que recargue la lista
                Cerrar?.Invoke(this, EventArgs.Empty);
            }
            else
            {
                ModalEstado.Mostrar(resultado.Error ?? CodigoEstado.ErrorDesconocido);
            }
        }
    }
}

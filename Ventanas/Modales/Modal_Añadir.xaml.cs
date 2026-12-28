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
            System.Diagnostics.Debug.WriteLine("1. Click recibido");

            if (string.IsNullOrWhiteSpace(input_titulo.Text) ||
                input_fecha_inicio.Date == null ||
                input_fecha_entrega.Date == null)
            {
                System.Diagnostics.Debug.WriteLine("2. Validación fallida");
                ModalEstado.Mostrar(CodigoEstado.FaltanDatosActividad);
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

            System.Diagnostics.Debug.WriteLine("3. Llamando a SubirActividadAsync");
            Resultado resultado = await Firebasethings.SubirActividadAsync("activities", actividad);
            System.Diagnostics.Debug.WriteLine($"4. Resultado: {resultado.Ok}");

            // Reaccionar
            if (resultado.Ok)
            {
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

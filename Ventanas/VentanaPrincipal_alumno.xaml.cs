using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using SMX_A.Models;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Threading.Tasks;
using Windows.UI;



namespace SMX_A.Ventanas
{
    public sealed partial class VentanaPrincipal_alumno : Window
    {
        // Cada cuánto se vuelve a descargar la lista. Cada descarga gasta lecturas de la cuota de Firestore
        // (una por actividad), así que no conviene bajarlo mucho. Cámbialo aquí si hace falta.
        private static readonly TimeSpan IntervaloRefresco = TimeSpan.FromSeconds(60);

        private readonly DispatcherTimer _temporizador = new DispatcherTimer();

        public VentanaPrincipal_alumno()
        {
            this.InitializeComponent();
            _ = CargarActividades();
            VentanaModal.Cerrar += Modal_Cerrar;

            // Polling: el temporizador "suena" cada IntervaloRefresco y ejecuta Temporizador_Tick
            _temporizador.Interval = IntervaloRefresco;
            _temporizador.Tick += Temporizador_Tick;
            _temporizador.Start();

            // Al cerrar la ventana paramos el temporizador, para que no siga descargando en segundo plano
            this.Closed += (s, e) => _temporizador.Stop();
        }

        private async void Temporizador_Tick(object? sender, object e)
        {
            await CargarActividades(mostrarErrores: false); // en el refresco automático no interrumpimos al alumno con avisos
        }

        private async Task CargarActividades(bool mostrarErrores = true)
        {
            try
            {
                Resultado<List<Actividad>> descarga = await Firebasethings.DownloadPacket("activities");

                // Si falla, dejamos la lista como estaba. Solo avisamos si toca (la primera carga, no el refresco automático)
                if (!descarga.Ok)
                {
                    Debug.WriteLine($"Descarga fallida: {descarga.Error}");
                    if (mostrarErrores)
                    {
                        ModalEstado.Mostrar(descarga.Error ?? CodigoEstado.ErrorDesconocido);
                    }
                    return;
                }

                GridActividades.ItemsSource = descarga.Valor ?? new List<Actividad>();
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.Message);
                if (mostrarErrores)
                {
                    ModalEstado.Mostrar(CodigoEstado.ErrorDesconocido);
                }
            }
        }

        private void BotonActividad_PointerEntered(object sender, Microsoft.UI.Xaml.Input.PointerRoutedEventArgs e)
        {
            if (sender is Border borde && borde.DataContext is Actividad actividad)
            {
                borde.Background = actividad.ColorBrillo;
                borde.BorderBrush = actividad.ColorBorde;
            }
        }

        private void BotonActividad_PointerExited(object sender, Microsoft.UI.Xaml.Input.PointerRoutedEventArgs e)
        {
            if (sender is Border borde && borde.DataContext is Actividad actividad)
            {
                // 0x24 = mismo valor que el fondo de la tarjeta en el XAML (#24FFFFFF)
                borde.Background = new SolidColorBrush(Color.FromArgb(0x24, 255, 255, 255));
                borde.BorderBrush = actividad.ColorBorde;
            }
        }
        private void Actividad_Button_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button boton && boton.DataContext is Actividad actividad)
            {
                VentanaModal.TextTitulo.Text = actividad.Titulo ?? "";
                VentanaModal.TextAsignatura.Text = actividad.Asignatura ?? "";
                VentanaModal.TextUrl.Text = actividad.Url ?? "";
                VentanaModal.TextFechaIni.Text = actividad.FechaInicio.ToString("dd/MM/d");
                VentanaModal.TextFechaEnt.Text = actividad.FechaEntrega.ToString("dd/MM/d");
                VentanaModal.TextDescripcion.Text = actividad.Descripcion ?? "";

                ContenedorModal.Visibility = Visibility.Visible;
            }
        }


        private void Modal_Cerrar(object? sender, EventArgs e)
        {
            ContenedorModal.Visibility = Visibility.Collapsed;
        }

        
    }
}

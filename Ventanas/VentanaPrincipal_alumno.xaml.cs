using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using SMX_A.Models;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using Windows.UI;

// To learn more about WinUI, the WinUI project structure,
// and more about our project templates, see: http://aka.ms/winui-project-info.

namespace SMX_A.Ventanas
{
    public sealed partial class VentanaPrincipal_alumno : Window
    {
        public VentanaPrincipal_alumno()
        {
            this.InitializeComponent();
            CargarActividades();
            VentanaModal.Cerrar += Modal_Cerrar;

            if (Firebasethings.HaySesion)
            {
                btn_añadir.Visibility = Visibility.Visible;
                 
            }
            else
            {
                
            }
        }

        private async void CargarActividades()
        {
            try
            {
                List<Actividad> listaActividades = await Firebasethings.DownloadPacket("activities");
                GridActividades.ItemsSource = listaActividades;
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.Message);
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

        private void Btn_actividad_Loaded(object sender, RoutedEventArgs e)
        {
            if (sender is Button boton && !Firebasethings.HaySesion == false)
            {
                boton.ContextFlyout = null;
            }
        }
    }
}

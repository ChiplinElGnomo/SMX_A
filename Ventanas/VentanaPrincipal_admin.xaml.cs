using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using SMX_A.Models;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using Windows.UI;



namespace SMX_A.Ventanas
{
    public sealed partial class VentanaPrincipal_admin : Window
    {
        public VentanaPrincipal_admin()
        {
            this.InitializeComponent();
            CargarActividades();
            VentanaModal.Cerrar += Modal_Cerrar;
            Modal_Añadir.Cerrar += Modal_Cerrar;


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

                Contenedor_Modal_Actividad.Visibility = Visibility.Visible;
            }
            else if (sender is Button btn_añadir) { 
                Contenedor_Modal_Añadir.Visibility = Visibility.Visible;
            }
        }


        private void Modal_Cerrar(object? sender, EventArgs e)
        {
            if (sender == VentanaModal)
            {
                Contenedor_Modal_Actividad.Visibility = Visibility.Collapsed;
            }
            else if (sender == Modal_Añadir)
            {
                Contenedor_Modal_Añadir.Visibility = Visibility.Collapsed;
            }
        }


    }
}

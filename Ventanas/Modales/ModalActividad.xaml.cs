using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Data;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Navigation;
using SMX_A.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices.WindowsRuntime;
using Windows.Foundation;
using Windows.Foundation.Collections;



namespace SMX_A.Ventanas.Modales
{
    public sealed partial class ModalActividad : UserControl
    {
        public event EventHandler? Cerrar;
        public ModalActividad()
        {
            InitializeComponent();
            ModalEstado.AjustarEsquinas(16); // para que el fondo oscuro siga las esquinas redondeadas de la modal
        }
        private void Cerrar_Click(object sender, RoutedEventArgs e)
        {
            Cerrar?.Invoke(this, EventArgs.Empty);
        }

        // Al pulsar la casilla del enlace: valida el texto y lo abre en el navegador predeterminado
        private async void Enlace_Click(object sender, RoutedEventArgs e)
        {
            string texto = TextUrl.Text?.Trim() ?? "";

            if (string.IsNullOrEmpty(texto))
            {
                ModalEstado.Mostrar(CodigoEstado.EnlaceNoValido);
                return;
            }

            // Si escribieron "www.ejemplo.com" sin "https://", se lo añadimos
            if (!texto.StartsWith("http://", StringComparison.OrdinalIgnoreCase) &&
                !texto.StartsWith("https://", StringComparison.OrdinalIgnoreCase))
            {
                texto = "https://" + texto;
            }

            // Solo abrimos enlaces web (http/https). Así nadie puede colar otros tipos de enlace (archivos, programas...) en una actividad.
            if (!Uri.TryCreate(texto, UriKind.Absolute, out Uri? uri) ||
                (uri.Scheme != Uri.UriSchemeHttp && uri.Scheme != Uri.UriSchemeHttps))
            {
                ModalEstado.Mostrar(CodigoEstado.EnlaceNoValido);
                return;
            }

            try
            {
                bool abierto = await Windows.System.Launcher.LaunchUriAsync(uri);
                if (!abierto)
                {
                    ModalEstado.Mostrar(CodigoEstado.EnlaceNoAbierto);
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex.Message);
                ModalEstado.Mostrar(CodigoEstado.EnlaceNoAbierto);
            }
        }


    }

}

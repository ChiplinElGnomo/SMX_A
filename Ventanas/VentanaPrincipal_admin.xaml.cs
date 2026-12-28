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
    public sealed partial class VentanaPrincipal_admin : Window
    {
        public VentanaPrincipal_admin()
        {
            this.InitializeComponent();
            _ = CargarActividades(borrarCaducadas: true); // descarga inicial (sin esperar: el constructor no puede usar await) y limpieza de actividades caducadas
            VentanaModal.Cerrar += Modal_Cerrar;
            Modal_Añadir.Cerrar += Modal_Cerrar;
            Modal_Añadir.ActividadAñadida += Modal_ActividadAñadida; // cuando la modal avisa de que se subió una actividad, recargamos la lista


        }

        // Descarga las actividades de Firestore y las muestra en el GridView.
        // Se usa al iniciar la ventana y tras añadir una actividad nueva.
        // Como siempre REEMPLAZA el ItemsSource entero por la lista recién descargada, no hay duplicados.
        private async Task CargarActividades(bool borrarCaducadas = false)
        {
            try
            {
                Resultado<List<Actividad>> descarga = await Firebasethings.DownloadPacket("activities");

                // Si falla, avisamos y dejamos la lista como estaba (no la vaciamos)
                if (!descarga.Ok)
                {
                    ModalEstado.Mostrar(descarga.Error ?? CodigoEstado.ErrorDesconocido);
                    return;
                }

                List<Actividad> listaActividades = descarga.Valor ?? new List<Actividad>();

                // Solo al iniciar la app: borra de Firestore las actividades cuya fecha de entrega ya pasó
                if (borrarCaducadas)
                {
                    listaActividades = await Firebasethings.BorrarCaducadasAsync("activities", listaActividades);
                }

                GridActividades.ItemsSource = listaActividades;
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.Message);
                ModalEstado.Mostrar(CodigoEstado.ErrorDesconocido);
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


        // Opción "Eliminar" del menú contextual: borra la actividad de Firestore y recarga la lista
        private async void Eliminar_Click(object sender, RoutedEventArgs e)
        {
            // La actividad llega en el Tag del botón del menú (ver XAML: Tag="{x:Bind}")
            if (sender is MenuFlyoutItem opcion && opcion.Tag is Actividad actividad)
            {
                Resultado resultado = await Firebasethings.BorrarActividadAsync("activities", actividad.Id ?? "");

                if (resultado.Ok)
                {
                    await CargarActividades(); // volvemos a descargar para mostrar solo las que quedan
                    ModalEstado.Mostrar(CodigoEstado.ActividadEliminada);
                }
                else
                {
                    ModalEstado.Mostrar(resultado.Error ?? CodigoEstado.ErrorDesconocido);
                }
            }
        }

        // Reacción al evento ActividadAñadida de la modal: volver a descargar y mostrar la lista
        private async void Modal_ActividadAñadida(object? sender, EventArgs e)
        {
            await CargarActividades();
            ModalEstado.Mostrar(CodigoEstado.ActividadAnadida);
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

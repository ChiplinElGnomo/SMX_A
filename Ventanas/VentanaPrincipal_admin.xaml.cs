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
            ActualizarPestanas();
            _ = CargarTodo(borrarCaducadas: true); // descarga inicial de todo (sin esperar: el constructor no puede usar await) y limpieza de actividades caducadas
            VentanaModal.Cerrar += Modal_Cerrar;
            VentanaModalExamen.Cerrar += Modal_Cerrar;
            ModalAñadirExamen.Cerrar += Modal_Cerrar;
            ModalAñadirExamen.ExamenAñadido += Modal_ExamenAñadido; // cuando la modal avisa de que se subió un examen, recargamos los exámenes
            Modal_Añadir.Cerrar += Modal_Cerrar;
            Modal_Añadir.ActividadAñadida += Modal_ActividadAñadida; // cuando la modal avisa de que se subió una actividad, recargamos la lista


        }

        // ---------------------------------------------------------------------------------
        // PESTAÑAS Y DATOS
        // ---------------------------------------------------------------------------------

        private enum Pestana { Actividades, Examenes, Proyectos }

        private Pestana _pestanaActual = Pestana.Actividades;

        // Colecciones de Firestore. Cada pestaña tiene la suya (y su propio GridView).
        private const string ColeccionActividades = "activities";
        private const string ColeccionExamenes = "examenes";

        // Colores de las pestañas (los mismos que había escritos a mano en el XAML)
        private static readonly Color ColorTextoActivo = Color.FromArgb(255, 0xF4, 0xF1, 0xFB);
        private static readonly Color ColorTextoInactivo = Color.FromArgb(255, 0xB4, 0xB8, 0xD6);
        private static readonly Color ColorSubrayado = Color.FromArgb(255, 0xFF, 0x9D, 0xBB);

        // Descarga todo una sola vez (al iniciar la app).
        // La caché son los propios GridView: cada uno conserva su lista, y al cambiar de pestaña solo se muestra uno u otro.
        private async Task CargarTodo(bool borrarCaducadas = false)
        {
            await CargarActividades(borrarCaducadas);
            await CargarExamenes();
        }

        // Descarga las actividades y las muestra. Como REEMPLAZA el ItemsSource entero, no hay duplicados.
        private async Task CargarActividades(bool borrarCaducadas = false, bool mostrarErrores = true)
        {
            try
            {
                Resultado<List<Actividad>> descarga = await Firebasethings.DownloadPacket(ColeccionActividades);

                // Si falla, dejamos la lista como estaba (no la vaciamos)
                if (!descarga.Ok)
                {
                    Debug.WriteLine($"Descarga fallida ({ColeccionActividades}): {descarga.Error}");
                    if (mostrarErrores)
                    {
                        ModalEstado.Mostrar(descarga.Error ?? CodigoEstado.ErrorDesconocido);
                    }
                    return;
                }

                List<Actividad> lista = descarga.Valor ?? new List<Actividad>();

                // Solo al iniciar la app: borra de Firestore las actividades cuya fecha de entrega ya pasó
                if (borrarCaducadas)
                {
                    lista = await Firebasethings.BorrarCaducadasAsync(ColeccionActividades, lista);
                }

                GridActividades.ItemsSource = lista;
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

        // Igual, pero para los exámenes
        private async Task CargarExamenes(bool mostrarErrores = true)
        {
            try
            {
                Resultado<List<Examen>> descarga = await Firebasethings.DownloadExamenes(ColeccionExamenes);

                if (!descarga.Ok)
                {
                    Debug.WriteLine($"Descarga fallida ({ColeccionExamenes}): {descarga.Error}");
                    if (mostrarErrores)
                    {
                        ModalEstado.Mostrar(descarga.Error ?? CodigoEstado.ErrorDesconocido);
                    }
                    return;
                }

                GridExamenes.ItemsSource = descarga.Valor ?? new List<Examen>();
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

        // Todas las pestañas con Click llaman a este método. Cada una indica cuál es en su Tag (ver XAML).
        private void Pestana_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button boton && boton.Tag is string nombre && Enum.TryParse(nombre, out Pestana pestana))
            {
                CambiarPestana(pestana);
            }
        }

        private void CambiarPestana(Pestana pestana)
        {
            _pestanaActual = pestana;
            ActualizarPestanas();

            // No se descarga nada: solo mostramos el GridView de la pestaña elegida y escondemos el otro
            GridActividades.Visibility = pestana == Pestana.Actividades ? Visibility.Visible : Visibility.Collapsed;
            GridExamenes.Visibility = pestana == Pestana.Examenes ? Visibility.Visible : Visibility.Collapsed;

            // Cada pestaña tiene su botón Añadir: se muestra el de la pestaña activa y se esconde el otro
            btn_añadir.Visibility = pestana == Pestana.Actividades ? Visibility.Visible : Visibility.Collapsed;
            btn_añadir_examen.Visibility = pestana == Pestana.Examenes ? Visibility.Visible : Visibility.Collapsed;
        }

        // Pone en la pestaña activa el texto claro y el subrayado, y en las demás el texto apagado sin subrayado
        private void ActualizarPestanas()
        {
            EstiloPestana(Texto_Actividades, Linea_Actividades, _pestanaActual == Pestana.Actividades);
            EstiloPestana(Texto_Examenes, Linea_Examenes, _pestanaActual == Pestana.Examenes);
            EstiloPestana(Texto_Proyectos, Linea_Proyectos, _pestanaActual == Pestana.Proyectos);
        }

        private static void EstiloPestana(TextBlock texto, Microsoft.UI.Xaml.Shapes.Rectangle linea, bool activa)
        {
            texto.Foreground = new SolidColorBrush(activa ? ColorTextoActivo : ColorTextoInactivo);
            texto.FontWeight = activa ? Microsoft.UI.Text.FontWeights.SemiBold : Microsoft.UI.Text.FontWeights.Medium;
            linea.Fill = new SolidColorBrush(activa ? ColorSubrayado : Color.FromArgb(0, 0, 0, 0));
        }

        private void BotonActividad_PointerEntered(object sender, Microsoft.UI.Xaml.Input.PointerRoutedEventArgs e)
        {
            if (sender is Border borde && borde.DataContext is ElementoDeAsignatura elemento)
            {
                borde.Background = elemento.ColorBrillo;
                borde.BorderBrush = elemento.ColorBorde;
            }
        }

        private void BotonActividad_PointerExited(object sender, Microsoft.UI.Xaml.Input.PointerRoutedEventArgs e)
        {
            if (sender is Border borde && borde.DataContext is ElementoDeAsignatura elemento)
            {
                
                borde.Background = new SolidColorBrush(Color.FromArgb(0x24, 255, 255, 255));
                borde.BorderBrush = elemento.ColorBorde;
            }
        }
        // Al pulsar un examen: rellena y abre su modal (solo tiene asignatura y fecha)
        private void Examen_Button_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button boton && boton.DataContext is Examen examen)
            {
                VentanaModalExamen.TextAsignatura.Text = examen.Asignatura ?? "";
                VentanaModalExamen.TextFecha.Text = examen.Fecha == DateTime.MinValue ? "Sin fecha" : examen.Fecha.ToString("dd/MM/yyyy");
                VentanaModalExamen.TextExtraInfo.Text = string.IsNullOrWhiteSpace(examen.ExtraInfo) ? "Sin información extra." : examen.ExtraInfo;

                Contenedor_Modal_Examen.Visibility = Visibility.Visible;
            }
        }

        // Botón Añadir de la pestaña de exámenes: abre el formulario para añadir un examen
        private void Anadir_Examen_Click(object sender, RoutedEventArgs e)
        {
            Contenedor_Modal_Añadir_Examen.Visibility = Visibility.Visible;
        }

        private void Actividad_Button_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button boton && boton.DataContext is Actividad actividad)
            {
                VentanaModal.TextTitulo.Text = actividad.Titulo ?? "";
                VentanaModal.TextAsignatura.Text = actividad.Asignatura ?? "";
                VentanaModal.TextUrl.Text = actividad.Url ?? "";
                VentanaModal.TextFechaIni.Text = actividad.FechaInicio.ToString("dd/MM/yyyy");
                VentanaModal.TextFechaEnt.Text = actividad.FechaEntrega.ToString("dd/MM/yyyy");
                VentanaModal.TextDescripcion.Text = actividad.Descripcion ?? "";

                Contenedor_Modal_Actividad.Visibility = Visibility.Visible;
            }
            else if (sender is Button btn_añadir) { 
                Contenedor_Modal_Añadir.Visibility = Visibility.Visible;
            }
        }


        // Opción "Eliminar" del menú contextual de una actividad: la borra de Firestore y recarga las actividades
        private async void Eliminar_Click(object sender, RoutedEventArgs e)
        {
            // La actividad llega en el Tag del botón del menú (ver XAML: Tag="{x:Bind}")
            if (sender is MenuFlyoutItem opcion && opcion.Tag is Actividad actividad)
            {
                Resultado resultado = await Firebasethings.BorrarActividadAsync(ColeccionActividades, actividad.Id ?? "");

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

        // Lo mismo para un examen
        private async void EliminarExamen_Click(object sender, RoutedEventArgs e)
        {
            if (sender is MenuFlyoutItem opcion && opcion.Tag is Examen examen)
            {
                Resultado resultado = await Firebasethings.BorrarActividadAsync(ColeccionExamenes, examen.Id ?? "");

                if (resultado.Ok)
                {
                    await CargarExamenes();
                    ModalEstado.Mostrar(CodigoEstado.ExamenEliminado);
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
            await CargarActividades(); // solo se vuelven a descargar las actividades
            ModalEstado.Mostrar(CodigoEstado.ActividadAnadida);
        }

        // Reacción al evento ExamenAñadido de la modal: volver a descargar los exámenes
        private async void Modal_ExamenAñadido(object? sender, EventArgs e)
        {
            await CargarExamenes();
            ModalEstado.Mostrar(CodigoEstado.ExamenAnadido);
        }

        private void Modal_Cerrar(object? sender, EventArgs e)
        {
            if (sender == VentanaModal)
            {
                Contenedor_Modal_Actividad.Visibility = Visibility.Collapsed;
            }
            else if (sender == VentanaModalExamen)
            {
                Contenedor_Modal_Examen.Visibility = Visibility.Collapsed;
            }
            else if (sender == ModalAñadirExamen)
            {
                Contenedor_Modal_Añadir_Examen.Visibility = Visibility.Collapsed;
            }
            else if (sender == Modal_Añadir)
            {
                Contenedor_Modal_Añadir.Visibility = Visibility.Collapsed;
            }
        }


    }
}

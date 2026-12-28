using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using SMX_A.Models;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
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
            ActualizarPestanas();
            _ = CargarTodo(); // descarga inicial de todas las pestañas (sin esperar: el constructor no puede usar await)
            VentanaModal.Cerrar += Modal_Cerrar;
            VentanaModalExamen.Cerrar += Modal_Cerrar;

            // Polling: el temporizador "suena" cada IntervaloRefresco y ejecuta Temporizador_Tick
            _temporizador.Interval = IntervaloRefresco;
            _temporizador.Tick += Temporizador_Tick;
            _temporizador.Start();

            // Al cerrar la ventana paramos el temporizador, para que no siga descargando en segundo plano
            this.Closed += (s, e) => _temporizador.Stop();
        }

        private async void Temporizador_Tick(object? sender, object e)
        {
            // Solo refrescamos la pestaña que se está viendo, para gastar menos lecturas de Firestore.
            // En el refresco automático no interrumpimos al alumno con avisos.
            if (_pestanaActual == Pestana.Examenes)
            {
                await CargarExamenes(mostrarErrores: false);
            }
            else
            {
                await CargarActividades(mostrarErrores: false);
            }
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

                // Recuperamos qué actividades marcó como hechas este usuario (se guarda en este ordenador)
                foreach (Actividad actividad in lista)
                {
                    actividad.Hecha = ProgresoLocal.EstaHecha(actividad.Id);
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
                // 0x24 = mismo valor que el fondo de la tarjeta en el XAML (#24FFFFFF)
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

                ContenedorModalExamen.Visibility = Visibility.Visible;
            }
        }

        // Se ejecuta justo antes de abrirse el menú contextual de una actividad: pone el texto según su estado
        private void MenuHecha_Opening(object sender, object e)
        {
            if (sender is MenuFlyout menu)
            {
                foreach (MenuFlyoutItem opcion in menu.Items.OfType<MenuFlyoutItem>())
                {
                    if (opcion.Tag is Actividad actividad)
                    {
                        opcion.Text = actividad.Hecha ? "Marcar como pendiente" : "Marcar como hecha";
                    }
                }
            }
        }

        // Opción del menú contextual: alterna la actividad entre hecha y pendiente, y lo guarda en este ordenador
        private void MarcarHecha_Click(object sender, RoutedEventArgs e)
        {
            if (sender is MenuFlyoutItem opcion && opcion.Tag is Actividad actividad && actividad.Id is string id)
            {
                bool nuevoEstado = !actividad.Hecha;
                ProgresoLocal.Marcar(id, nuevoEstado);
                actividad.Hecha = nuevoEstado; // la interfaz se actualiza sola: el cuadrado cambia de color
            }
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

                ContenedorModal.Visibility = Visibility.Visible;
            }
        }


        private void Modal_Cerrar(object? sender, EventArgs e)
        {
            if (sender == VentanaModalExamen)
            {
                ContenedorModalExamen.Visibility = Visibility.Collapsed;
            }
            else
            {
                ContenedorModal.Visibility = Visibility.Collapsed;
            }
        }

        
    }
}

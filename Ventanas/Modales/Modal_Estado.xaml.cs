using Microsoft.UI;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using Windows.UI;

namespace SMX_A.Ventanas.Modales
{
    // Ventana modal para mostrar errores, advertencias y mensajes informativos.
    // Se coloca una vez en cada ventana (con Visibility="Collapsed") y se usa así:  ModalEstado.Mostrar(CodigoEstado.XXX);
    public sealed partial class Modal_Estado : UserControl
    {
        private static readonly Color ColorError = Color.FromArgb(255, 229, 72, 77);          // rojo
        private static readonly Color ColorAdvertencia = Color.FromArgb(255, 245, 183, 61);   // amarillo
        private static readonly Color ColorInfo = Color.FromArgb(255, 63, 181, 107);          // verde
        private static readonly Color TextoOscuro = Color.FromArgb(255, 27, 30, 75);         // texto sobre el amarillo, para que se lea

        public Modal_Estado()
        {
            InitializeComponent();
        }

        // Redondea las esquinas del fondo oscuro. Solo hace falta cuando la modal va dentro de otra modal con esquinas redondeadas.
        public void AjustarEsquinas(double radio)
        {
            Fondo.CornerRadius = new CornerRadius(radio);
        }

        // Muestra el mensaje asociado a un código. El color, el icono y el título dependen de su gravedad.
        public void Mostrar(CodigoEstado codigo)
        {
            InfoEstado info = Estados.Obtener(codigo);

            Color acento;
            Color textoCabecera;
            string titulo;
            string icono;

            switch (info.Gravedad)
            {
                case Gravedad.Error:
                    acento = ColorError;
                    textoCabecera = Colors.White;
                    titulo = $"Error {(int)codigo}"; // los errores muestran su código
                    icono = "\uE783";
                    break;
                case Gravedad.Advertencia:
                    acento = ColorAdvertencia;
                    textoCabecera = TextoOscuro;
                    titulo = "Advertencia";
                    icono = "\uE7BA";
                    break;
                default:
                    acento = ColorInfo;
                    textoCabecera = Colors.White;
                    titulo = "Información";
                    icono = "\uE930";
                    break;
            }

            Tarjeta.BorderBrush = new SolidColorBrush(acento);
            Cabecera.Background = new SolidColorBrush(acento);
            Icono.Glyph = icono;
            Icono.Foreground = new SolidColorBrush(textoCabecera);
            Titulo.Text = titulo;
            Titulo.Foreground = new SolidColorBrush(textoCabecera);
            Mensaje.Text = info.Mensaje;
            AplicarColorBoton(acento, textoCabecera);

            Visibility = Visibility.Visible;
        }

        // El botón usa los colores de sus recursos (ver XAML). Cambiamos el color de esos pinceles para que combine con la gravedad.
        private void AplicarColorBoton(Color fondo, Color texto)
        {
            foreach (string clave in new[] { "ButtonBackground", "ButtonBackgroundPointerOver", "ButtonBackgroundPressed" })
            {
                ((SolidColorBrush)Resources[clave]).Color = fondo;
            }
            foreach (string clave in new[] { "ButtonForeground", "ButtonForegroundPointerOver", "ButtonForegroundPressed" })
            {
                ((SolidColorBrush)Resources[clave]).Color = texto;
            }
        }

        private void Aceptar_Click(object sender, RoutedEventArgs e)
        {
            Visibility = Visibility.Collapsed;
        }
    }
}

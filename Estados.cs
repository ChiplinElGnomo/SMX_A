using Microsoft.UI;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Windows.UI;

namespace SMX_A
{
    public static class Estados
    {
        public enum CodigoEstado
        {
            ConnectionError,
            UserError,
            PassError,
            EmptySlotError
        }
        public record InfoEstado(int Id, string Mensaje, Color Color);

        private static readonly Dictionary<CodigoEstado, InfoEstado> _tabla = new()
        {
            [CodigoEstado.ConnectionError] = new InfoEstado(1, "No se pudo conectar", Colors.Red),
            [CodigoEstado.UserError] = new InfoEstado(2, "Usuario incorrecto o vacio", Colors.Orange),
            [CodigoEstado.PassError] = new InfoEstado(3, "Contraseña incorrecta o vacio", Colors.Orange),
            [CodigoEstado.EmptySlotError] = new InfoEstado(4, "Introduce un usuario y contraseña", Colors.WhiteSmoke),  
        };

        public static void Mostrar_Estado(StackPanel Ventana_Estado, CodigoEstado codigo)
        {
            Ventana_Estado.Visibility = Visibility.Visible;
            TextBlock? texto_ventana = Ventana_Estado.Children.OfType<TextBlock>().FirstOrDefault();

            if (_tabla.TryGetValue(codigo, out InfoEstado? info))
            {
                Ventana_Estado.Background = new SolidColorBrush(info.Color);
                
                if (texto_ventana != null)
                {
                    texto_ventana.Text = info.Mensaje;
                }

            }
            else
            {
                Ventana_Estado.Background = new SolidColorBrush(Colors.Red);
                texto_ventana.Text = "Error de diccionario: No se encuentra el estado";
                texto_ventana.Foreground = new SolidColorBrush(Colors.White);

            }



        }
    }
}

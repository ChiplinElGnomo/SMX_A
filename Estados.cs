using Microsoft.UI;
using Windows.UI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMX_A
{
    public static class Estados
    {
        public enum CodigoEstado
        {
            ConnectionError,
            UserError,
            PassError
        }
        public record InfoEstado(int Id, string Mensaje, Color Color);

        private static readonly Dictionary<CodigoEstado, InfoEstado> _tabla = new()
        {
            [CodigoEstado.ConnectionError] = new InfoEstado(1, "No se pudo conectar", Colors.Orange),
            [CodigoEstado.UserError] = new InfoEstado(2, "Usuario incorrecto", Colors.Red),
            [CodigoEstado.PassError] = new InfoEstado(3, "Contraseña incorrecta", Colors.Red),
        };
    }
}

using System.Collections.Generic;
using System.Net;

namespace SMX_A
{
    // Qué tan grave es un estado. Quien lo muestra decide el color: Error = rojo, Advertencia = amarillo, Informacion = verde.
    public enum Gravedad
    {
        Error,
        Advertencia,
        Informacion
    }

    // Catálogo de todos los estados de la app. El número es el código que ve el usuario (por ejemplo "Error 7").
    // Convención: 1-99 errores, 100-199 advertencias, 200-299 mensajes informativos.
    public enum CodigoEstado
    {
        // ---- Errores ----
        SinConexion = 1,
        CredencialesIncorrectas = 2,
        DemasiadosIntentos = 3,
        CuentaDeshabilitada = 4,
        SesionNoIniciada = 5,
        SesionCaducada = 6,
        SinPermisos = 7,
        CuotaExcedida = 8,
        ServidorNoDisponible = 9,
        DescargaFallida = 10,
        SubidaFallida = 11,
        BorradoFallido = 12,
        EnlaceNoAbierto = 13,
        ErrorDesconocido = 99,

        // ---- Advertencias ----
        UsuarioVacio = 101,
        PasswordVacia = 102,
        UsuarioYPasswordVacios = 103,
        FaltanDatosActividad = 104,
        EnlaceNoValido = 105,
        FaltanDatosExamen = 106,
        FechasIncoherentes = 107,

        // ---- Informativos ----
        ActividadAnadida = 201,
        ActividadEliminada = 202,
        ExamenEliminado = 203,
        ExamenAnadido = 204
    }

    // Lo que sabemos de cada código: el mensaje para el usuario y su gravedad
    public record InfoEstado(string Mensaje, Gravedad Gravedad);

    public static class Estados
    {
        private static readonly Dictionary<CodigoEstado, InfoEstado> _tabla = new()
        {
            // Errores
            [CodigoEstado.SinConexion] = new InfoEstado("No se pudo conectar con el servidor. Comprueba tu conexión a internet.", Gravedad.Error),
            [CodigoEstado.CredencialesIncorrectas] = new InfoEstado("Usuario o contraseña incorrectos.", Gravedad.Error),
            [CodigoEstado.DemasiadosIntentos] = new InfoEstado("Demasiados intentos fallidos. Espera unos minutos antes de volver a intentarlo.", Gravedad.Error),
            [CodigoEstado.CuentaDeshabilitada] = new InfoEstado("Esta cuenta está deshabilitada.", Gravedad.Error),
            [CodigoEstado.SesionNoIniciada] = new InfoEstado("Necesitas iniciar sesión como administrador para hacer esto.", Gravedad.Error),
            [CodigoEstado.SesionCaducada] = new InfoEstado("Tu sesión ha caducado. Vuelve a iniciar sesión.", Gravedad.Error),
            [CodigoEstado.SinPermisos] = new InfoEstado("No tienes permisos para realizar esta acción.", Gravedad.Error),
            [CodigoEstado.CuotaExcedida] = new InfoEstado("Se ha superado el límite de uso de la base de datos. Inténtalo más tarde.", Gravedad.Error),
            [CodigoEstado.ServidorNoDisponible] = new InfoEstado("El servidor no está disponible en este momento. Inténtalo más tarde.", Gravedad.Error),
            [CodigoEstado.DescargaFallida] = new InfoEstado("No se pudieron descargar los datos.", Gravedad.Error),
            [CodigoEstado.SubidaFallida] = new InfoEstado("No se pudo añadir la actividad.", Gravedad.Error),
            [CodigoEstado.BorradoFallido] = new InfoEstado("No se pudo eliminar el elemento.", Gravedad.Error),
            [CodigoEstado.EnlaceNoAbierto] = new InfoEstado("No se pudo abrir el enlace en el navegador.", Gravedad.Error),
            [CodigoEstado.ErrorDesconocido] = new InfoEstado("Ha ocurrido un error inesperado.", Gravedad.Error),

            // Advertencias
            [CodigoEstado.UsuarioVacio] = new InfoEstado("Introduce tu usuario.", Gravedad.Advertencia),
            [CodigoEstado.PasswordVacia] = new InfoEstado("Introduce tu contraseña.", Gravedad.Advertencia),
            [CodigoEstado.UsuarioYPasswordVacios] = new InfoEstado("Introduce un usuario y una contraseña.", Gravedad.Advertencia),
            [CodigoEstado.FaltanDatosActividad] = new InfoEstado("Rellena al menos el título y las dos fechas.", Gravedad.Advertencia),

            [CodigoEstado.FaltanDatosExamen] = new InfoEstado("Rellena al menos la asignatura y la fecha.", Gravedad.Advertencia),
            [CodigoEstado.FechasIncoherentes] = new InfoEstado("La fecha de entrega no puede ser anterior a la fecha de inicio.", Gravedad.Advertencia),
            [CodigoEstado.EnlaceNoValido] = new InfoEstado("El enlace de esta actividad está vacío o no es válido.", Gravedad.Advertencia),

            // Informativos
            [CodigoEstado.ActividadAnadida] = new InfoEstado("Actividad añadida correctamente.", Gravedad.Informacion),
            [CodigoEstado.ActividadEliminada] = new InfoEstado("Actividad eliminada correctamente.", Gravedad.Informacion),
            [CodigoEstado.ExamenAnadido] = new InfoEstado("Examen añadido correctamente.", Gravedad.Informacion),
            [CodigoEstado.ExamenEliminado] = new InfoEstado("Examen eliminado correctamente.", Gravedad.Informacion),
        };

        // Devuelve la información de un código. Si por error se pide uno que no está en la tabla, devuelve el error desconocido.
        public static InfoEstado Obtener(CodigoEstado codigo)
        {
            return _tabla.TryGetValue(codigo, out InfoEstado? info) ? info : _tabla[CodigoEstado.ErrorDesconocido];
        }

        // Traduce el código HTTP que responde Firestore a uno de nuestros códigos.
        // "porDefecto" es el que se usa cuando el HTTP no tiene una traducción concreta (por ejemplo DescargaFallida).
        public static CodigoEstado DesdeHttp(HttpStatusCode estado, CodigoEstado porDefecto)
        {
            int codigo = (int)estado;

            if (codigo == 401) return CodigoEstado.SesionCaducada;
            if (codigo == 403) return CodigoEstado.SinPermisos;
            if (codigo == 429) return CodigoEstado.CuotaExcedida;
            if (codigo >= 500) return CodigoEstado.ServidorNoDisponible;

            return porDefecto;
        }
    }
}

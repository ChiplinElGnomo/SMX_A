using Firebase.Auth;
using Firebase.Auth.Providers;
using SMX_A.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;





namespace SMX_A
{
    static class Firebasethings
    {

        private static readonly FirebaseAuthClient _fireAuth = new FirebaseAuthClient(new FirebaseAuthConfig {ApiKey = "AIzaSyDUU-TRbwdLg-0jmDNXKEYFYbaZIza0Y38", AuthDomain = "smx-activities-app.firebaseapp.com", Providers = new FirebaseAuthProvider[] { new EmailProvider() } });
        public static UserCredential? Sesion {  get; private set; }
        

        public static async Task<Resultado> IniciarSesionAsync(string email, string password)
        {
            try
            {
                Sesion = await _fireAuth.SignInWithEmailAndPasswordAsync(email, password);
                return Resultado.Exito();
            }
            catch (FirebaseAuthException ex)
            {
                System.Diagnostics.Debug.WriteLine($"{ex.Reason}: {ex.Message}");

                // Si la librería envuelve un fallo de red (sin respuesta del servidor), es un problema de conexión
                if (ex.InnerException is HttpRequestException red && red.StatusCode == null)
                {
                    return Resultado.Fallo(CodigoEstado.SinConexion);
                }

                // Traducimos el motivo que da Firebase a uno de nuestros códigos.
                // Cualquier otro motivo (contraseña mala, usuario inexistente...) lo tratamos como credenciales incorrectas.
                return Resultado.Fallo(ex.Reason.ToString() switch
                {
                    "TooManyAttempts" => CodigoEstado.DemasiadosIntentos,
                    "UserDisabled" => CodigoEstado.CuentaDeshabilitada,
                    _ => CodigoEstado.CredencialesIncorrectas
                });
            }
            catch (Exception ex) when (ex is HttpRequestException || ex is TaskCanceledException)
            {
                System.Diagnostics.Debug.WriteLine(ex.Message);
                return Resultado.Fallo(CodigoEstado.SinConexion);
            }
        }

        public static async Task<Resultado<List<Actividad>>> DownloadPacket(string PacketType)
        {
            Resultado<string> peticion = await PedirColeccionAsync(PacketType);
            if (!peticion.Ok)
            {
                return Resultado<List<Actividad>>.ConError(peticion.Error ?? CodigoEstado.ErrorDesconocido);
            }
            string jsonResponse = peticion.Valor ?? ""; //Texto Json en bruto con todos los documentos de la colección

            List<Actividad> ActivitiesPack = new List<Actividad>(); //Creo el objeto ActivitiesPack, una lista que contendra todas las actividades

            using (JsonDocument doc = JsonDocument.Parse(jsonResponse)) //Utilizo "using" para que se limpie la memoria al terminar la ejecucion, creo un objeto llamado doc tipo JsonDocument y le paso como valor el texto bruto anterior pocesado con Parse para que C# lo entienda. Esto se traduce en un texto con fomato Json entendible. 
            {
                JsonElement root = doc.RootElement; //coloca el elemento root (la llave principal) del json en una variable

                if (root.TryGetProperty("documents", out JsonElement documents)) //Si dentro de root hay un contenedor o propiedad documents ejecuta el codigo. Tambien coloca ese bloque documents en la variable documents igual que hizo antes con root.
                {
                    foreach (JsonElement document in documents.EnumerateArray()) //Ejecuta esto por cada bloque que hay en documents (document guarda cada una de las actividades en el bucle como JsonElement)
                    {
                        if (document.TryGetProperty("fields", out JsonElement fields)) //Si existe un campo "fields" dentro del bloque document (esa actividad), guarda el bloque fields en la variable fields como JsonElement
                        {
                            Actividad nuevaActividad = new Actividad(); //Crea un valor llamado nuevaActividad, que es = a Actividad.

                            string ObtenerTexto(string nombreCampo) //Creo una funcion para sacar los datos del objeto fields (dentro de fields estan los valores como Titulo, Asignatura etc...)
                            {
                                if (fields.TryGetProperty(nombreCampo, out JsonElement campo) && //Si el campo con ese nombre existe, lo guarda en la variable campo. Esto guarda el nombre del campo, po ejemplo Titulo o Asignatura.
                                    (campo.TryGetProperty("stringValue", out JsonElement valor)))  //Ademas necesita que ese campo tenga un valor, en este caso de tipo stringValue, si es asi lo guarda en la variable valor. Aqui iria el nombre del titulo o la asignatura anterior.
                                {
                                    return valor.GetString() ?? ""; //En caso de que el "if" sea correcto, convierte el valor en un string normal.
                                }
                                return ""; //En caso de no hacerse el "if", devuelve un valor vacio (no null si no un string vacio)
                            }

                            DateTime ObtenerFecha(string nombreCampo)
                            {
                                if (fields.TryGetProperty(nombreCampo, out JsonElement campo) && //Comprueba que hay un campo con el nombre dado, por ejemplo FechaInicio, y lo almacena en la variable temporal "campo" para usarlo en la siguiente linea
                                    (campo.TryGetProperty("timestampValue", out JsonElement valor)) && //Ademas, comprueba que este campo tiene un valor de tipo timestampValue y lo almacena en la variable temporal "valor"
                                    (valor.TryGetDateTime(out DateTime fecha))) //Intenta convertir el valor en un tipo DateTime reformateandolo, si lo consigue devuelve True y el condicional esta completo, si falla da false, el condicional falla y usa un valor "default" para evitar el crasheo
                                {
                                    return fecha.ToLocalTime();
                                }
                                return DateTime.MinValue;



                            }

                            //Aqui es donde se utiliza la mini funcion de arriba, buscando cada uno de los valores que tiene una actividad en firebase i los asigna al objeto nuevaActividad. Esto termina con el objeto nuevaActividad con todos los valores que debe tener una actividad asociados.
                            nuevaActividad.Titulo = ObtenerTexto("Titulo");
                            nuevaActividad.Asignatura = ObtenerTexto("Asignatura");
                            nuevaActividad.Descripcion = ObtenerTexto("Descripcion");
                            nuevaActividad.Url = ObtenerTexto("UrlEntrega");
                            nuevaActividad.FechaInicio = ObtenerFecha("FechaInicial");
                            nuevaActividad.FechaEntrega = ObtenerFecha("FechaEntrega");

                            //El campo "name" del documento trae la ruta completa (projects/.../documents/activities/ID). Nos quedamos solo con lo que hay tras la última "/", que es el ID.
                            if (document.TryGetProperty("name", out JsonElement nombreDocumento))
                            {
                                string ruta = nombreDocumento.GetString() ?? "";
                                nuevaActividad.Id = ruta.Substring(ruta.LastIndexOf('/') + 1);
                            }
                            

                            //Por ultimo, agarra el objeto entero nuevaActividad y lo mete en ActivitiesPack, que es una lista. IMPORTANTE: nuevaActividad es una copia de Actividad, osea el objeto final dentro de la lista son objetos tipo Actividad, nuevaActividad no sirve para nada mas que mover la Actividad a la lista.
                            ActivitiesPack.Add(nuevaActividad);
                        }
                    }
                }
            }
            return Resultado<List<Actividad>>.ConValor(ActivitiesPack);
        }

        // Freno de seguridad: máximo de páginas que pedimos de una colección, por si algo hiciera que el token no terminara nunca.
        private const int MaxPaginas = 100;

        // Pide a Firestore todos los documentos de una colección y devuelve el texto Json en bruto.
        // Lo comparten DownloadPacket (actividades) y DownloadExamenes, para no repetir la petición.
        // Firestore responde por "páginas" (un trozo de la colección cada vez). Si hay más, la respuesta trae un "nextPageToken"
        // y hay que volver a pedir con ese token hasta que deje de venir. Aquí juntamos todas las páginas en un solo Json
        // con la misma forma de siempre ({ "documents": [ ... ] }), así quien lo lee no tiene que enterarse de las páginas.
        private static async Task<Resultado<string>> PedirColeccionAsync(string coleccion)
        {
            string urlBase = $"https://firestore.googleapis.com/v1/projects/smx-activities-app/databases/(default)/documents/{coleccion}"; //Apuntamos a la url de la base de datos donde estan los datos que queremos
            using HttpClient client = new HttpClient(); //Crea una instancia que permite hacer peticiones http

            if (Sesion != null && Sesion.User != null)
            {
                string token = await Sesion.User.GetIdTokenAsync(); //Funcion de firebase que pide el token de acceso (se genera al iniciar sesion y caduca cada hora, pero esta funcion lo recarga)
                client.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}"); //Configura el paquete o peticion que se enviara a firebase
            }

            using MemoryStream salida = new MemoryStream();
            using (Utf8JsonWriter escritor = new Utf8JsonWriter(salida)) //Va escribiendo el Json combinado de todas las páginas
            {
                escritor.WriteStartObject();
                escritor.WriteStartArray("documents");

                string? tokenPagina = null; //null = pedimos la primera página
                int paginas = 0;

                do
                {
                    string url = tokenPagina == null ? urlBase : $"{urlBase}?pageToken={Uri.EscapeDataString(tokenPagina)}";

                    HttpResponseMessage response;
                    try
                    {
                        response = await client.GetAsync(url); //Hace la peticion, recibe un paquete con los datos y los guarda en response
                    }
                    catch (Exception ex) when (ex is HttpRequestException || ex is TaskCanceledException)
                    {
                        return Resultado<string>.ConError(CodigoEstado.SinConexion);
                    }

                    //Si Firestore responde con un error (403, 429, 500...) lo traducimos a un código y no seguimos. Antes esto se leía como "no hay actividades".
                    //Si falla a mitad de las páginas también paramos con error: mejor un aviso que una lista incompleta sin decir nada.
                    if (!response.IsSuccessStatusCode)
                    {
                        return Resultado<string>.ConError(Estados.DesdeHttp(response.StatusCode, CodigoEstado.DescargaFallida));
                    }

                    string jsonPagina = await response.Content.ReadAsStringAsync(); //Desempaqueta los datos recibidos y los guarda en la variable jsonPagina, que guarda el texto Json en bruto

                    using JsonDocument pagina = JsonDocument.Parse(jsonPagina);

                    if (pagina.RootElement.TryGetProperty("documents", out JsonElement documentos))
                    {
                        foreach (JsonElement documento in documentos.EnumerateArray())
                        {
                            documento.WriteTo(escritor); //Copia el documento tal cual al Json combinado
                        }
                    }

                    //Si hay más páginas, Firestore manda el token para pedir la siguiente. Si no viene, ya hemos terminado.
                    tokenPagina = pagina.RootElement.TryGetProperty("nextPageToken", out JsonElement siguiente)
                        ? siguiente.GetString()
                        : null;
                    paginas++;
                }
                while (!string.IsNullOrEmpty(tokenPagina) && paginas < MaxPaginas);

                escritor.WriteEndArray();
                escritor.WriteEndObject();
            } //Al cerrar este bloque el escritor termina de volcar todo en "salida"

            return Resultado<string>.ConValor(Encoding.UTF8.GetString(salida.ToArray()));
        }

        // Igual que DownloadPacket, pero para exámenes: cada examen tiene Asignatura, Fecha y extra_info
        public static async Task<Resultado<List<Examen>>> DownloadExamenes(string packetType)
        {
            Resultado<string> peticion = await PedirColeccionAsync(packetType);
            if (!peticion.Ok)
            {
                return Resultado<List<Examen>>.ConError(peticion.Error ?? CodigoEstado.ErrorDesconocido);
            }

            List<Examen> examenes = new List<Examen>();

            using (JsonDocument doc = JsonDocument.Parse(peticion.Valor ?? "{}"))
            {
                if (doc.RootElement.TryGetProperty("documents", out JsonElement documentos))
                {
                    foreach (JsonElement documento in documentos.EnumerateArray())
                    {
                        if (documento.TryGetProperty("fields", out JsonElement campos))
                        {
                            Examen examen = new Examen();
                            examen.Id = LeerId(documento);
                            examen.Asignatura = LeerTexto(campos, "Asignatura");
                            examen.Fecha = LeerFecha(campos, "Fecha");
                            examen.ExtraInfo = LeerTexto(campos, "extra_info");
                            examenes.Add(examen);
                        }
                    }
                }
            }

            return Resultado<List<Examen>>.ConValor(examenes);
        }

        // Funciones auxiliares para leer los valores de un documento de Firestore (cada valor viene envuelto en su tipo)
        private static string LeerTexto(JsonElement campos, string nombreCampo)
        {
            if (campos.TryGetProperty(nombreCampo, out JsonElement campo) &&
                campo.TryGetProperty("stringValue", out JsonElement valor))
            {
                return valor.GetString() ?? "";
            }
            return "";
        }

        private static DateTime LeerFecha(JsonElement campos, string nombreCampo)
        {
            if (campos.TryGetProperty(nombreCampo, out JsonElement campo) &&
                campo.TryGetProperty("timestampValue", out JsonElement valor) &&
                valor.TryGetDateTime(out DateTime fecha))
            {
                return fecha.ToLocalTime();
            }
            return DateTime.MinValue; // no se pudo leer la fecha
        }

        // El campo "name" del documento trae la ruta completa (projects/.../documents/examenes/ID). El ID es lo que hay tras la última "/".
        private static string LeerId(JsonElement documento)
        {
            if (documento.TryGetProperty("name", out JsonElement nombre))
            {
                string ruta = nombre.GetString() ?? "";
                return ruta.Substring(ruta.LastIndexOf('/') + 1);
            }
            return "";
        }

        // Sube una actividad nueva. Solo prepara los campos; el envío lo hace SubirDocumentoAsync.
        public static Task<Resultado> SubirActividadAsync(string packetType, Actividad actividad)
        {
            var campos = new Dictionary<string, object>
            {
                ["Titulo"] = new { stringValue = actividad.Titulo ?? "" },
                ["Asignatura"] = new { stringValue = actividad.Asignatura ?? "" },
                ["Descripcion"] = new { stringValue = actividad.Descripcion ?? "" },
                ["UrlEntrega"] = new { stringValue = actividad.Url ?? "" },
                ["FechaInicial"] = new { timestampValue = actividad.FechaInicio.ToUniversalTime().ToString("o") },
                ["FechaEntrega"] = new { timestampValue = actividad.FechaEntrega.ToUniversalTime().ToString("o") }
            };

            return SubirDocumentoAsync(packetType, campos);
        }

        // Sube un examen nuevo (los nombres de campo deben coincidir con los que lee DownloadExamenes)
        public static Task<Resultado> SubirExamenAsync(string packetType, Examen examen)
        {
            var campos = new Dictionary<string, object>
            {
                ["Asignatura"] = new { stringValue = examen.Asignatura ?? "" },
                ["Fecha"] = new { timestampValue = examen.Fecha.ToUniversalTime().ToString("o") },
                ["extra_info"] = new { stringValue = examen.ExtraInfo ?? "" }
            };

            return SubirDocumentoAsync(packetType, campos);
        }

        // Envía un documento nuevo a una colección. Lo comparten la subida de actividades y la de exámenes.
        private static async Task<Resultado> SubirDocumentoAsync(string packetType, Dictionary<string, object> campos)
        {
            if (Sesion?.User == null)
            {
                return Resultado.Fallo(CodigoEstado.SesionNoIniciada);
            }

            string url = $"https://firestore.googleapis.com/v1/projects/smx-activities-app/databases/(default)/documents/{packetType}";

            var cuerpo = new { fields = campos };

            string json = JsonSerializer.Serialize(cuerpo);
            var contenido = new StringContent(json, Encoding.UTF8, "application/json");

            try
            {
                using HttpClient client = new HttpClient();

                string token = await Sesion.User.GetIdTokenAsync();
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

                HttpResponseMessage response = await client.PostAsync(url, contenido);

                if (!response.IsSuccessStatusCode)
                {
                    string error = await response.Content.ReadAsStringAsync();
                    System.Diagnostics.Debug.WriteLine(error);
                    return Resultado.Fallo(Estados.DesdeHttp(response.StatusCode, CodigoEstado.SubidaFallida));
                }

                return Resultado.Exito();
            }
            catch (FirebaseAuthException ex)
            {
                // No se pudo renovar el token de la sesión
                System.Diagnostics.Debug.WriteLine(ex.Message);
                return Resultado.Fallo(CodigoEstado.SesionCaducada);
            }
            catch (Exception ex) when (ex is HttpRequestException || ex is TaskCanceledException)
            {
                System.Diagnostics.Debug.WriteLine(ex.Message);
                return Resultado.Fallo(CodigoEstado.SinConexion);
            }
        }

        // Borra un documento concreto de la colección. Solo funciona con sesión de admin (las reglas de Firestore lo exigen).
        public static async Task<Resultado> BorrarActividadAsync(string packetType, string id)
        {
            if (Sesion?.User == null)
            {
                return Resultado.Fallo(CodigoEstado.SesionNoIniciada);
            }
            if (string.IsNullOrEmpty(id))
            {
                return Resultado.Fallo(CodigoEstado.BorradoFallido);
            }

            // Misma URL que para subir, pero terminando en el ID del documento que queremos borrar
            string url = $"https://firestore.googleapis.com/v1/projects/smx-activities-app/databases/(default)/documents/{packetType}/{id}";

            try
            {
                using HttpClient client = new HttpClient();

                string token = await Sesion.User.GetIdTokenAsync();
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

                // DELETE = "borra este documento" (hermano de GET y POST)
                HttpResponseMessage response = await client.DeleteAsync(url);

                if (!response.IsSuccessStatusCode)
                {
                    string error = await response.Content.ReadAsStringAsync();
                    System.Diagnostics.Debug.WriteLine(error);
                    return Resultado.Fallo(Estados.DesdeHttp(response.StatusCode, CodigoEstado.BorradoFallido));
                }

                return Resultado.Exito();
            }
            catch (FirebaseAuthException ex)
            {
                System.Diagnostics.Debug.WriteLine(ex.Message);
                return Resultado.Fallo(CodigoEstado.SesionCaducada);
            }
            catch (Exception ex) when (ex is HttpRequestException || ex is TaskCanceledException)
            {
                System.Diagnostics.Debug.WriteLine(ex.Message);
                return Resultado.Fallo(CodigoEstado.SinConexion);
            }
        }

        // Recibe la lista ya descargada, borra de Firestore las actividades cuya fecha de entrega es anterior a hoy
        // y devuelve la lista sin las que se han borrado. Así no hace falta descargar dos veces.
        // Es una limpieza silenciosa: si un borrado falla, esa actividad simplemente se queda en la lista.
        public static async Task<List<Actividad>> BorrarCaducadasAsync(string packetType, List<Actividad> actividades)
        {
            List<Actividad> restantes = new List<Actividad>();

            foreach (Actividad actividad in actividades)
            {
                // Protección: DateTime.MinValue significa "no se pudo leer la fecha". Nunca borramos en ese caso.
                // Comparamos solo el día (.Date): una actividad del día 26 sigue viva durante todo el 26 y caduca el 27.
                bool caducada = actividad.FechaEntrega != DateTime.MinValue
                                && actividad.FechaEntrega.Date < DateTime.Today;

                if (caducada && (await BorrarActividadAsync(packetType, actividad.Id ?? "")).Ok)
                {
                    continue; // borrada: no la añadimos a la lista que se mostrará
                }

                restantes.Add(actividad);
            }

            return restantes;
        }
    }
}

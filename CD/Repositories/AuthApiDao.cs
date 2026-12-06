using System;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;

namespace CD.Repositories
{
    public class AuthApiDao
    {
        private readonly ApiClient _api = new();

        public async Task<LoginRespuestaDto> IniciarSesionAsync(string correo, string password)
        {
            var payload = new
            {
                Correo = correo.Trim(),
                Username = correo.Trim(),
                Password = password
            };

            try
            {
                var respuesta = await _api.PostAsync<object, LoginRespuestaDto>("api/Auth/Login", payload);

                if (respuesta == null || string.IsNullOrWhiteSpace(respuesta.Token))
                    throw new Exception("La API no devolvió un token de autenticación válido.");

                // Configurar el JWT automáticamente para todas las llamadas siguientes de la aplicación
                _api.SetToken(respuesta.Token);

                // Guardar la sesión global
                SesionActual.Iniciar(respuesta);

                return respuesta;
            }
            catch (HttpRequestException ex)
            {
                string mensaje = ExtraerMensajeError(ex.Message);
                throw new Exception(mensaje, ex);
            }
        }

        public void CerrarSesion()
        {
            SesionActual.Cerrar();
        }

        private static string ExtraerMensajeError(string errorHttp)
        {
            int inicioJson = errorHttp.IndexOf('{');
            if (inicioJson >= 0)
            {
                try
                {
                    string json = errorHttp.Substring(inicioJson);
                    using var doc = JsonDocument.Parse(json);
                    if (doc.RootElement.TryGetProperty("message", out var msgProp))
                        return msgProp.GetString() ?? "Credenciales inválidas.";
                }
                catch
                {
                    // Si no es JSON válido, mostramos un mensaje amigable
                }
            }

            if (errorHttp.Contains("401"))
                return "Correo o contraseña incorrectos.";

            return "No se pudo conectar con el servidor de autenticación. Verifique que la API esté ejecutándose.";
        }
    }

    public class LoginRespuestaDto
    {
        public string Message { get; set; } = string.Empty;
        public string Token { get; set; } = string.Empty;
        public DateTime ExpiresAt { get; set; }
        public UsuarioSesionDto? Usuario { get; set; }
    }

    public class UsuarioSesionDto
    {
        public int Id { get; set; }
        public int PersonaId { get; set; }
        public string Correo { get; set; } = string.Empty;
        public string Rol { get; set; } = string.Empty;
        public int LPerfiles_id { get; set; }
    }

    public static class SesionActual
    {
        public static string Token { get; private set; } = string.Empty;
        public static int UsuarioId { get; private set; }
        public static int PersonaId { get; private set; }
        public static string Correo { get; private set; } = string.Empty;
        public static string Rol { get; private set; } = string.Empty;
        public static int PerfilId { get; private set; }
        public static bool EstaAutenticado => !string.IsNullOrWhiteSpace(Token);

        public static void Iniciar(LoginRespuestaDto respuesta)
        {
            Token = respuesta.Token;
            if (respuesta.Usuario != null)
            {
                UsuarioId = respuesta.Usuario.Id;
                PersonaId = respuesta.Usuario.PersonaId;
                Correo = respuesta.Usuario.Correo;
                Rol = respuesta.Usuario.Rol;
                PerfilId = respuesta.Usuario.LPerfiles_id;
            }
        }

        public static void Cerrar()
        {
            Token = string.Empty;
            UsuarioId = 0;
            PersonaId = 0;
            Correo = string.Empty;
            Rol = string.Empty;
            PerfilId = 0;
        }
    }
}
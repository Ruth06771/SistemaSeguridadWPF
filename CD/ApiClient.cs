
using System;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using System.Threading.Tasks;

namespace CD.Repositories
{
    public class ApiClient
    {
        private static readonly HttpClient _httpClient = new()
        {
            BaseAddress = new Uri("http://localhost:5293/"),
            Timeout = TimeSpan.FromSeconds(30)
        };

        private static readonly JsonSerializerOptions _jsonOptions = new()
        {
            PropertyNameCaseInsensitive = true
        };

        // Configurar la dirección antes de realizar peticiones.
        public static void ConfigurarBaseAddress(string direccion)
        {
            if (!Uri.TryCreate(direccion, UriKind.Absolute, out Uri? uri))
                throw new ArgumentException("La dirección de la API no es válida.");

            if (uri.Scheme != Uri.UriSchemeHttp &&
                uri.Scheme != Uri.UriSchemeHttps)
                throw new ArgumentException("La API debe utilizar HTTP o HTTPS.");

            _httpClient.BaseAddress = uri;
        }

        // Configurar JWT cuando implementemos autenticación.
        public void SetToken(string token)
        {
            _httpClient.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", token);
        }

        public async Task<T?> GetAsync<T>(string endpoint)
        {
            using HttpResponseMessage response =
                await _httpClient.GetAsync(endpoint);

            return await ProcesarRespuesta<T>(response);
        }

        public async Task<TResponse?> PostAsync<TRequest, TResponse>(
            string endpoint,
            TRequest data)
        {
            using HttpResponseMessage response =
                await _httpClient.PostAsJsonAsync(endpoint, data);

            return await ProcesarRespuesta<TResponse>(response);
        }

        public async Task<TResponse?> PutAsync<TRequest, TResponse>(
            string endpoint,
            TRequest data)
        {
            using HttpResponseMessage response =
                await _httpClient.PutAsJsonAsync(endpoint, data);

            return await ProcesarRespuesta<TResponse>(response);
        }

        public async Task<bool> DeleteAsync(string endpoint)
        {
            using HttpResponseMessage response =
                await _httpClient.DeleteAsync(endpoint);

            await ValidarRespuesta(response);
            return true;
        }

        public async Task<bool> DeleteWithBodyAsync<TRequest>(
            string endpoint,
            TRequest data)
        {
            using var request = new HttpRequestMessage(
                HttpMethod.Delete, endpoint)
            {
                Content = JsonContent.Create(data)
            };

            using HttpResponseMessage response =
                await _httpClient.SendAsync(request);

            await ValidarRespuesta(response);
            return true;
        }

        private static async Task<T?> ProcesarRespuesta<T>(
            HttpResponseMessage response)
        {
            await ValidarRespuesta(response);

            string contenido =
                await response.Content.ReadAsStringAsync();

            if (string.IsNullOrWhiteSpace(contenido))
                return default;

            try
            {
                if (typeof(T) == typeof(int) &&
                    int.TryParse(contenido, out int valor))
                {
                    return (T)(object)valor;
                }

                return JsonSerializer.Deserialize<T>(
                    contenido, _jsonOptions);
            }
            catch (JsonException ex)
            {
                throw new Exception(
                    "La API respondió, pero el JSON no coincide con el DTO esperado.",
                    ex);
            }
        }

        private static async Task ValidarRespuesta(
            HttpResponseMessage response)
        {
            if (response.IsSuccessStatusCode)
                return;

            string contenido =
                await response.Content.ReadAsStringAsync();

            throw new HttpRequestException(
                $"Error HTTP {(int)response.StatusCode} " +
                $"({response.ReasonPhrase}). {contenido}");
        }
    }
}

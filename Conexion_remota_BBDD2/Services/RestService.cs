using System.Net.Http.Json;
using System.Text.Json;
using Conexion_remota_BBDD2.Models; // <--- Fíjate en el 2

namespace Conexion_remota_BBDD2.Services // <--- Fíjate en el 2
{
    public class RestService
    {
        private readonly HttpClient _client;
        private readonly JsonSerializerOptions _serializerOptions;

        // Ahora sí reconocerá 'Constants' porque comparten el namespace 'Conexion_remota_BBDD2'
        private string _baseUrl = $"{Constants.SupabaseUrl}/rest/v1/registros";

        public RestService()
        {
            _client = new HttpClient();
            _client.DefaultRequestHeaders.Add("apikey", Constants.ApiKey);
            _client.DefaultRequestHeaders.Add("Authorization", $"Bearer {Constants.ApiKey}");

            _serializerOptions = new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
                WriteIndented = true
            };
        }

        public async Task<List<RegistroDiario>> GetRegistrosAsync()
        {
            try
            {
                var response = await _client.GetAsync($"{_baseUrl}?select=*&order=fecha.desc");
                if (response.IsSuccessStatusCode)
                    return await response.Content.ReadFromJsonAsync<List<RegistroDiario>>();
            }
            catch (Exception ex) { System.Diagnostics.Debug.WriteLine($"Error: {ex.Message}"); }
            return new List<RegistroDiario>();
        }

        public async Task AddRegistroAsync(RegistroDiario item)
        {
            try { await _client.PostAsJsonAsync(_baseUrl, item); }
            catch (Exception ex) { System.Diagnostics.Debug.WriteLine($"Error: {ex.Message}"); }
        }

        public async Task DeleteRegistroAsync(int id)
        {
            try { await _client.DeleteAsync($"{_baseUrl}?id=eq.{id}"); }
            catch (Exception ex) { System.Diagnostics.Debug.WriteLine($"Error: {ex.Message}"); }
        }
    }
}
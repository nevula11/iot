using System.Collections.Generic;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using websimulador.Model;

namespace websimulador.Services
{
    public class SupabaseService
    {
        private readonly HttpClient _http;
        private readonly string _tableUrl;

        public SupabaseService(HttpClient http, IConfiguration configuration)
        {
            _http = http;
            var url = configuration["Supabase:Url"] ?? string.Empty;
            var anonKey = configuration["Supabase:AnonKey"] ?? string.Empty;

            // Expect table named "sensordata" or change accordingly
            _tableUrl = string.IsNullOrEmpty(url) ? string.Empty : url.TrimEnd('/') + "/rest/v1/sensordata";

            if (!string.IsNullOrEmpty(anonKey))
            {
                _http.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", anonKey);
            }

            // Supabase requires the API key also in the apikey header for some requests
            if (!string.IsNullOrEmpty(anonKey) && !_http.DefaultRequestHeaders.Contains("apikey"))
            {
                _http.DefaultRequestHeaders.Add("apikey", anonKey);
            }

            // Prefer JSON
            if (!_http.DefaultRequestHeaders.Accept.Contains(new MediaTypeWithQualityHeaderValue("application/json")))
            {
                _http.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
            }
        }

        public async Task<List<SensorData>> GetAllAsync()
        {
            if (string.IsNullOrEmpty(_tableUrl)) return new List<SensorData>();

            // Supabase REST: GET /rest/v1/<table>?select=*
            var url = _tableUrl + "?select=*";
            try
            {
                var result = await _http.GetFromJsonAsync<List<SensorData>>(url);
                return result ?? new List<SensorData>();
            }
            catch
            {
                return new List<SensorData>();
            }
        }
    }
}

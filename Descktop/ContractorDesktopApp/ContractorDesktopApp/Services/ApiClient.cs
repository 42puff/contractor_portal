using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using ContractorDesktopApp.Models;
using System.Net.Http.Json;

namespace ContractorDesktopApp.Services
{
    public class ApiClient
    {
        private readonly HttpClient _httpClient;

        public ApiClient()
        {
            _httpClient = new HttpClient
            {
                BaseAddress = new Uri(AppConfig.BaseUrl)
            };
        }

        public async Task<List<Server>> GetServersAsync()
        {
            var servers = await _httpClient.GetFromJsonAsync<List<Server>>(
                "/api/servers.php"
            );

            return servers ?? new List<Server>();
        }

        public async Task<ApiResponse> CreateContractorAsync(
            ContractorRequest contractor
        )
        {
            var response = await _httpClient.PostAsJsonAsync(
                "/api/contractors.php",
                contractor
            );

            var result = await response.Content.ReadFromJsonAsync<ApiResponse>();

            if (result == null)
            {
                throw new Exception("Пустой ответ от сервера");
            }

            if (!response.IsSuccessStatusCode || result.status == "error")
            {
                throw new Exception(result.message ?? "Ошибка создания контрагента");
            }

            return result;
        }
    }
}
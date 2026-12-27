using BL_CodeGuardAI.Shared.DTOs;
using BL_CodeGuardAI.Shared.Interfaces;
using System.Net.Http.Json;

namespace BL_CodeGuardAI.Client.Services
{
    public class ClientAuditService : IAuditService
    {
        private readonly HttpClient _httpClient;

        public ClientAuditService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<AuditReport> AnalyzeCodeAsync(AuditRequest request)
        {
            var response = await _httpClient.PostAsJsonAsync("api/audit/analyze", request);
            var result = await response.Content.ReadFromJsonAsync<AuditReport>();

            return result ?? new AuditReport { Success = false, ErrorMessage = "Erreur de communication avec le serveur." };
        }
    }
}

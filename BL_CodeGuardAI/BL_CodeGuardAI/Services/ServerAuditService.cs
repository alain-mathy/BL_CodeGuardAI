using BL_CodeGuardAI.Shared.DTOs;
using BL_CodeGuardAI.Shared.Interfaces;
using System.Text;
using System.Text.Json;

namespace BL_CodeGuardAI.Services
{
    public class ServerAuditService : IAuditService
    {
        private readonly IConfiguration _config;
        private readonly HttpClient _httpClient;

        public ServerAuditService(IConfiguration config, IHttpClientFactory httpClientFactory)
        {
            _config = config;
            _httpClient = httpClientFactory.CreateClient();
        }

        public async Task<AuditReport> AnalyzeCodeAsync(AuditRequest request)
        {
            var apiKey = _config["Gemini:ApiKey"];
            if (string.IsNullOrEmpty(apiKey))
                return new AuditReport { Success = false, ErrorMessage = "Clé API Gemini manquante." };

            if (string.IsNullOrWhiteSpace(request.SourceCode))
                return new AuditReport { Success = false, ErrorMessage = "Le code source est vide." };

            var host = string.Join(".", "generativelanguage", "googleapis", "com");
            var url = $"https://{host}/v1beta/models/gemini-3.5-flash-lite:generateContent?key={apiKey}";

            var prompt = $@"Tu es un Lead Developer C# / .NET spécialisé en cybersécurité (OWASP), performance et Clean Code.
                Analyse le fichier '{request.FileName}' ci-dessous. Identifie les failles de sécurité, problèmes de performance et violations des bonnes pratiques C#.
                Fournis également une version complète et refactorisée du code corrigeant tous les problèmes relevés.

                Code à analyser :
                {request.SourceCode}";

            // Définition du contrat JSON strict imposé à Gemini (Structured Outputs)
            var payload = new
            {
                contents = new[]
                {
                new { parts = new[] { new { text = prompt } } }
            },
                generationConfig = new
                {
                    responseMimeType = "application/json",
                    responseSchema = new
                    {
                        type = "OBJECT",
                        properties = new
                        {
                            summary = new { type = "STRING", description = "Résumé global de la qualité du code en 2 ou 3 phrases." },
                            issues = new
                            {
                                type = "ARRAY",
                                items = new
                                {
                                    type = "OBJECT",
                                    properties = new
                                    {
                                        lineNumber = new { type = "INTEGER" },
                                        category = new { type = "STRING", description = "Security, Performance, ou CleanCode" },
                                        severity = new { type = "STRING", description = "High, Medium, ou Low" },
                                        title = new { type = "STRING" },
                                        description = new { type = "STRING" },
                                        suggestedFix = new { type = "STRING" }
                                    },
                                    required = new[] { "lineNumber", "category", "severity", "title", "description", "suggestedFix" }
                                }
                            },
                            refactoredCode = new { type = "STRING", description = "Le code C# complet et corrigé." }
                        },
                        required = new[] { "summary", "issues", "refactoredCode" }
                    }
                }
            };

            var content = new StringContent(JsonSerializer.Serialize(payload), Encoding.UTF8, "application/json");
            var response = await _httpClient.PostAsync(url, content);
            var jsonResponse = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
                return new AuditReport { Success = false, ErrorMessage = $"Erreur Google ({(int)response.StatusCode}) : {jsonResponse}" };

            try
            {
                using var doc = JsonDocument.Parse(jsonResponse);
                var rawJsonResult = doc.RootElement
                    .GetProperty("candidates")[0]
                    .GetProperty("content")
                    .GetProperty("parts")[0]
                    .GetProperty("text")
                    .GetString();

                if (string.IsNullOrWhiteSpace(rawJsonResult))
                    return new AuditReport { Success = false, ErrorMessage = "Réponse vide de l'IA." };

                var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
                var report = JsonSerializer.Deserialize<AuditReport>(rawJsonResult, options);

                if (report == null)
                    return new AuditReport { Success = false, ErrorMessage = "Impossible de désérialiser le rapport." };

                // Logique métier C# : Calcul déterministe du score de qualité
                report.QualityScore = CalculateQualityScore(report.Issues);
                report.Success = true;

                return report;
            }
            catch (Exception ex)
            {
                return new AuditReport { Success = false, ErrorMessage = $"Erreur de parsing JSON : {ex.Message}" };
            }
        }

        private int CalculateQualityScore(List<CodeIssue> issues)
        {
            int score = 100;
            foreach (var issue in issues)
            {
                score -= issue.Severity.ToLowerInvariant() switch
                {
                    "high" => 25,
                    "medium" => 10,
                    "low" => 5,
                    _ => 5
                };
            }
            return Math.Max(0, score);
        }
    }
}

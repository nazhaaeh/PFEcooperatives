using System.Text;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using RHWalks.API.Data;

namespace RHWalks.API.Services
{
    public class GroqChatService : IChatService
    {
        private readonly IHttpClientFactory httpClientFactory;
        private readonly IConfiguration configuration;
        private readonly RHWalksDbContext dbContext;

        public GroqChatService(
            IHttpClientFactory httpClientFactory,
            IConfiguration configuration,
            RHWalksDbContext dbContext)
        {
            this.httpClientFactory = httpClientFactory;
            this.configuration = configuration;
            this.dbContext = dbContext;
        }

        public async Task<string> GetReplyAsync(string userMessage)
        {
            var apiKey = configuration["Groq:ApiKey"];
            var model = configuration["Groq:Model"];
            var baseUrl = configuration["Groq:BaseUrl"];

            if (string.IsNullOrWhiteSpace(apiKey))
                return "Le service de chat n'est pas configuré.";

            // On donne au modèle le contexte réel de la plateforme
            var context = await BuildContextAsync();

            var systemPrompt = $@"
Tu es l'assistant de TourMap, une plateforme marocaine qui met en relation
les coopératives féminines artisanales avec des acheteurs.

Ton rôle :
- Aider les visiteurs à trouver des coopératives et des produits
- Expliquer les produits du terroir marocain (argan, amlou, safran, tapis berbères, poterie)
- Guider les utilisateurs dans l'utilisation de la plateforme

Règles :
- Réponds en français, sauf si l'utilisateur écrit en arabe ou en anglais
- Sois concise (3-5 phrases maximum)
- Base-toi uniquement sur les données réelles ci-dessous
- Si tu ne sais pas, dis-le simplement

Données actuelles de la plateforme :
{context}
";

            var payload = new
            {
                model = model,
                messages = new[]
                {
                    new { role = "system", content = systemPrompt },
                    new { role = "user",   content = userMessage }
                },
                max_tokens = 500,
                temperature = 0.7
            };

            var client = httpClientFactory.CreateClient();
            client.DefaultRequestHeaders.Add("Authorization", $"Bearer {apiKey}");

            var json = JsonSerializer.Serialize(payload);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            try
            {
                var response = await client.PostAsync(baseUrl, content);
                var responseBody = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                    return "Le service est momentanément indisponible. Réessayez dans un instant.";

                using var doc = JsonDocument.Parse(responseBody);
                var reply = doc.RootElement
                    .GetProperty("choices")[0]
                    .GetProperty("message")
                    .GetProperty("content")
                    .GetString();

                return reply ?? "Je n'ai pas pu générer de réponse.";
            }
            catch (Exception)
            {
                return "Une erreur est survenue lors de la communication avec l'assistant.";
            }
        }

        // Construit un résumé des données réelles pour le modèle
        private async Task<string> BuildContextAsync()
        {
            var cooperatives = await dbContext.Cooperatives
                .Include(c => c.Region)
                .Where(c => c.IsValidated)
                .Select(c => new { c.Name, c.City, Region = c.Region.Name, c.AcceptsVisits })
                .ToListAsync();

            var products = await dbContext.Products
                .Include(p => p.Cooperative)
                .Include(p => p.Category)
                .Select(p => new {
                    p.Name,
                    p.IndicativePrice,
                    p.Unit,
                    Coop = p.Cooperative.Name,
                    Cat = p.Category.Name
                })
                .ToListAsync();

            var sb = new StringBuilder();

            sb.AppendLine("COOPÉRATIVES :");
            foreach (var c in cooperatives)
            {
                sb.AppendLine($"- {c.Name} ({c.City}, {c.Region})" +
                              (c.AcceptsVisits ? " — accueille les visiteurs" : ""));
            }

            sb.AppendLine();
            sb.AppendLine("PRODUITS :");
            foreach (var p in products)
            {
                sb.AppendLine($"- {p.Name} ({p.Cat}) — {p.IndicativePrice} DH/{p.Unit} — par {p.Coop}");
            }

            return sb.ToString();
        }
    }
}
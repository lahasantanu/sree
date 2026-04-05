using Newtonsoft.Json;
using System;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;

namespace XLRaterCore.AI
{
    public class AiInsightsService
    {
        private readonly HttpClient _http;

        public AiInsightsService()
        {
            System.Net.ServicePointManager.SecurityProtocol =
                System.Net.SecurityProtocolType.Tls12;

            _http = OpenAiHttp.Client;

            if (_http.DefaultRequestHeaders.Authorization == null)
            {
                var apiKey = Environment.GetEnvironmentVariable("OPENAI_API_KEY");

                if (string.IsNullOrWhiteSpace(apiKey))
                    throw new Exception("OPENAI_API_KEY not set.");

                _http.DefaultRequestHeaders.Authorization =
                    new AuthenticationHeaderValue("Bearer", apiKey);
            }
        }

        public async Task<string> GenerateInsightsAsync(string dataPreview, InsightMode mode)
        {
            if (string.IsNullOrWhiteSpace(dataPreview))
                throw new ArgumentException("Data preview is empty.", nameof(dataPreview));

            var prompt = InsightsPromptBuilder.Build(dataPreview, mode);

            var payload = new
            {
                model = "gpt-4.1-mini",

                messages = new[]
                {
                    new
                    {
                        role = "system",
                        content =
@"You are a financial and data analyst.
Generate clear insights from tabular data.
Be concise and practical."
                    },
                    new { role = "user", content = prompt }
                },

                temperature = 0.2,
                max_tokens = 800
            };

            var json = JsonConvert.SerializeObject(payload);

            using (var response = await _http.PostAsync(
                "https://api.openai.com/v1/chat/completions",
                new StringContent(json, Encoding.UTF8, "application/json")))
            {
                var result = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                    throw new Exception("OpenAI error: " + result);

                dynamic obj = JsonConvert.DeserializeObject(result);

                string insight = obj?.choices?[0]?.message?.content?.ToString();

                if (string.IsNullOrWhiteSpace(insight))
                {
                    var finish = obj?.choices?[0]?.finish_reason?.ToString();
                    throw new Exception($"AI returned empty insights. Finish reason: {finish}");
                }

                return insight.Trim();
            }
        }
    }
}
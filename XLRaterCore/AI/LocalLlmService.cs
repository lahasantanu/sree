using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Linq;

namespace XLRaterCore.AI
{
    public class LocalLlmService
    {
        private readonly HttpClient _http;

        private const string CompletionEndpoint = "http://127.0.0.1:8080/completion";
        private const string EmbeddingEndpoint = "http://127.0.0.1:8080/embedding";

        public LocalLlmService()
        {
            _http = new HttpClient
            {
                Timeout = TimeSpan.FromMinutes(5)
            };
        }

        // =====================================================
        // SQL GENERATION
        // =====================================================

        public async Task<string> GenerateAsync(string prompt)
        {
            if (string.IsNullOrWhiteSpace(prompt))
                throw new ArgumentException("Prompt is empty.");

            LocalAiRuntime.EnsureServerRunning();

            var payload = new
            {
                prompt = prompt,

                // tuned for deterministic SQL
                n_predict = 250,
                temperature = 0.05,
                top_k = 40,
                top_p = 0.9,
                repeat_penalty = 1.1,

                stop = new[] { "```", "\n\n\n" }
            };

            var json = JsonConvert.SerializeObject(payload);

            HttpResponseMessage response;

            try
            {
                response = await _http.PostAsync(
                    CompletionEndpoint,
                    new StringContent(json, Encoding.UTF8, "application/json"));
            }
            catch (Exception ex)
            {
                throw new Exception("Offline AI server not reachable. Ensure llama-server is running.", ex);
            }

            var result = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
                throw new Exception($"Offline AI server error ({response.StatusCode}): {result}");

            if (string.IsNullOrWhiteSpace(result))
                throw new Exception("Offline AI returned empty response.");

            return ParseSqlFromResponse(result);
        }

        // =====================================================
        // PARSE RESPONSE
        // =====================================================

        private string ParseSqlFromResponse(string json)
        {
            try
            {
                var obj = JObject.Parse(json);

                string text = null;

                // llama.cpp standard
                if (obj["content"] != null)
                    text = obj["content"].ToString();

                // completion API
                else if (obj["choices"]?[0]?["text"] != null)
                    text = obj["choices"][0]["text"].ToString();

                // chat format
                else if (obj["choices"]?[0]?["message"]?["content"] != null)
                    text = obj["choices"][0]["message"]["content"].ToString();

                if (string.IsNullOrWhiteSpace(text))
                    throw new Exception("Invalid AI response format.");

                return ExtractSql(text);
            }
            catch (Exception ex)
            {
                throw new Exception("Failed to parse local AI response.", ex);
            }
        }

        // =====================================================
        // EMBEDDINGS
        // =====================================================

        public async Task<float[]> GetEmbedding(string text)
        {
            if (string.IsNullOrWhiteSpace(text))
                throw new ArgumentException("Text is empty.");

            LocalAiRuntime.EnsureServerRunning();

            var payload = new
            {
                content = text
            };

            var json = JsonConvert.SerializeObject(payload);

            var response = await _http.PostAsync(
                EmbeddingEndpoint,
                new StringContent(json, Encoding.UTF8, "application/json"));

            var result = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
                throw new Exception($"Embedding endpoint failed ({response.StatusCode}): {result}");

            var obj = JObject.Parse(result);

            if (obj["embedding"] == null)
                throw new Exception("Invalid embedding response.");

            return obj["embedding"]
                .Select(x => (float)x)
                .ToArray();
        }

        // =====================================================
        // SQL EXTRACTION
        // =====================================================

        private string ExtractSql(string text)
        {
            if (string.IsNullOrWhiteSpace(text))
                return text;

            text = text.Replace("```sql", "")
                       .Replace("```", "")
                       .Trim();

            var keywords = new[]
            {
                "WITH",
                "SELECT",
                "INSERT",
                "UPDATE",
                "DELETE"
            };

            int start = -1;

            foreach (var keyword in keywords)
            {
                int index = text.IndexOf(keyword, StringComparison.OrdinalIgnoreCase);

                if (index >= 0 && (start == -1 || index < start))
                    start = index;
            }

            if (start >= 0)
                text = text.Substring(start);

            return text.Trim();
        }
    }
}
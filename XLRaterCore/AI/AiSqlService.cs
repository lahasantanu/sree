using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace XLRaterCore.AI
{
    public class AiSqlService
    {
        private readonly LocalLlmService _local;
        private readonly HttpClient _http;

        public enum AiMode
        {
            Online,
            Offline
        }

        public AiMode Mode { get; set; } = AiMode.Online;

        public AiSqlService()
        {
            System.Net.ServicePointManager.SecurityProtocol =
                System.Net.SecurityProtocolType.Tls12;

            _local = new LocalLlmService();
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

        // =====================================================
        // MAIN ENTRY
        // =====================================================

        public async Task<string> GenerateSqlAsync(string prompt)
        {
            if (string.IsNullOrWhiteSpace(prompt))
                throw new ArgumentException("Prompt is empty.");

            string sql;

            try
            {
                sql = Mode == AiMode.Online
                    ? await GenerateOnlineAsync(prompt)
                    : await GenerateOfflineAsync(prompt);
            }
            catch (Exception ex)
            {
                throw new Exception($"AI SQL generation failed: {ex.Message}", ex);
            }

            return CleanSql(sql);
        }

        // =====================================================
        // ONLINE (OPENAI)
        // =====================================================

        private async Task<string> GenerateOnlineAsync(string prompt)
        {
            var payload = new
            {
                model = "gpt-4.1-mini",

                messages = new[]
                {
            new
            {
                role = "system",
                content =
                @"You are an expert DuckDB SQL generator.
                Return ONLY executable SQL.
                Do not include explanations or markdown."
            },
            new { role = "user", content = prompt }
        },

                temperature = 0,
                max_tokens = 400
            };

            var json = JsonConvert.SerializeObject(payload);

            var response = await _http.PostAsync(
                "https://api.openai.com/v1/chat/completions",
                new StringContent(json, Encoding.UTF8, "application/json"));

            var result = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
                throw new Exception($"OpenAI API error: {result}");

            return ParseSqlFromResponse(result);
        }
        // =====================================================
        // OFFLINE (LOCAL MODEL)
        // =====================================================

        private async Task<string> GenerateOfflineAsync(string prompt)
        {
            var result = await _local.GenerateAsync(prompt);

            if (string.IsNullOrWhiteSpace(result))
                throw new Exception("Local model returned empty response.");

            return result;
        }

        // =====================================================
        // PARSE SQL FROM OPENAI RESPONSE
        // =====================================================

        private string ParseSqlFromResponse(string json)
        {
            try
            {
                var obj = JObject.Parse(json);

                var choice = obj["choices"]?[0];

                string sql = null;

                // Standard ChatGPT format
                sql = choice?["message"]?["content"]?.ToString();

                // Some models return text directly
                if (string.IsNullOrWhiteSpace(sql))
                    sql = choice?["text"]?.ToString();

                // Newer response formats (future-proof)
                if (string.IsNullOrWhiteSpace(sql))
                    sql = obj["output"]?[0]?["content"]?[0]?["text"]?.ToString();

                // Final validation
                if (string.IsNullOrWhiteSpace(sql))
                {
                    var finishReason = choice?["finish_reason"]?.ToString();
                    throw new Exception($"AI returned empty SQL. Finish reason: {finishReason}");
                }

                return sql;
            }
            catch (Exception ex)
            {
                throw new Exception("Failed to parse AI response. Raw response:\n" + json, ex);
            }
        }

        // =====================================================
        // CLEAN SQL OUTPUT
        // =====================================================

        private string CleanSql(string sql)
        {
            if (string.IsNullOrWhiteSpace(sql))
                return sql;

            sql = Regex.Replace(sql, @"```sql|```", "", RegexOptions.IgnoreCase);

            sql = sql.Trim();

            var match = Regex.Match(sql, @"\b(WITH|SELECT)\b", RegexOptions.IgnoreCase);

            if (match.Success && match.Index > 0)
                sql = sql.Substring(match.Index);

            return sql;
        }
    }
}
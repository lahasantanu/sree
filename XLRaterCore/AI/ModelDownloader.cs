using System;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;

namespace XLRaterCore.AI
{
    public static class ModelDownloader
    {
        private const string ModelUrl =
            "https://huggingface.co/TheBloke/deepseek-coder-6.7B-instruct-GGUF/resolve/main/deepseek-coder-6.7b-instruct.Q4_K_M.gguf";

        public static async Task EnsureModelExists(string modelPath)
        {
            if (File.Exists(modelPath))
                return;

            var folder = Path.GetDirectoryName(modelPath);

            if (!Directory.Exists(folder))
                Directory.CreateDirectory(folder);

            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;

            var handler = new HttpClientHandler
            {
                AllowAutoRedirect = true
            };

            using (var client = new HttpClient(handler))
            {
                client.Timeout = TimeSpan.FromHours(3);

                // HuggingFace requires this sometimes
                client.DefaultRequestHeaders.Add(
                    "User-Agent",
                    "XLPlusPlus-AI-Downloader");

                using (var response = await client.GetAsync(
                    ModelUrl,
                    HttpCompletionOption.ResponseHeadersRead))
                {
                    response.EnsureSuccessStatusCode();

                    using (var stream = await response.Content.ReadAsStreamAsync())
                    using (var file = new FileStream(
                        modelPath,
                        FileMode.Create,
                        FileAccess.Write,
                        FileShare.None,
                        1024 * 1024,
                        true))
                    {
                        await stream.CopyToAsync(file);
                    }
                }
            }
        }
    }
}
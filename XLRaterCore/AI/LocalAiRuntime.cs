using System;
using System.Diagnostics;
using System.IO;
using System.Net.Http;
using System.Text;
using System.Threading;

namespace XLRaterCore.AI
{
    public static class LocalAiRuntime
    {
        private static bool _started;
        private static readonly object _lock = new object();

        private const int Port = 8080;
        private const string BaseUrl = "http://127.0.0.1:8080";

        public static void EnsureServerRunning()
        {
            lock (_lock)
            {
                if (_started)
                    return;

                if (IsServerRunning())
                {
                    _started = true;
                    return;
                }

                string aiDir = GetAiDirectory();

                string exe = Path.Combine(aiDir, "llama-server.exe");
                string model = Path.Combine(aiDir, "deepseek-coder-6.7b-instruct.Q4_K_M.gguf");

                if (!File.Exists(exe))
                    throw new Exception("Offline AI runtime missing: llama-server.exe not found.");

                if (!File.Exists(model))
                {
                    ModelDownloader
                        .EnsureModelExists(model)
                        .GetAwaiter()
                        .GetResult();
                }

                // prevent duplicate servers
                if (Process.GetProcessesByName("llama-server").Length > 0)
                {
                    WaitForServer();
                    _started = true;
                    return;
                }

                StartServer(exe, model, aiDir);

                WaitForServer();

                WarmupModel();

                _started = true;
            }
        }

        private static void StartServer(string exe, string model, string workingDir)
        {
            var args =
                "-m \"" + model + "\" " +
                "-c 4096 " +                 // balanced context for CPU
                "-t 8 " +                    // adjust if CPU has more threads
                "--batch-size 256 " +        // CPU friendly
                "--mlock " +                 // keep model in memory
                "-ngl 0 " +                  // CPU only
                "--port " + Port;

            var process = new Process
            {
                StartInfo = new ProcessStartInfo
                {
                    FileName = exe,
                    Arguments = args,
                    WorkingDirectory = workingDir,
                    UseShellExecute = false,
                    CreateNoWindow = true
                }
            };

            process.Start();
        }

        private static string GetAiDirectory()
        {
            string programData =
                Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData),
                    "XL++",
                    "AI");

            if (Directory.Exists(programData))
                return programData;

            string programFiles =
                Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles),
                    "XL++",
                    "AI");

            if (Directory.Exists(programFiles))
                return programFiles;

            string legacy = @"C:\XL++\AI";

            if (Directory.Exists(legacy))
                return legacy;

            throw new Exception("Offline AI runtime directory not found.");
        }

        private static bool IsServerRunning()
        {
            try
            {
                using (var client = new HttpClient())
                {
                    client.Timeout = TimeSpan.FromMilliseconds(800);

                    var resp = client.GetAsync(BaseUrl + "/v1/models").Result;

                    return resp.IsSuccessStatusCode;
                }
            }
            catch
            {
                return false;
            }
        }

        private static void WaitForServer()
        {
            for (int i = 0; i < 200; i++)
            {
                if (IsServerRunning())
                    return;

                Thread.Sleep(300);
            }

            throw new Exception("Offline AI server failed to start.");
        }

        private static void WarmupModel()
        {
            try
            {
                using (var client = new HttpClient())
                {
                    var json =
                    @"{
                      ""model"": ""model"",
                      ""prompt"": ""SELECT 1"",
                      ""max_tokens"": 1
                    }";

                    var content = new StringContent(
                        json,
                        Encoding.UTF8,
                        "application/json");

                    client.PostAsync(
                        BaseUrl + "/v1/completions",
                        content).Wait();
                }
            }
            catch
            {
                // warmup failure not fatal
            }
        }
    }
}
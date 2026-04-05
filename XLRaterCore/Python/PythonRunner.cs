using System;
using System.Diagnostics;
using System.IO;
using System.Text;

namespace XLRaterCore.Python
{
    public sealed class PythonRunner : IPythonRunner
    {
        private readonly string _pythonExePath;
        private readonly string _scriptsRoot;

        public PythonRunner(string pythonExePath, string scriptsRoot)
        {
            if (!File.Exists(pythonExePath))
                throw new FileNotFoundException(
                    "Python executable not found", pythonExePath);

            if (!Directory.Exists(scriptsRoot))
                throw new DirectoryNotFoundException(
                    "Python scripts folder not found: " + scriptsRoot);

            _pythonExePath = pythonExePath;
            _scriptsRoot = scriptsRoot;
        }

        public string Execute(string scriptName, string jsonInput)
        {
            return RunInternal(scriptName, jsonInput, 60_000);
        }

        private string RunInternal(
            string scriptName,
            string jsonInput,
            int timeoutMs)
        {
            string scriptPath =
                Path.Combine(_scriptsRoot, scriptName);

            if (!File.Exists(scriptPath))
                throw new FileNotFoundException(
                    "Python script not found", scriptPath);

            var psi = new ProcessStartInfo
            {
                FileName = _pythonExePath,
                Arguments = $"\"{scriptPath}\"",
                WorkingDirectory = _scriptsRoot,
                UseShellExecute = false,
                RedirectStandardInput = true,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                CreateNoWindow = true,
                StandardOutputEncoding = Encoding.UTF8,
                StandardErrorEncoding = Encoding.UTF8
            };

            using (var process = new Process { StartInfo = psi })
            {
                process.Start();

                // ===============================
                // 1️⃣ SEND INPUT
                // ===============================
                process.StandardInput.Write(jsonInput);
                process.StandardInput.Close();

                // ===============================
                // 2️⃣ READ OUTPUT (CRITICAL)
                // ===============================
                string stdout = process.StandardOutput.ReadToEnd();
                string stderr = process.StandardError.ReadToEnd();

                // ===============================
                // 3️⃣ WAIT FOR EXIT
                // ===============================
                if (!process.WaitForExit(timeoutMs))
                {
                    try { process.Kill(); } catch { }
                    throw new TimeoutException(
                        "Python process timed out.");
                }

                Debug.WriteLine($"[PY] ExitCode: {process.ExitCode}");
                Debug.WriteLine($"[PY] Stdout length: {stdout?.Length ?? 0}");

                if (!string.IsNullOrWhiteSpace(stderr))
                {
                    Debug.WriteLine("[PY STDERR]");
                    Debug.WriteLine(stderr);
                }

                if (string.IsNullOrWhiteSpace(stdout))
                    throw new Exception(
                        "Python returned empty output.");

                return stdout;
            }
        }
    }
}

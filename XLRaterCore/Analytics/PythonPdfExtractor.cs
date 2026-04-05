using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Text;
using System.Web.Script.Serialization;

namespace XLRaterCore.Analytics
{
    public sealed class PythonPdfTextExtractor : IPythonPdfTextExtractor
    {
        private readonly string _pythonExe; 
        private readonly string _scriptPath;

        public PythonPdfTextExtractor(string pythonExe,string scriptPath)
        {
            _pythonExe = pythonExe
                ?? throw new ArgumentNullException(nameof(pythonExe));

            _scriptPath = scriptPath
                ?? throw new ArgumentNullException(nameof(scriptPath));
        }

        public List<Dictionary<string, object>> ExtractText(string pdfPath)
        {
            return RunPython(pdfPath);
        }

        private List<Dictionary<string, object>> RunPython(string pdfPath)
        {
            if (!File.Exists(pdfPath))
                throw new FileNotFoundException("PDF not found.", pdfPath);

            var psi = new ProcessStartInfo
            {
                FileName = _pythonExe,
                Arguments = $"\"{_scriptPath}\" \"{pdfPath}\"",
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                UseShellExecute = false,
                CreateNoWindow = true,
                StandardOutputEncoding = Encoding.UTF8
            };

            using (var process = Process.Start(psi))
            {
                if (process == null)
                    throw new InvalidOperationException("Failed to start Python process.");

                string stdout = process.StandardOutput.ReadToEnd();
                string stderr = process.StandardError.ReadToEnd();

                process.WaitForExit();

                if (process.ExitCode != 0)
                {
                    throw new Exception(
                        "PDF text extraction failed.\n" + stderr + "\n" + stdout);
                }

                var serializer = new JavaScriptSerializer();

                if (!string.IsNullOrWhiteSpace(stdout) &&
                    stdout.TrimStart().StartsWith("{"))
                {
                    var errorObj =
                        serializer.Deserialize<Dictionary<string, object>>(stdout);

                    if (errorObj != null && errorObj.ContainsKey("error"))
                        throw new Exception(
                            "PDF text extraction error: " + errorObj["error"]);
                }

                var rows =
                    serializer.Deserialize<List<Dictionary<string, object>>>(stdout);

                if (rows == null)
                    throw new Exception("PDF text extractor returned no rows.");

                return rows;
            }
        }
    }
    public sealed class PythonPdfTableExtractor : IPythonPdfTableExtractor
    {
        private readonly string _pythonExe;
        private readonly string _scriptPath;

        public PythonPdfTableExtractor(
            string pythonExe,
            string scriptPath)
        {
            _pythonExe = pythonExe
                ?? throw new ArgumentNullException(nameof(pythonExe));

            _scriptPath = scriptPath
                ?? throw new ArgumentNullException(nameof(scriptPath));
        }

        public List<Dictionary<string, object>> ExtractTables(string pdfPath)
        {
            return RunPython(pdfPath);
        }
        private List<Dictionary<string, object>> RunPython(string pdfPath)
        {
            if (!File.Exists(pdfPath))
                throw new FileNotFoundException("PDF not found.", pdfPath);

            var psi = new ProcessStartInfo
            {
                FileName = _pythonExe,
                Arguments = $"\"{_scriptPath}\" \"{pdfPath}\"",
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                UseShellExecute = false,
                CreateNoWindow = true,
                StandardOutputEncoding = Encoding.UTF8
            };

            using (var process = Process.Start(psi))
            {
                if (process == null)
                    throw new InvalidOperationException("Failed to start Python process.");

                string stdout = process.StandardOutput.ReadToEnd();
                string stderr = process.StandardError.ReadToEnd();

                process.WaitForExit();

                if (process.ExitCode != 0)
                {
                    throw new Exception(
                        "PDF text extraction failed.\n" + stderr + "\n" + stdout);
                }

                var serializer = new JavaScriptSerializer();

                if (!string.IsNullOrWhiteSpace(stdout) &&
                    stdout.TrimStart().StartsWith("{"))
                {
                    var errorObj =
                        serializer.Deserialize<Dictionary<string, object>>(stdout);

                    if (errorObj != null && errorObj.ContainsKey("error"))
                        throw new Exception(
                            "PDF text extraction error: " + errorObj["error"]);
                }

                var rows =
                    serializer.Deserialize<List<Dictionary<string, object>>>(stdout);

                if (rows == null)
                    throw new Exception("PDF table extraction failed.\n" + stderr + "\n" + stdout);

                return rows;
            }
        }

    }
}

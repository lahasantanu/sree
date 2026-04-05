using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using XLRaterCore.Python;

namespace XLRaterCore.Analytics
{
    // ======================================================
    // CONTRACT
    // ======================================================

    public interface IPythonIngestionPreprocessor
    {
        string CsvToParquet(string csvPath);

        // ⭐ Future ready
        string ExcelToParquet(string excelPath, string sheetName = null);

        string ExcelRowsToParquet(string tableName,List<Dictionary<string, object>> rows);
    }

    // ======================================================
    // NO OP IMPLEMENTATION
    // ======================================================

    public sealed class NoOpIngestionPreprocessor : IPythonIngestionPreprocessor
    {
        public string CsvToParquet(string csvPath)
            => throw new InvalidOperationException(
                "CSV preprocessing requested but Python preprocessor is not configured.");

        public string ExcelToParquet(string excelPath, string sheetName = null)
            => throw new InvalidOperationException(
                "Excel preprocessing requested but Python preprocessor is not configured.");

        public string ExcelRowsToParquet(string tableName,List<Dictionary<string, object>> rows)
        {
            throw new InvalidOperationException(
                "Excel row preprocessing requested but Python preprocessor is not configured.");
        }

    }

    // ======================================================
    // ENTERPRISE PYTHON PREPROCESSOR
    // ======================================================

    public sealed class PythonIngestionPreprocessor : IPythonIngestionPreprocessor
    {
        private readonly IPythonRunner _python;
        private readonly string _cacheDir;

        public PythonIngestionPreprocessor(
            IPythonRunner pythonRunner,
            string cacheDir)
        {
            _python = pythonRunner ?? throw new ArgumentNullException(nameof(pythonRunner));
            _cacheDir = cacheDir ?? throw new ArgumentNullException(nameof(cacheDir));

            Directory.CreateDirectory(_cacheDir);
        }

        // ======================================================
        // CSV → PARQUET
        // ======================================================

        public string CsvToParquet(string csvPath)
        {
            if (!File.Exists(csvPath))
                throw new FileNotFoundException(csvPath);

            string parquetPath = BuildCachePath(csvPath, ".parquet");

            if (File.Exists(parquetPath))
                return parquetPath;

            var payload = new
            {
                csv_path = csvPath,
                parquet_path = parquetPath
            };

            string output = _python.Execute(
                "csv_to_parquet.py",
                JsonConvert.SerializeObject(payload));

            ValidateOutput(parquetPath, output);

            return parquetPath;
        }

        // ======================================================
        // EXCEL FILE → PARQUET
        // ======================================================

        public string ExcelToParquet(string excelPath, string sheetName = null)
        {
            if (!File.Exists(excelPath))
                throw new FileNotFoundException(excelPath);

            string cacheKey = excelPath + "|" + (sheetName ?? "ALL");

            string parquetPath = BuildCachePath(cacheKey, ".parquet");

            if (File.Exists(parquetPath))
                return parquetPath;

            var payload = new
            {
                excel_path = excelPath,
                sheet_name = sheetName,
                parquet_path = parquetPath
            };

            string output = _python.Execute(
                "excel_to_parquet.py",
                JsonConvert.SerializeObject(payload));

            ValidateOutput(parquetPath, output);

            return parquetPath;
        }

        // ======================================================
        // ⭐ EXCEL ROWS → PARQUET  (NEW ENTERPRISE FEATURE)
        // ======================================================

        public string ExcelRowsToParquet(string tableName, List<Dictionary<string, object>> rows)
        {
            if (rows == null || rows.Count == 0)
                throw new InvalidOperationException("Excel rows empty");

            string cacheKey = tableName + "|" + ComputeRowsHash(rows);


            string parquetPath = BuildCachePath(cacheKey, ".parquet");

            if (File.Exists(parquetPath))
                return parquetPath;

            var payload = new
            {
                rows = rows,
                parquet_path = parquetPath
            };

            string output = _python.Execute(
                "excel_rows_to_parquet.py",
                JsonConvert.SerializeObject(payload));

            ValidateOutput(parquetPath, output);

            return parquetPath;
        }


        // ======================================================
        // CACHE
        // ======================================================

        private string BuildCachePath(string key, string extension)
        {
            string hash = ComputeHash(key);

            return Path.Combine(_cacheDir, hash + extension);
        }

        private static string ComputeHash(string text)
        {
            using (var sha = SHA256.Create())
            {
                byte[] bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(text));

                return BitConverter.ToString(bytes)
                    .Replace("-", "")
                    .ToLowerInvariant();
            }
        }

        private static string ComputeRowsHash(List<Dictionary<string, object>> rows)
        {
            using (var sha = SHA256.Create())
            {
                var sb = new StringBuilder();

                foreach (var row in rows)
                {
                    foreach (var kv in row)
                    {
                        sb.Append(kv.Key);
                        sb.Append('=');
                        sb.Append(kv.Value?.ToString());
                        sb.Append(';');
                    }

                    sb.AppendLine();
                }

                byte[] hash = sha.ComputeHash(
                    Encoding.UTF8.GetBytes(sb.ToString()));

                return BitConverter.ToString(hash)
                    .Replace("-", "")
                    .ToLowerInvariant();
            }
        }

        private static void ValidateOutput(string parquetPath, string pythonOutput)
        {
            if (!File.Exists(parquetPath))
            {
                throw new InvalidOperationException(
                    $"Python preprocessing failed.\nOutput:\n{pythonOutput}");
            }
        }
    }

}


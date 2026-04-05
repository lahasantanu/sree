using Microsoft.Office.Interop.Excel;
using System;
using System.Collections.Generic;
using System.Data;
using System.Threading;
using System.Threading.Tasks;
using XLRaterCore.AI;

namespace XLRaterCore.Analytics
{
    public sealed class DuckDbQueryOrchestrator
    {
        private readonly NativeDuckDbExecutor _nativeExecutor;
        private readonly IPythonIngestionPreprocessor _preprocessor;
        private readonly IPythonPdfTextExtractor _pdfTextExtractor;
        private readonly IPythonPdfTableExtractor _pdfTableExtractor;
        private readonly DuckDbDateNormalizer _dateNormalizer;

        public DuckDbQueryOrchestrator(
            NativeDuckDbExecutor nativeExecutor,
            IPythonIngestionPreprocessor preprocessor,
            IPythonPdfTextExtractor pdfTextExtractor,
            IPythonPdfTableExtractor pdfTableExtractor,
            DuckDbDateNormalizer dateNormalizer)
        {
            _nativeExecutor = nativeExecutor ?? throw new ArgumentNullException(nameof(nativeExecutor));
            _preprocessor = preprocessor;
            _pdfTextExtractor = pdfTextExtractor;
            _pdfTableExtractor = pdfTableExtractor;
            _dateNormalizer = dateNormalizer;
        }

        // ======================================================
        // SYNC EXECUTION
        // ======================================================
        public DuckDbResult Execute(DuckDbTableRegistry registry, string sql)
        {
            try
            {
                sql = PrepareSql(sql);
                PrepareRegistry(registry);

                return _nativeExecutor.Execute(sql);
            }
            catch (Exception ex)
            {
                return DuckDbResult.Failure(ex.Message);
            }
        }

        // ======================================================
        // ASYNC EXECUTION
        // ======================================================
        public Task<DuckDbResult> ExecuteAsync(
            DuckDbTableRegistry registry,
            string sql,
            CancellationToken token = default)
        {
            return Task.Run(() =>
            {
                token.ThrowIfCancellationRequested();

                sql = PrepareSql(sql);
                PrepareRegistry(registry);

                token.ThrowIfCancellationRequested();

                return _nativeExecutor.Execute(sql);

            }, token);
        }

        // ======================================================
        // STREAMING EXECUTION
        // ======================================================
        public void ExecuteStreaming(
            DuckDbTableRegistry registry,
            string sql,
            Action<IDataReader> onRow)
        {
            sql = PrepareSql(sql);
            PrepareRegistry(registry);

            _nativeExecutor.ExecuteStreaming(sql, onRow);
        }

        // ======================================================
        // STREAMING ASYNC
        // ======================================================
        public Task ExecuteStreamingAsync(
            DuckDbTableRegistry registry,
            string sql,
            Action<IDataReader> onRow,
            CancellationToken token = default)
        {
            return Task.Run(() =>
            {
                token.ThrowIfCancellationRequested();

                sql = PrepareSql(sql);
                PrepareRegistry(registry);

                token.ThrowIfCancellationRequested();

                _nativeExecutor.ExecuteStreaming(sql, reader =>
                {
                    token.ThrowIfCancellationRequested();
                    onRow(reader);
                });

            }, token);
        }

        // ======================================================
        // SQL PIPELINE
        // ======================================================
        private static string PrepareSql(string sql)
        {
            if (string.IsNullOrWhiteSpace(sql))
                throw new Exception("SQL is empty.");

            sql = sql.Trim();

            if (!DuckDbSqlValidator.IsSafe(sql))
            {
                System.Diagnostics.Debug.WriteLine("Unsafe SQL:");
                System.Diagnostics.Debug.WriteLine(sql);

                throw new Exception("Unsafe SQL detected:\n" + sql);
            }

            sql = SqlAutoRepair.Repair(sql);

            return sql;
        }

        // ======================================================
        // INGESTION PIPELINE
        // ======================================================
        private void PrepareRegistry(DuckDbTableRegistry registry)
        {

            ExtractPdfTextSources(registry);
            ExtractPdfTableSources(registry);

            NormalizeExcelRowSources(registry);
            NormalizeExcelPathSources(registry);
            NormalizeCsvSources(registry);
            _nativeExecutor.MaterializeTables(registry);

            // ⭐ discover in-memory tables
            DiscoverDuckDbTables(registry);

            // normalize dates
            foreach (var table in registry.Tables)
                _dateNormalizer.AutoNormalizeDateColumns(table.Name);
        }

        // ======================================================
        // ⭐ AUTO REGISTER DUCKDB TABLES
        // ======================================================
        private void RegisterDuckDbTables(DuckDbTableRegistry registry)
        {
            var existing = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            foreach (var t in registry.Tables)
                existing.Add(t.Name);

            using (var cmd = _nativeExecutor.Connection.CreateCommand())
            {
                cmd.CommandText = "SHOW TABLES";

                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        var table = reader.GetString(0);

                        if (existing.Contains(table))
                            continue;

                        registry.Register(
                            table,
                            TableSourceType.DuckDbTable,
                            table);
                    }
                }
            }
        }

        // ======================================================
        // CSV → PARQUET
        // ======================================================
        private void NormalizeCsvSources(DuckDbTableRegistry registry)
        {
            var replacements = new List<DuckDbTableRef>();

            foreach (var table in registry.Tables)
            {
                if (table.SourceType != TableSourceType.Csv)
                    continue;

                string parquet = _preprocessor.CsvToParquet((string)table.Source);

                replacements.Add(new DuckDbTableRef(
                    table.Name,
                    TableSourceType.Parquet,
                    parquet));
            }

            Replace(registry, replacements);
        }

        // ======================================================
        // EXCEL PATH → PARQUET
        // ======================================================
        private void NormalizeExcelPathSources(DuckDbTableRegistry registry)
        {
            var replacements = new List<DuckDbTableRef>();

            foreach (var table in registry.Tables)
            {
                if (table.SourceType != TableSourceType.Excel)
                    continue;

                if (table.Source is string excelPath)
                {
                    string parquet = _preprocessor.ExcelToParquet(excelPath);

                    replacements.Add(new DuckDbTableRef(
                        table.Name,
                        TableSourceType.Parquet,
                        parquet));
                }
            }

            Replace(registry, replacements);
        }

        // ======================================================
        // PDF TEXT EXTRACTION
        // ======================================================
        private void ExtractPdfTextSources(DuckDbTableRegistry registry)
        {
            var replacements = new List<DuckDbTableRef>();

            foreach (var table in registry.Tables)
            {
                if (table.SourceType != TableSourceType.PdfText)
                    continue;

                var rows = _pdfTextExtractor.ExtractText((string)table.Source);

                replacements.Add(new DuckDbTableRef(
                    table.Name,
                    TableSourceType.Excel,
                    rows));
            }

            Replace(registry, replacements);
        }

        // ======================================================
        // PDF TABLE EXTRACTION
        // ======================================================
        private void ExtractPdfTableSources(DuckDbTableRegistry registry)
        {
            var replacements = new List<DuckDbTableRef>();

            foreach (var table in registry.Tables)
            {
                if (table.SourceType != TableSourceType.PdfTable)
                    continue;

                var rows = _pdfTableExtractor.ExtractTables((string)table.Source);

                replacements.Add(new DuckDbTableRef(
                    table.Name,
                    TableSourceType.Excel,
                    rows));
            }

            Replace(registry, replacements);
        }

        // ======================================================
        // EXCEL ROWS → PARQUET
        // ======================================================
        private void NormalizeExcelRowSources(DuckDbTableRegistry registry)
        {
            var replacements = new List<DuckDbTableRef>();

            foreach (var table in registry.Tables)
            {
                if (table.SourceType != TableSourceType.Excel)
                    continue;

                if (table.Source is List<Dictionary<string, object>> rows)
                {
                    string parquetPath =
                        _preprocessor.ExcelRowsToParquet(table.Name, rows);

                    replacements.Add(new DuckDbTableRef(
                        table.Name,
                        TableSourceType.Parquet,
                        parquetPath));
                }
            }

            Replace(registry, replacements);
        }

        // ======================================================
        // TABLE REPLACEMENT
        // ======================================================
        private static void Replace(
            DuckDbTableRegistry registry,
            List<DuckDbTableRef> replacements)
        {
            foreach (var repl in replacements)
                registry.Replace(repl);
        }

        private void DiscoverDuckDbTables(DuckDbTableRegistry registry)
        {
            var tables = _nativeExecutor.GetDuckDbTables();

            foreach (var table in tables)
            {
                registry.RegisterDuckDbTable(table);
            }
        }
    }
}
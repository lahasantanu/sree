using System;
using System.Collections.Generic;
using System.Linq;

namespace XLRaterCore.Analytics
{
    public enum TableSourceType
    {
        Excel,
        Csv,
        Parquet,
        PdfText,
        PdfTable,

        // ⭐ NEW: allow DuckDB in-memory tables
        DuckDbTable
    }

    public sealed class DuckDbTableRef
    {
        public string Name { get; }
        public TableSourceType SourceType { get; }
        public object Source { get; }   // rows or file path or table name

        public DuckDbTableRef(
            string name,
            TableSourceType sourceType,
            object source)
        {
            Name = name;
            SourceType = sourceType;
            Source = source;
        }
    }

    public sealed class DuckDbTableRegistry
    {
        private readonly List<DuckDbTableRef> _tables =
            new List<DuckDbTableRef>();

        public IReadOnlyList<DuckDbTableRef> Tables => _tables;

        public bool HasExcelTables =>
            _tables.Any(t => t.SourceType == TableSourceType.Excel);

        // ==========================
        // Registration APIs
        // ==========================

        public void RegisterExcel(
            string name,
            List<Dictionary<string, object>> rows)
        {
            RegisterInternal(
                new DuckDbTableRef(
                    name,
                    TableSourceType.Excel,
                    rows));
        }

        public void RegisterCsv(string name, string path)
        {
            RegisterInternal(
                new DuckDbTableRef(
                    name,
                    TableSourceType.Csv,
                    path));
        }

        public void RegisterParquet(string name, string path)
        {
            RegisterInternal(
                new DuckDbTableRef(
                    name,
                    TableSourceType.Parquet,
                    path));
        }

        public void RegisterPdfText(string name, string path)
        {
            RegisterInternal(
                new DuckDbTableRef(
                    name,
                    TableSourceType.PdfText,
                    path));
        }

        public void RegisterPdfTable(string name, string path)
        {
            RegisterInternal(
                new DuckDbTableRef(
                    name,
                    TableSourceType.PdfTable,
                    path));
        }

        // ⭐ NEW: register existing DuckDB tables
        public void RegisterDuckDbTable(string name)
        {
            RegisterInternal(
                new DuckDbTableRef(
                    name,
                    TableSourceType.DuckDbTable,
                    name));
        }

        // ==========================
        // REPLACE API
        // ==========================

        public void Replace(DuckDbTableRef replacement)
        {
            if (replacement == null)
                throw new ArgumentNullException(nameof(replacement));

            int index = _tables.FindIndex(
                t => t.Name.Equals(
                    replacement.Name,
                    StringComparison.OrdinalIgnoreCase));

            if (index < 0)
                throw new InvalidOperationException(
                    $"Table '{replacement.Name}' not found for replacement.");

            _tables[index] = replacement;
        }

        // ==========================
        // Generic Register (used by orchestrator)
        // ==========================

        public void Register(string name, TableSourceType type, object source)
        {
            if (_tables.Any(t =>
                t.Name.Equals(name, StringComparison.OrdinalIgnoreCase)))
                return;

            _tables.Add(
                new DuckDbTableRef(name, type, source));
        }

        // ==========================
        // Internal helper
        // ==========================

        private void RegisterInternal(DuckDbTableRef table)
        {
            if (_tables.Any(t =>
                t.Name.Equals(table.Name, StringComparison.OrdinalIgnoreCase)))
                return;

            _tables.Add(table);
        }
    }
}
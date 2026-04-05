using System;
using System.Data;
using Excel = Microsoft.Office.Interop.Excel;
using XLRaterCore.Analytics;

namespace XLRaterCore.Forms
{
    public sealed class DuckDbQueryForm
    {
        public Func<string, string> BeforeExecuteSql { get; set; }

        private readonly DuckDbQueryOrchestrator _orchestrator;
        private readonly Excel.Application _excelApp;

        public DuckDbQueryForm(
            DuckDbQueryOrchestrator orchestrator,
            Excel.Application excelApp)
        {
            _orchestrator = orchestrator
                ?? throw new ArgumentNullException(nameof(orchestrator));

            _excelApp = excelApp;
        }

        // =====================================================
        // REGISTER EXCEL TABLES
        // =====================================================

        private void RegisterExcelTables(DuckDbTableRegistry registry)
        {
            try
            {
                if (_excelApp == null)
                    return;

                var wb = _excelApp.ActiveWorkbook;

                if (wb == null)
                    return;

                ExcelAutoRegistrar.RegisterWorkbook(
                    _excelApp,
                    registry);
            }
            catch
            {
                // Do not block SQL execution if Excel scan fails
            }
        }

        // =====================================================
        // NORMAL EXECUTION (PREVIEW)
        // =====================================================

        public DuckDbResult Execute(
            DuckDbTableRegistry registry,
            string sql)
        {
            if (registry == null)
                throw new ArgumentNullException(nameof(registry));

            if (string.IsNullOrWhiteSpace(sql))
                throw new ArgumentException("SQL is empty.", nameof(sql));

            if (BeforeExecuteSql != null)
                sql = BeforeExecuteSql(sql);

            // ⭐ Auto register Excel tables
            RegisterExcelTables(registry);

            return _orchestrator.Execute(registry, sql);
        }

        // =====================================================
        // STREAMING EXECUTION (EXPORT / LARGE RESULTS)
        // =====================================================

        public void ExecuteStreaming(
            DuckDbTableRegistry registry,
            string sql,
            Action<IDataReader> onRow)
        {
            if (registry == null)
                throw new ArgumentNullException(nameof(registry));

            if (string.IsNullOrWhiteSpace(sql))
                throw new ArgumentException("SQL is empty.", nameof(sql));

            if (onRow == null)
                throw new ArgumentNullException(nameof(onRow));

            if (BeforeExecuteSql != null)
                sql = BeforeExecuteSql(sql);

            // ⭐ Auto register Excel tables
            RegisterExcelTables(registry);

            _orchestrator.ExecuteStreaming(registry, sql, onRow);
        }
    }
}
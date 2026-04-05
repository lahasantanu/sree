using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using XLRaterContracts.Models.Profiler;
using XLRaterCore.AI;
using XLRaterCore.Analytics;
using XLRaterCore.Forms;
using XLRaterCore.Profiling;
using XLRaterCore.Runtime;
using Excel = Microsoft.Office.Interop.Excel;
using T = System.Threading.Tasks;

namespace XLRaterUI.Panels
{
    public partial class DuckDbQueryPanel : UserControl
    {
        private readonly DuckDbQueryForm _form;
        private readonly Excel.Application _excelApp;
        private bool IsBusy;

        private string CurrentQuestion;

        private readonly Dictionary<string, Excel.Range> _excelRanges =
               new Dictionary<string, Excel.Range>(StringComparer.OrdinalIgnoreCase);

        private readonly ObservableCollection<DataSourceVM> _sources =
            new ObservableCollection<DataSourceVM>();


        private InsightMode GetSelectedInsightMode()
        {
            var item = InsightModeCombo.SelectedItem as ComboBoxItem;
            var text = item?.Content?.ToString() ?? "Generate SQL";

            switch (text)
            {
                case "Generate SQL": return InsightMode.GenerateSql;
                case "Summary": return InsightMode.Summary;
                case "Chart Narration": return InsightMode.ChartNarration;
                case "Anomaly Detection": return InsightMode.AnomalyDetection;
                case "CFO Summary": return InsightMode.CfoSummary;
                case "Variance Explanation": return InsightMode.VarianceExplanation;
                case "Why did this change?": return InsightMode.WhyChange;
                default: return InsightMode.GenerateSql;
            }
        }
        private sealed class DataSourceVM
        {
            public string Name { get; set; }
            public TableSourceType Kind { get; set; }
            public string Path { get; set; }
        }

        public DuckDbQueryPanel(DuckDbQueryForm form, Excel.Application excelApp)
        {
            InitializeComponent();

            _form = form ?? throw new ArgumentNullException(nameof(form));
            _excelApp = excelApp ?? throw new ArgumentNullException(nameof(excelApp));

            SourcesList.ItemsSource = _sources;
        }

        // =====================================================
        // BUTTONS
        // =====================================================

        private async void OnPreviewClicked(object sender, RoutedEventArgs e)
        {
            try
            {
                if (IsBusy)
                    return;

                IsBusy = true;

                Mouse.OverrideCursor = Cursors.Wait;

                await ExecuteAsync(true);

                ShowPreviewPanel();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Preview Error");
            }
            finally
            {
                Mouse.OverrideCursor = null;
                IsBusy = false;
            }
        }


        private async void OnRunClicked(object sender, RoutedEventArgs e)
        {
            try
            {
                // ⭐ Prevent double execution
                if (IsBusy)
                    return;

                IsBusy = true;

                Mouse.OverrideCursor = Cursors.Wait;

                // ⭐ Hide preview panel before execution
                HidePreviewPanel();

                await ExecuteAsync(false);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Execution Error");
            }
            finally
            {
                Mouse.OverrideCursor = null;
                IsBusy = false;
            }
        }


        // =====================================================
        // MAIN EXECUTION
        // =====================================================

        private async T.Task ExecuteAsync(bool previewOnly)
        {
            string sql = SqlEditor.Text?.Trim();

            if (string.IsNullOrWhiteSpace(sql))
            {
                MessageBox.Show("SQL is empty.");
                return;
            }
            var registry = BuildRegistry();
          


            if (previewOnly && sql.IndexOf("limit", StringComparison.OrdinalIgnoreCase) < 0)
                sql += " LIMIT 1000";

            if (previewOnly)
            {
                var result = await T.Task.Run(() => _form.Execute(registry, sql));

                // 🔒 HARD GUARDS
                if (result == null)
                {
                    MessageBox.Show("Query returned no result.");
                    return;
                }

                if (!result.IsSuccess)
                {
                    MessageBox.Show(result.Error ?? "Query failed.");
                    return;
                }

                if (result.Table == null)
                {
                    MessageBox.Show("Query executed but returned no rows.");
                    ResultsGrid.ItemsSource = null;
                    return;
                }

                ResultsGrid.ItemsSource = result.Table.DefaultView;
            }
            else
            {
                string sheetName =
                    string.IsNullOrWhiteSpace(SheetNameTextBox.Text)
                        ? "QUERY_RESULT"
                        : SheetNameTextBox.Text;

                await WriteResultStreamingAsync(registry, sql, sheetName);

                if (!string.IsNullOrWhiteSpace(CurrentQuestion))
                {
                    SqlLearningStore.SaveExample(CurrentQuestion, sql);

                    CurrentQuestion = null;
                }
            }
        }

        private void ShowPreviewPanel()
        {
            ResultsGrid.Visibility = Visibility.Visible;
        }

        private void HidePreviewPanel()
        {
            ResultsGrid.Visibility = Visibility.Collapsed;
        }

        // =====================================================
        // STREAMING ENGINE
        // =====================================================

        private async T.Task WriteResultStreamingAsync(DuckDbTableRegistry registry,string sql,string sheetName)
        {
            // ---------------------------------
            // 1️⃣ Collect data OFF UI thread
            // ---------------------------------

            StreamingResult result =
                await T.Task.Run(() =>
                    CollectStreamingChunks(registry, sql));

            if (result == null || result.Header == null)
                throw new Exception("Query returned no data.");

            // ---------------------------------
            // 2️⃣ Now interact with Excel (UI ONLY)
            // ---------------------------------

            var wb = _excelApp.ActiveWorkbook;
            if (wb == null)
                throw new Exception("No active workbook.");

            var sheet = (Excel.Worksheet)wb.Worksheets.Add();
            sheet.Name = sheetName;

            bool oldScreen = _excelApp.ScreenUpdating;
            var oldCalc = _excelApp.Calculation;

            _excelApp.ScreenUpdating = false;
            _excelApp.Calculation = Excel.XlCalculation.xlCalculationManual;

            try
            {
                int excelRow = 2;

                // ---------- HEADER ----------
                if (result.Header == null || result.Header.Length == 0)
                {
                    MessageBox.Show("Query returned no columns.");
                    return;
                }

                object[,] headerBlock =
                    new object[1, result.Header.Length];

                for (int i = 0; i < result.Header.Length; i++)
                    headerBlock[0, i] = result.Header[i];

                sheet.Range[
                    sheet.Cells[1, 1],
                    sheet.Cells[1, result.Header.Length]
                ].Value = headerBlock;

                for (int i = 0; i < result.Header.Length; i++)
                    headerBlock[0, i] = result.Header[i];

                sheet.Range[
                    sheet.Cells[1, 1],
                    sheet.Cells[1, result.Header.Length]
                ].Value = headerBlock;

                // ---------- DATA ----------
                foreach (var chunk in result.Chunks)
                    WriteChunk(sheet, chunk, ref excelRow);

                sheet.Columns.AutoFit();
            }
            finally
            {
                _excelApp.ScreenUpdating = oldScreen;
                _excelApp.Calculation = oldCalc;
            }
        }


        // =====================================================
        // BACKGROUND STREAM COLLECTOR
        // =====================================================

        private StreamingResult CollectStreamingChunks(
            DuckDbTableRegistry registry,
            string sql)
        {
            var chunks = new List<List<object[]>>();
            var buffer = new List<object[]>();

            object[] header = null;

            const int CHUNK = 50000;

            _form.ExecuteStreaming(registry, sql, reader =>
            {
                if (header == null)
                {
                    header = new object[reader.FieldCount];

                    for (int c = 0; c < reader.FieldCount; c++)
                        header[c] = reader.GetName(c);
                }

                var row = new object[reader.FieldCount];

                for (int c = 0; c < reader.FieldCount; c++)
                    row[c] = reader.IsDBNull(c) ? null : reader.GetValue(c);

                buffer.Add(row);

                if (buffer.Count >= CHUNK)
                {
                    chunks.Add(new List<object[]>(buffer));
                    buffer.Clear();
                }
            });

            if (buffer.Count > 0)
                chunks.Add(new List<object[]>(buffer));

            return new StreamingResult
            {
                Header = header ?? Array.Empty<object>(),
                Chunks = chunks ?? new List<List<object[]>>()
            };
        }

        private sealed class StreamingResult
        {
            public object[] Header { get; set; }
            public List<List<object[]>> Chunks { get; set; }
        }

        // =====================================================
        // CHUNK WRITER
        // =====================================================

        private static void WriteChunk(
            Excel.Worksheet sheet,
            List<object[]> rows,
            ref int startRow)
        {
            if (rows == null || rows.Count == 0 || rows[0].Length == 0)
                return;

            int r = rows.Count;
            int c = rows[0].Length;

            if (startRow + r > 1048576)
                throw new Exception("Excel row limit exceeded");

            var block = new object[r, c];

            for (int i = 0; i < r; i++)
                for (int j = 0; j < c; j++)
                    block[i, j] = rows[i][j];

            sheet.Range[
                sheet.Cells[startRow, 1],
                sheet.Cells[startRow + r - 1, c]
            ].Value = block;

            startRow += r;
        }

        // =====================================================
        // REGISTRY
        // =====================================================

        private DuckDbTableRegistry BuildRegistry()
        {
            var registry = new DuckDbTableRegistry();

            // =====================================================
            // 1️⃣ USER SOURCES (CSV / Parquet / PDF / Manual Sheets)
            // =====================================================

            foreach (var src in _sources)
            {
                switch (src.Kind)
                {
                    case TableSourceType.Excel:
                        {
                            var wb = _excelApp.ActiveWorkbook;
                            if (wb == null)
                                throw new Exception("No active workbook.");

                            var sheet = wb.Worksheets
                                .Cast<Excel.Worksheet>()
                                .FirstOrDefault(s =>
                                    s.Name.Equals(src.Name,
                                    StringComparison.OrdinalIgnoreCase));

                            if (sheet == null)
                                throw new Exception($"Sheet not found: {src.Name}");

                            int lastRow =
                                sheet.Cells.Find("*",
                                    SearchOrder: Excel.XlSearchOrder.xlByRows,
                                    SearchDirection: Excel.XlSearchDirection.xlPrevious
                                )?.Row ?? 1;

                            int lastCol =
                                sheet.Cells.Find("*",
                                    SearchOrder: Excel.XlSearchOrder.xlByColumns,
                                    SearchDirection: Excel.XlSearchDirection.xlPrevious
                                )?.Column ?? 1;

                            if (lastRow < 2)
                                throw new Exception($"Sheet '{src.Name}' has no data.");

                            Excel.Range range =
                                sheet.Range[
                                    sheet.Cells[1, 1],
                                    sheet.Cells[lastRow, lastCol]
                                ];

                            registry.RegisterExcel(src.Name, ReadSheet(range));
                            break;
                        }

                    case TableSourceType.Csv:
                        registry.RegisterCsv(src.Name, src.Path);
                        break;

                    case TableSourceType.Parquet:
                        registry.RegisterParquet(src.Name, src.Path);
                        break;

                    case TableSourceType.PdfText:
                        registry.RegisterPdfText(src.Name, src.Path);
                        break;

                    case TableSourceType.PdfTable:
                        registry.RegisterPdfTable(src.Name, src.Path);
                        break;
                }
            }

            // =====================================================
            // 2️⃣ AUTO-REGISTER EXCEL TABLES (CRITICAL FEATURE)
            // =====================================================

            var wbAuto = _excelApp.ActiveWorkbook;

            if (wbAuto != null)
            {
                foreach (Excel.Worksheet sheet in wbAuto.Worksheets)
                {
                    try
                    {
                        var tables = ExcelTableDetector.DetectTables(sheet);

                        int index = 1;

                        foreach (var t in tables)
                        {
                            Excel.Range range = sheet.Range[
                                sheet.Cells[t.Top, t.Left],
                                sheet.Cells[t.Bottom, t.Right]];

                            registry.RegisterExcel(
                            $"{sheet.Name.Replace(" ", "_")}_table_{index++}",
                            ReadSheet(range));
                        }
                    }
                    catch
                    {
                        // ignore sheets that fail detection
                    }
                }
            }

            return registry;
        }

        // =====================================================
        // EXCEL BULK READER
        // =====================================================

        private static List<Dictionary<string, object>> ReadSheet(Excel.Range range)
        {
            object[,] data = (object[,])range.Value2;

            int rows = data.GetLength(0);
            int cols = data.GetLength(1);

            var headers = new string[cols];

            for (int c = 1; c <= cols; c++)
                headers[c - 1] = data[1, c]?.ToString() ?? ("COL_" + c);

            var result = new List<Dictionary<string, object>>(rows - 1);

            for (int r = 2; r <= rows; r++)
            {
                var dict = new Dictionary<string, object>();

                for (int c = 1; c <= cols; c++)
                    dict[headers[c - 1]] = data[r, c];

                result.Add(dict);
            }

            return result;
        }

        // =====================================================
        // + EXCEL SHEET
        // =====================================================
        private void OnAddExcelSheet(object sender, RoutedEventArgs e)
        {
            Excel.Workbook wb = _excelApp.ActiveWorkbook;

            if (wb == null)
            {
                MessageBox.Show("No active workbook.");
                return;
            }

            var picker = new Window
            {
                Title = "Select Excel Sheet",
                Width = 300,
                Height = 400,
                WindowStartupLocation = WindowStartupLocation.CenterScreen
            };

            var list = new ListBox { Margin = new Thickness(10) };

            foreach (Excel.Worksheet ws in wb.Worksheets)
                list.Items.Add(ws);

            list.DisplayMemberPath = "Name";

            var ok = new Button
            {
                Content = "Add Sheet",
                Margin = new Thickness(10),
                HorizontalAlignment = HorizontalAlignment.Right
            };

            ok.Click += (_, __) =>
            {
                if (list.SelectedItem == null)
                {
                    MessageBox.Show("Select a sheet.");
                    return;
                }

                var sheet = (Excel.Worksheet)list.SelectedItem;

                int lastRow =
                    sheet.Cells.Find(
                        "*",
                        SearchOrder: Excel.XlSearchOrder.xlByRows,
                        SearchDirection: Excel.XlSearchDirection.xlPrevious
                    )?.Row ?? 1;

                int lastCol =
                    sheet.Cells.Find(
                        "*",
                        SearchOrder: Excel.XlSearchOrder.xlByColumns,
                        SearchDirection: Excel.XlSearchDirection.xlPrevious
                    )?.Column ?? 1;

                if (lastRow < 2)
                {
                    MessageBox.Show("Sheet has no data.");
                    return;
                }

                Excel.Range range =
                    sheet.Range[
                        sheet.Cells[1, 1],
                        sheet.Cells[lastRow, lastCol]
                    ];

                AddExcelSheet(sheet.Name, range);

                picker.Close();
            };

            var panel = new DockPanel();
            DockPanel.SetDock(ok, Dock.Bottom);

            panel.Children.Add(ok);
            panel.Children.Add(list);

            picker.Content = panel;
            picker.ShowDialog();
        }


        private void AddExcelSheet(string sheetName, Excel.Range range)
        {
            if (range == null)
            {
                MessageBox.Show("Invalid Excel range.");
                return;
            }

            var baseName = sheetName;
            var finalName = baseName;
            int i = 1;

            while (_sources.Any(s =>
                s.Name.Equals(finalName, StringComparison.OrdinalIgnoreCase)))
            {
                finalName = baseName + "_" + i;
                i++;
            }

            _excelRanges[finalName] = range;

            _sources.Add(new DataSourceVM
            {
                Name = finalName,
                Kind = TableSourceType.Excel
            });
        }

        // =====================================================
        // + CSV
        // =====================================================
        private void OnAddCsv(object sender, RoutedEventArgs e)
        {
            var dlg = new OpenFileDialog
            {
                Filter = "CSV (*.csv)|*.csv",
                Multiselect = false
            };

            if (dlg.ShowDialog() != true)
                return;

            _sources.Add(new DataSourceVM
            {
                Name = System.IO.Path.GetFileNameWithoutExtension(dlg.FileName),
                Kind = TableSourceType.Csv,
                Path = dlg.FileName
            });
        }

        private void OnAddParquet(object sender, RoutedEventArgs e)
        {
            var dlg = new OpenFileDialog
            {
                Filter = "Parquet (*.parquet)|*.parquet"
            };

            if (dlg.ShowDialog() != true)
                return;

            _sources.Add(new DataSourceVM
            {
                Name = System.IO.Path.GetFileNameWithoutExtension(dlg.FileName),
                Kind = TableSourceType.Parquet,
                Path = dlg.FileName
            });
        }

        private void OnAddPdf(object sender, RoutedEventArgs e)
        {
            var dlg = new OpenFileDialog
            {
                Filter = "PDF (*.pdf)|*.pdf"
            };

            if (dlg.ShowDialog() != true)
                return;

            string baseName =
                System.IO.Path.GetFileNameWithoutExtension(dlg.FileName);

            _sources.Add(new DataSourceVM
            {
                Name = "pdf_text_" + baseName,
                Kind = TableSourceType.PdfText,
                Path = dlg.FileName
            });

            _sources.Add(new DataSourceVM
            {
                Name = "pdf_tables_" + baseName,
                Kind = TableSourceType.PdfTable,
                Path = dlg.FileName
            });
        }

        // =====================================================
        // REMOVE SOURCE
        // =====================================================
        private void OnRemoveSource(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn &&
                btn.DataContext is DataSourceVM src)
            {
                _sources.Remove(src);
            }
        }

        private async void OnGenAiClicked(object sender, RoutedEventArgs e)
        {
            try
            {
                var registry = BuildRegistry();

                ExcelAutoRegistrar.RegisterWorkbook(_excelApp, registry);

                if (registry == null || registry.Tables.Count == 0)
                {
                    MessageBox.Show("No tables detected in workbook.");
                    return;
                }

                var userPrompt = AiPromptTextBox.Text?.Trim();

                if (string.IsNullOrWhiteSpace(userPrompt))
                {
                    MessageBox.Show("Enter a question for AI.");
                    return;
                }

                var mode = GetSelectedInsightMode();

                Mouse.OverrideCursor = Cursors.Wait;

                // =====================================================
                // MODE 1 — GENERATE SQL
                // =====================================================

                if (mode == InsightMode.GenerateSql)
                {
                    // Force ingestion once so DuckDB has tables
                    _form.Execute(registry, "SELECT 1");

                    var executor = DuckDbRuntime.Executor;

                    var tables = executor.GetDuckDbTables();

                    if (tables == null || tables.Count == 0)
                    {
                        MessageBox.Show("DuckDB has no tables loaded.");
                        return;
                    }

                    var orchestrator = new AiSqlOrchestrator();

                    // ⭐ Determine AI engine from UI
                    var aiService = new AiSqlService();

                    if (AiEngineCombo.SelectedIndex == 1)
                        aiService.Mode = AiSqlService.AiMode.Offline;
                    else
                        aiService.Mode = AiSqlService.AiMode.Online;

                    orchestrator.SetService(aiService);

                    var sql = await orchestrator.GenerateSqlAsync(
                        executor.Connection,
                        userPrompt);

                    if (string.IsNullOrWhiteSpace(sql))
                    {
                        MessageBox.Show("AI returned empty SQL.");
                        return;
                    }

                    SqlEditor.Text = sql;

                    CurrentQuestion = userPrompt;

                    return;
                }

                // =====================================================
                // MODE 2 — GENERATE INSIGHTS
                // =====================================================

                string dataPreview = null;

                if (ResultsGrid.ItemsSource != null)
                    dataPreview = BuildDataPreviewFromGrid();

                if (string.IsNullOrWhiteSpace(dataPreview))
                    dataPreview = BuildExcelPreview();

                if (string.IsNullOrWhiteSpace(dataPreview))
                {
                    MessageBox.Show("Run or Preview the query first.");
                    return;
                }

                var insightService = new AiInsightsService();

                var insight = await insightService.GenerateInsightsAsync(
                    dataPreview,
                    mode);

                if (InsightsTextBlock != null)
                    InsightsTextBlock.Text = insight ?? "No insights generated.";
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "AI Error");
            }
            finally
            {
                Mouse.OverrideCursor = null;
            }
        }
        private List<ColumnProfile> InferColumnsForSource(DataSourceVM src)
        {
            try
            {
                switch (src.Kind)
                {
                    // =====================================================
                    // 📊 EXCEL SHEET
                    // =====================================================
                    case TableSourceType.Excel:
                        {
                            var wb = _excelApp.ActiveWorkbook;
                            if (wb == null) return null;

                            var sheet = wb.Worksheets
                                .Cast<Excel.Worksheet>()
                                .FirstOrDefault(s =>
                                    s.Name.Equals(src.Name,
                                        StringComparison.OrdinalIgnoreCase));

                            if (sheet == null) return null;

                            Excel.Range used = sheet.UsedRange;
                     
                            if (used == null || used.Columns.Count == 0)
                                return null;

                            var list = new List<ColumnProfile>();

                            for (int c = 1; c <= used.Columns.Count; c++)
                            {
                                var header = used.Cells[1, c]?.Value2?.ToString();

                                if (string.IsNullOrWhiteSpace(header))
                                    continue;

                                list.Add(new ColumnProfile
                                {
                                    Name = header,
                                    DType = "string"
                                });
                            }

                            return list;
                        }

                    // =====================================================
                    // 📄 CSV FILE
                    // =====================================================
                    case TableSourceType.Csv:
                        {
                            if (!System.IO.File.Exists(src.Path))
                                return null;

                            using (var reader = new System.IO.StreamReader(src.Path))
                            {
                                var headerLine = reader.ReadLine();
                                if (string.IsNullOrWhiteSpace(headerLine))
                                    return null;

                                var headers = headerLine.Split(',');

                                return headers
                                    .Where(h => !string.IsNullOrWhiteSpace(h))
                                    .Select(h => new ColumnProfile
                                    {
                                        Name = h.Trim(),
                                        DType = "string"
                                    })
                                    .ToList();
                            }
                        }

                    // =====================================================
                    // 🧊 PARQUET (basic — fast)
                    // =====================================================
                    case TableSourceType.Parquet:
                        {
                            // Minimal safe fallback for now
                            // (You can upgrade later to real schema read)

                            return new List<ColumnProfile>
                {
                    new ColumnProfile
                    {
                        Name = "parquet_column",
                        DType = "string"
                    }
                };
                        }

                    // =====================================================
                    // 📄 PDF (best effort)
                    // =====================================================
                    case TableSourceType.PdfText:
                    case TableSourceType.PdfTable:
                        {
                            return new List<ColumnProfile>
                {
                    new ColumnProfile
                    {
                        Name = "content",
                        DType = "string"
                    }
                };
                        }
                }

                return null;
            }
            catch
            {
                return null;
            }
        }

        private string BuildDataPreviewFromGrid()
        {
            try
            {
                var view = ResultsGrid.ItemsSource as System.Data.DataView;
                if (view == null || view.Table.Rows.Count == 0)
                    return null;

                var table = view.Table;
                var sb = new StringBuilder();

                // headers
                foreach (System.Data.DataColumn col in table.Columns)
                    sb.Append(col.ColumnName).Append("\t");

                sb.AppendLine();

                int rows = Math.Min(table.Rows.Count, 20);

                for (int r = 0; r < rows; r++)
                {
                    var row = table.Rows[r];

                    foreach (var item in row.ItemArray)
                        sb.Append(item).Append("\t");

                    sb.AppendLine();
                }

                return sb.ToString();
            }
            catch
            {
                return null;
            }
        }

        private string BuildExcelPreview()
        {
            try
            {
                var wb = _excelApp.ActiveWorkbook;
                if (wb == null) return null;

                string sheetName =
                    string.IsNullOrWhiteSpace(SheetNameTextBox.Text)
                        ? "QUERY_RESULT"
                         : SheetNameTextBox.Text.Trim();

                var sheet = wb.Worksheets
                    .Cast<Excel.Worksheet>()
                    .FirstOrDefault(s =>
                        s.Name.Equals(sheetName, StringComparison.OrdinalIgnoreCase));

                if (sheet == null) return null;

                var used = sheet.UsedRange;
                if (used == null) return null;

                object[,] data = used.Value2 as object[,];
                if (data == null) return null;

                int rows = Math.Min(used.Rows.Count, 20);
                int cols = used.Columns.Count;

                var sb = new StringBuilder();

                // headers
                for (int c = 1; c <= cols; c++)
                    sb.Append(data[1, c]).Append("\t");

                sb.AppendLine();

                // rows
                for (int r = 2; r <= rows; r++)
                {
                    for (int c = 1; c <= cols; c++)
                        sb.Append(data[r, c]).Append("\t");

                    sb.AppendLine();
                }

                return sb.ToString();
            }
            catch
            {
                return null;
            }
        }

        private void OnCopyInsights(object sender, RoutedEventArgs e)
        {
            try
            {
                if (!string.IsNullOrWhiteSpace(InsightsTextBlock.Text))
                    Clipboard.SetText(InsightsTextBlock.Text);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Copy Error");
            }
        }

        private string BuildFullSchemaContext()
        {
            var sb = new StringBuilder();

            var wb = _excelApp?.ActiveWorkbook;

            if (wb == null)
                return "";

            foreach (Excel.Worksheet sheet in wb.Worksheets)
            {
                try
                {
                    var used = sheet.UsedRange;

                    if (used == null || used.Rows.Count < 2)
                        continue;

                    int cols = used.Columns.Count;

                    sb.AppendLine($"Table: {sheet.Name}");
                    sb.AppendLine("Columns:");

                    for (int c = 1; c <= cols; c++)
                    {
                        var header = used.Cells[1, c]?.Value2;

                        if (header == null)
                            continue;

                        sb.AppendLine($"- {header} (string)");
                    }

                    sb.AppendLine();
                }
                catch { }
            }

            return sb.ToString();
        }
        private string BuildSchemaFromRegistry(DuckDbTableRegistry registry)
        {
            var sb = new StringBuilder();

            foreach (var table in registry.Tables)
            {
                sb.AppendLine($"Table: {table.Name}");
                sb.AppendLine("Columns:");

                if (table.Source is List<Dictionary<string, object>> rows && rows.Count > 0)
                {
                    foreach (var col in rows[0].Keys)
                        sb.AppendLine($"- {col} (string)");
                }

                sb.AppendLine();
            }

            return sb.ToString();
        }

        private string BuildExcelFallbackSchema()
        {
            var sb = new StringBuilder();

            var wb = _excelApp?.ActiveWorkbook;
            if (wb == null)
                return "";

            foreach (Excel.Worksheet sheet in wb.Worksheets)
            {
                try
                {
                    Excel.Range used = sheet.UsedRange;
                    if (used == null)
                        continue;

                    int cols = used.Columns.Count;
                    int rows = used.Rows.Count;

                    if (rows < 2)
                        continue;

                    sb.AppendLine($"Table: {sheet.Name}");
                    sb.AppendLine("Columns:");

                    for (int c = 1; c <= cols; c++)
                    {
                        var header = used.Cells[1, c]?.Value2;

                        if (header == null)
                            continue;

                        string name = header.ToString();

                        if (!string.IsNullOrWhiteSpace(name))
                            sb.AppendLine($"- {name} (string)");
                    }

                    sb.AppendLine();
                }
                catch
                {
                }
            }

            return sb.ToString();
        }

        private string BuildRegistrySchemaContext(DuckDbTableRegistry registry)
        {
            if (registry == null || registry.Tables.Count == 0)
                return null;

            var sb = new StringBuilder();

            foreach (var table in registry.Tables)
            {
                sb.AppendLine($"Table: {table.Name}");
                sb.AppendLine("Columns:");

                try
                {
                    if (table.SourceType == TableSourceType.Excel)
                    {
                        var rows = table.Source as List<Dictionary<string, object>>;

                        if (rows != null && rows.Count > 0)
                        {
                            foreach (var col in rows[0].Keys)
                                sb.AppendLine($"- {col} (string)");
                        }
                    }
                    else if (table.SourceType == TableSourceType.Csv)
                    {
                        var path = table.Source?.ToString();

                        if (!string.IsNullOrWhiteSpace(path) && File.Exists(path))
                        {
                            var header = File.ReadLines(path).FirstOrDefault();

                            if (!string.IsNullOrWhiteSpace(header))
                            {
                                foreach (var col in header.Split(','))
                                    sb.AppendLine($"- {col.Trim()} (string)");
                            }
                        }
                    }
                    else
                    {
                        sb.AppendLine("- column1 (string)");
                    }
                }
                catch
                {
                }

                sb.AppendLine();
            }

            return sb.ToString();
        }

    }
}

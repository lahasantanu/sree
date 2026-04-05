using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using XLRaterUI.Configs;
using Newtonsoft.Json;
using Excel = Microsoft.Office.Interop.Excel;

namespace XLRaterUI
{
    public static class ChartForm
    {
        private static Chart _chart;
        private static ChartConfig _config;

        private static Excel.Application _excelApplication;
        private static Excel.Workbook _workbook;
        private static Excel.Worksheet _worksheet;
        private static Excel.Range _activeCell;

        private static Excel.Range _dataRange;

        private static Excel.ChartObject _excelChartObject;
        private static Excel.Chart _excelChart;

        private static List<string> _sheets;

        public static bool EnableEvent;
        
        public static void PopulateForm(string json, Excel.Application app, List<string> sheets)
        {
            _sheets = sheets;
            _chart = new Chart();
            EnableEvent = false;// to stop the TextChanged event of dataRange

            _config = JsonConvert.DeserializeObject<ChartConfig>(json);
            if (_config != null)
            {
                try
                {
                    _excelApplication = app;
                    _workbook = _excelApplication.OpenExcelWorkbook(_config.ExcelFileName);
                    _worksheet = _workbook.Worksheets[_config.ExcelSheetName];
                    _activeCell = _worksheet.Range[_config.ActiveCellAddress];

                    PopulateChartType();

                    if (!_config.ChartName.Equals(string.Empty))
                    {
                        _excelChartObject = _worksheet.ChartObjects(_config.ChartName);
                        _excelChart = _excelChartObject.Chart;

                        UpdateChartImage();

                        _dataRange = GetDataRange();
                        _chart.ComboBoxChartType.Text = _excelChart.ChartType.ToString(); //Enum.GetName(typeof(Excel.XlChartType), _excelChart.ChartType)
                        _chart.TextBoxDataRange.Text = $"\'{_dataRange.Parent.Name}\'!{_dataRange.Address}";

                        PopulateListBoxSeries();
                        PopulateListBoxFields();
                    }

                    EnableEvent = true;
                    _chart.ShowDialog();

                    _excelChart = null;
                    _excelChartObject = null;
                    Marshal.ReleaseComObject(_worksheet);
                    Marshal.ReleaseComObject(_workbook);
                }
                catch (Exception exception)
                {
                    MessageBox.Show(exception.Message);
                }
            }
        }

        private static void PopulateListBoxFields()
        {
            var fields = new List<string>();
            _chart.ListBoxFields.Items.Clear();

            for (int i = 1; i < _dataRange.Columns.Count + 1; i++)
            {
                var field = (string) (_dataRange.Cells[1, i] as Excel.Range)?.Value2;
                if (!string.IsNullOrEmpty(field))
                {
                    fields.Add(field);
                }
            }

            foreach (var field in fields)
                _chart.ListBoxFields.Items.Add(field);

        }

        private static void PopulateListBoxSeries()
        {
            List<string> seriesXLabelList = new List<string>();
            _chart.ListBoxSeries.Items.Clear();
            foreach (var series in _excelChart.SeriesCollection())
            {
                _chart.ListBoxSeries.Items.Add(series.Name);

                if (seriesXLabelList.Count == 0)
                    seriesXLabelList = GetSeriesXValueLabel(series.Formula);
            }

            foreach (var xLabel in seriesXLabelList)
                _chart.ListBoxCategory.Items.Add(xLabel);
        }

        private static List<string> GetSeriesXValueLabel(string seriesFormula)
        {
            var xLabelList = new List<string>();

            var startBracket = seriesFormula.IndexOf("(", StringComparison.Ordinal);
            var reverseString = new string(seriesFormula.ToCharArray().Reverse().ToArray());
            var closeBracket = reverseString.IndexOf(")", StringComparison.Ordinal);

            var seriesText = seriesFormula.Substring(startBracket + 1,
                seriesFormula.Length - (startBracket + 1) - (closeBracket + 1));

            var parameters = seriesText.Split(',');

            var xLabel = parameters[1].Trim();

            if (!xLabel.Equals(string.Empty))
            {
                var rng = _excelApplication.Range[xLabel];

                var offsetRange = rng.Offset[-1, 0];
                var header = offsetRange.Resize[1, 1];

                xLabelList.Add(header.Value2);

                //var rng = _excelApplication.Range[xLabel];
                //for (int i = 1; i <= rng.Columns.Count; i++)
                //    xLabelList.Add((string) (_dataRange.Cells[1, i] as Excel.Range)?.Value2);
            }

            return xLabelList;
        }

        private static Excel.Range GetDataRange()
        {
            Excel.Range dataRange = null;

            foreach (Excel.Series series in _excelChart.SeriesCollection())
            {
                Regex regex = new Regex(@"!Cht[0-9]{3}_XL");
                var dynamicRange = regex.IsMatch(series.Formula);

                if (series.Formula.Contains(_workbook.Name) && dynamicRange)
                {
                    var chartNumber = GetSubStringBetweenString(series.Formula, "!Cht", "_XL");
                    dataRange = _excelApplication.Range[$"Cht{chartNumber}_XL"];
                    _chart.CheckBoxAddNameRange.IsChecked = true;
                    return dataRange;
                }

                dataRange = dataRange == null
                    ? GetSeriesRange(series.Formula)
                    : _excelApplication.Range[dataRange, GetSeriesRange(series.Formula)];
            }

            return dataRange;
        }

        public static string GetSubStringBetweenString(string text, string startCharacter, string endCharacter)
        {
            return text.Equals(string.Empty)
                ? string.Empty
                : text.Substring((text.IndexOf(startCharacter, StringComparison.Ordinal) + startCharacter.Length), (text.IndexOf(endCharacter, StringComparison.Ordinal) - text.IndexOf(startCharacter, StringComparison.Ordinal) - startCharacter.Length));
        }

        private static Excel.Range GetSeriesRange(string seriesFormula)
        {
            Excel.Range seriesRange = null;

            var startBracket = seriesFormula.IndexOf("(", StringComparison.Ordinal);
            var reverseString = new string(seriesFormula.ToCharArray().Reverse().ToArray());
            var closeBracket = reverseString.IndexOf(")", StringComparison.Ordinal);

            var seriesText = seriesFormula.Substring(startBracket+1,
                seriesFormula.Length-(startBracket+1)-(closeBracket+1));


            var parameters = seriesText.Split(',');

            var seriesName = parameters[0];
            var seriesXValues = parameters[1];
            var seriesValues = parameters[2];

            Regex regex = new Regex(@"!Cht[0-9]{3}_XL");
            var dynamicRange = regex.IsMatch(seriesXValues);
            _chart.CheckBoxAddNameRange.IsChecked = dynamicRange;

            if (dynamicRange)
            {
                var range = seriesXValues.Substring(seriesXValues.IndexOf("!", StringComparison.Ordinal) + 1, "Cht001_XL".Length);
                seriesRange = _excelApplication.Range[range];
            }
            else
            {
                seriesRange = _excelApplication.Range[seriesValues];
                if (!seriesXValues.Equals(string.Empty))
                {
                    seriesRange = _excelApplication.Range[seriesRange, _excelApplication.Range[seriesXValues]];
                }

                seriesRange = _excelApplication.Range[seriesRange.Offset[-1, 0], seriesRange];
            }

            return seriesRange;
        }

        public static ImageSource LoadImageFromFile(Uri path)
        {
            var bitmap = new BitmapImage();
            bitmap.BeginInit();
            bitmap.UriSource = path;
            bitmap.CacheOption = BitmapCacheOption.OnLoad;
            bitmap.CreateOptions = BitmapCreateOptions.IgnoreImageCache;
            bitmap.EndInit();
            bitmap.Freeze(); //This is the magic line that releases/unlocks the file.
            return bitmap;
        }

        private static void PopulateChartType()
        {
            var chartTypeList = Enum.GetNames(typeof(Excel.XlChartType)).ToList();
            var list = chartTypeList.OrderBy(x => x);

            foreach (var chartType in list)
            {
                _chart.ComboBoxChartType.Items.Add(chartType);
            }
        }

        public static Excel.Workbook OpenExcelWorkbook(this Excel.Application app, string fullFileName)
        {
            Excel.Workbook wbk;
            try
            {
                var workbookName = System.IO.Path.GetFileName(fullFileName);
                wbk = app.Workbooks[workbookName];
            }
            catch
            {
                wbk = (Excel.Workbook) app.Workbooks.Open(fullFileName, 0);
            }

            return wbk;
        }

        public static void UpdateChart()
        {
            //var chartType = _chart.ComboBoxChartType.Text;
            var chartType = _chart.ComboBoxChartType.SelectedItem.ToString();
            _excelChart.ChartType = (Excel.XlChartType) Enum.Parse(typeof(Excel.XlChartType), chartType);
            _excelChart.Refresh();

            UpdateChartImage();
        }

        private static void UpdateChartImage()
        {
            var chartPath = Path.Combine(Path.GetTempPath(), "tempChart.gif");
            _excelChart.Export(chartPath, "GIF");

            _chart.ImageChart.Source = LoadImageFromFile(new Uri(chartPath));
        }

        public static void UpdateDataRange()
        {
            var dataRangeAddress = _chart.TextBoxDataRange.Text;
            try
            {
                _chart.TextBlockError.Text = string.Empty;
                _dataRange = _excelApplication.Range[dataRangeAddress];
                PopulateListBoxFields();
            }
            catch(Exception exception)
            {
                _chart.TextBlockError.Text = exception.Message;
            }
        }

        public static void CreateChart()
        {
            if (!(_chart.CheckBoxAddNameRange.IsChecked) ?? false)
                CreateStaticChart();
            else
                CreateDynamicChart();

            UpdateChartImage();
        }

        private static void CreateDynamicChart()
        {
            var chartName = GetNameForRange();

            if (chartName.Equals(string.Empty))
            {
                chartName = GetNewChartName();
            }

            _workbook.Names.Add(chartName,_dataRange);

            AddNameRange(chartName);
            GetChartObject();
            CreateChartsFromNameSeries(chartName);
        }

        private static void AddNameRange(string chartName)
        {
            var sheetName = _dataRange.Worksheet.Name;
            if (sheetName.Contains(" ")) sheetName = $"'{sheetName}'";

            string height = string.Empty;

            foreach (var xValue in _chart.ListBoxCategory.Items.Cast<string>().Select(x => x))
            {
                var columnX = GetFieldColumnNumber(xValue);
                var xRange = _dataRange.Worksheet.Range[_dataRange.Cells[2,columnX],_dataRange.Cells[_dataRange.Rows.Count,columnX]];

                height = string.Join(",", FormulaCountA(xRange));
            }

            //If there is no x-axis take the maximum of first series
            if (height.Equals(string.Empty))
            {
                foreach (var yValue in _chart.ListBoxSeries.Items.Cast<string>().Select(x => x))
                {
                    var columnY = GetFieldColumnNumber(yValue);
                    var xRange = _dataRange.Worksheet.Range[_dataRange.Cells[2, columnY], _dataRange.Cells[_dataRange.Rows.Count, columnY]];

                    height = string.Join(",", FormulaCountA(xRange));
                }
            }

            height = $"MAX({height})";

            //Name x-axis Range
            foreach (var xValue in _chart.ListBoxCategory.Items.Cast<string>().Select(x => x))
            {
                var columnX = GetFieldColumnNumber(xValue);
                var xName = $"{chartName}_{xValue}_Data".Replace(" ", "_");

                _workbook.Names.Add(xName,
                    $"={FormulaOffset($"{sheetName}!{(_dataRange.Cells[1, columnX] as Excel.Range)?.Address}", "1","0", height,"1")}");
            }

            //Name y-axis Range
            foreach (var yValue in _chart.ListBoxSeries.Items.Cast<string>().Select(y => y))
            {
                var columnY = GetFieldColumnNumber(yValue);
                var yName = $"{chartName}_{yValue}_Data".Replace(" ", "_");

                _workbook.Names.Add(yName,
                    $"={FormulaOffset($"{sheetName}!{(_dataRange.Cells[1, columnY] as Excel.Range)?.Address}", "1", "0", height, "1")}");
            }
        }

        private static void CreateChartsFromNameSeries(string chartName)
        {
            var xValues = _chart.ListBoxCategory.Items.Cast<string>().First() ?? string.Empty;
            xValues = $"='{_workbook.Name}'!{GetFieldNamedRange(chartName, xValues)}";

            foreach (var seriesName in _chart.ListBoxSeries.Items.Cast<string>().Select(x => x).ToArray())
            {
                var columnY = GetFieldColumnNumber(seriesName);
                var yName = $"={_dataRange.Worksheet.Name}!{(_dataRange.Cells[1, columnY] as Excel.Range)?.Address}";
                var yValues = $"='{_workbook.Name}'!{GetFieldNamedRange(chartName, seriesName)}";
                AddNewNamedSeries(yName, yValues, xValues);
            }
        }

        private static void AddNewNamedSeries(string name, string values, string xValues)
        {
            Excel.SeriesCollection seriesCollection = (Excel.SeriesCollection)_excelChartObject.Chart.SeriesCollection();
            var newSeries = seriesCollection.NewSeries();

            newSeries.Name = name;
            newSeries.Values = values;
            newSeries.XValues = xValues;
        }

        private static string GetFieldNamedRange(string chartName, string text)
        {
            return $"{chartName}_{text}_Data".Replace(" ", "_");
        }

        private static string FormulaCountA(Excel.Range range)
        {
            var sheetName = range.Worksheet.Name;
            sheetName = sheetName.Contains(" ")?$"'{sheetName}'":sheetName;

            return $"COUNTA({sheetName}!{range.Address})";
        }

        private static string FormulaOffset(string reference, string row, string column, string height, string width)
        {
            return $"OFFSET({reference},{row},{column},{height},{width})";
        }

        private static string GetNewChartName()
        {
            int i = 1;
            var chartName = $"Cht{i:000}_XL";

            while (ChartExist(chartName) || NameExist(chartName))
            {
                chartName = $"Cht{i++:000}_XL";
            }
            return chartName;
        }

        private static bool NameExist(string chartName)
        {
            return _workbook.Names.Cast<Excel.Name>().Any(name => name.Name.Equals(chartName));
        }

        private static bool ChartExist(string chartName)
        {
            foreach (Excel.Worksheet wks in _workbook.Worksheets)
            {
                foreach (Excel.ChartObject chartObject in wks.ChartObjects())
                {
                    if (chartObject.Chart.Name.Equals(chartName))
                    {
                        return true;
                    }
                }
            }
            return false;
        }

        private static string GetNameForRange()
        {
            foreach (Excel.Name name in _workbook.Names)
            {
                if (_dataRange.Address.Equals(GetNameAddress(name)))
                {
                    if (_dataRange.Worksheet.Name.Equals(name.RefersToRange.Worksheet.Name))
                    {
                        return name.Name;
                    }
                }
            }
            return string.Empty;
        }

        private static string GetNameAddress(Excel.Name name)
        {
            try
            {
                return name.RefersToRange.Address;
            }
            catch
            {
                return string.Empty;
            }
        }

        private static void CreateStaticChart()
        {
            GetChartObject();
            AddSeries();
        }

        private static void GetChartObject()
        {
            if (_excelChartObject == null)
            {
                Excel.ChartObjects xlCharts = (Excel.ChartObjects)_worksheet.ChartObjects(Type.Missing);
                _excelChartObject = (Excel.ChartObject)xlCharts.Add(_activeCell.Left, _activeCell.Top, 300, 240);
                _excelChart = _excelChartObject.Chart;
            }
            else
            {
                _excelChartObject.Chart.ChartArea.ClearContents();
            }
        }

        private static void AddSeries()
        {
            var seriesXNames = _chart.ListBoxCategory.Items.Cast<string>().Select(x => x).ToArray();
            var totalRow = _dataRange.Rows.Count;

            if (seriesXNames.Length > 0)//x-axis data present
            {
                int colXStart = GetFieldColumnNumber(seriesXNames[0]);
                int colXEnd = colXStart;

                foreach (var seriesXName in seriesXNames)
                {
                    if (GetFieldColumnNumber(seriesXName) == colXEnd + 1)
                        colXEnd = colXEnd + 1;
                    else
                        break;
                }


                foreach (var seriesName in _chart.ListBoxSeries.Items.Cast<string>().Select(x => x).ToArray())
                {
                    int colY = GetFieldColumnNumber(seriesName);

                    AddNewSeries((_dataRange.Cells[1, colY] as Excel.Range),
                        _dataRange.Worksheet.Range[(_dataRange.Cells[2, colY] as Excel.Range),
                            (_dataRange.Cells[totalRow, colY] as Excel.Range)],
                        _dataRange.Worksheet.Range[(_dataRange.Cells[2, colXStart] as Excel.Range),
                            (_dataRange.Cells[totalRow, colXEnd] as Excel.Range)]);
                }
            }
            else//x-axis data absent
            {
                foreach (var seriesName in _chart.ListBoxSeries.Items.Cast<string>().Select(x => x).ToArray())
                {
                    int colY = GetFieldColumnNumber(seriesName);

                    AddNewSeries((_dataRange.Cells[1, colY] as Excel.Range),
                        _dataRange.Worksheet.Range[(_dataRange.Cells[2, colY] as Excel.Range),
                            (_dataRange.Cells[totalRow, colY] as Excel.Range)], null);
                }
            }
        }

        private static void AddNewSeries(Excel.Range name, Excel.Range values, Excel.Range xValues)
        {
            Excel.SeriesCollection seriesCollection = (Excel.SeriesCollection) _excelChartObject.Chart.SeriesCollection();
            var newSeries = seriesCollection.NewSeries();

            newSeries.Name = $"='{name.Parent.Name}'!{name.Address}";
            newSeries.Values = values;

            if (xValues != null)
            {
                newSeries.XValues = xValues;
            }
        }

        private static int GetFieldColumnNumber(string fieldName)
        {
            for (int i = 1; i <= _dataRange.Columns.Count; i++)
            {
                if ((string)(_dataRange.Cells[1, i] as Excel.Range)?.Value2 == fieldName)
                    return i;
            }

            return 0;
        }

        public static void SwitchAxis()
        {
            List<string> categoryList = _chart.ListBoxCategory.Items.Cast<object>().Cast<string>().ToList();
            List<string> seriesList = _chart.ListBoxSeries.Items.Cast<object>().Cast<string>().ToList();

            _chart.ListBoxCategory.Items.Clear();
            _chart.ListBoxSeries.Items.Clear();

            foreach (var series in seriesList)
            {
                _chart.ListBoxCategory.Items.Add(series);
            }

            foreach (var category in categoryList)
            {
                _chart.ListBoxSeries.Items.Add(category);
            }

            CreateChart();
        }

        public static void GetRangeAddress()
        {
            //var rangeAddress = RangeSelectorForm.PopulateForm(_sheets);

            //if (rangeAddress.Trim().Equals(string.Empty))
            //    return;

            //_chart.TextBoxDataRange.Text = rangeAddress;

            _chart.Hide();
            _chart.TextBoxDataRange.Text = GetSelectedInputRange();
            _chart.ShowDialog();
        }


        public static string GetSelectedInputRange()
        {
            try
            {
                Excel.Range range = null;
                range = _excelApplication.InputBox("", Title: "Select Range", Type: 8) as Microsoft.Office.Interop.Excel.Range;

                if (range != null)
                {
                    var sheet = range.Worksheet;
                    var sheetName = sheet.Name;
                    return sheetName + "!" + range.AddressLocal[null, null, Microsoft.Office.Interop.Excel.XlReferenceStyle.xlA1, null, null];
                }

            }
            catch { 
                    // skip
                   }
            return "";
        }
    }
}

namespace XLRaterUI.Configs
{
    public class PowerpointConfig
    {
        public int Id { get; set; }
        public string PptFullFileName { get; set; }
        public int SlideNumber { get; set; }
        public double Left { get; set; }
        public double Top { get; set; }
        public double Height { get; set; }
        public double Width { get; set; }
        public string ExcelFullFileName { get; set; }
        public string SheetName { get; set; }
        public string RangeName { get; set; }
        public string ChartName { get; set; }
        public bool IsChart { get; set; }
        public bool HasBorder { get; set; }
        public string ErrorLog { get; set; }
        public string ErrorLogCellAddress { get; set; }

        public PowerpointConfig()
        {
        }

        public PowerpointConfig(int id,
            string pptFullFileName,
            string slideNumber,
            string left,
            string top,
            string height,
            string width,
            string excelFullFileName,
            string sheetName,
            string rangeChartName,
            string chartFlag,
            string errorLogCellAddress)
        {
            Id = id;
            PptFullFileName = pptFullFileName;
            SlideNumber = CInt(slideNumber);
            
            Left = CFloat(left);
            Top = CFloat(top);
            Height = CFloat(height);
            Width = CFloat(width);
            ExcelFullFileName = excelFullFileName;
            SheetName = sheetName;

            var isChart = chartFlag.ToLower().StartsWith("y");

            RangeName = isChart ? string.Empty : rangeChartName;
            ChartName = isChart ? rangeChartName : string.Empty;
            IsChart = isChart;
            HasBorder = chartFlag.ToLower().Contains("[b]");

            ErrorLogCellAddress = errorLogCellAddress;
        }

        public PowerpointConfig(int id)
        {
            Id = id;
            PptFullFileName = string.Empty;
            SlideNumber = 1;
            Left = 0;
            Top = 0;
            Height = 0;
            Width = 0;
            ExcelFullFileName = string.Empty;
            SheetName = string.Empty;
            RangeName = string.Empty;
            ChartName = string.Empty;
            IsChart = false;
            HasBorder = false;
            ErrorLogCellAddress = string.Empty;
        }

        public static double CFloat(string text)
        {
            double.TryParse(text, out var number);
            return number;
        }

        public static int CInt(string text)
        {
            int.TryParse(text, out var number);
            return number;
        }
    }
}
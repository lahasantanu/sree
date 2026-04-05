namespace XLRaterUI.Configs
{
    public class ExcelConfig
    {
        public int Id { get; set; }
        public bool CreateFile { get; set; }
        public string OutputFullFileName { get; set; }
        public string OutputSheetName { get; set; }
        public string OutputRangeName { get; set; }
        public string SourceSheetName { get; set; }
        public string SourceRangeName { get; set; }
        public string ErrorLog { get; set; }
        public string ErrorLogCellAddress { get; set; }

        public ExcelConfig()
        {
        }

        public ExcelConfig(int id,
            string createFile,
            string outputFullFileName,
            string outputSheetName,
            string outputRangeName,
            string sourceSheetName,
            string sourceRangeName,
            string errorLogCellAddress)
        {
            Id = id;
            CreateFile = createFile.ToLower().Contains("y");
            OutputFullFileName = outputFullFileName;
            OutputSheetName = outputSheetName;
            OutputRangeName = outputRangeName;
            SourceSheetName = sourceSheetName;
            SourceRangeName = sourceRangeName;
            ErrorLogCellAddress = errorLogCellAddress;
        }

        public ExcelConfig(int id)
        {
            Id = id;
            CreateFile = false;
            OutputFullFileName = string.Empty;
            OutputSheetName = string.Empty;
            OutputRangeName = string.Empty;
            SourceSheetName = string.Empty;
            SourceRangeName = string.Empty;
            ErrorLogCellAddress = string.Empty;
        }
    }
}
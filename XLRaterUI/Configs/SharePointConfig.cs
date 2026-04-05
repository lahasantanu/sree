namespace XLRaterUI.Configs
{
    public class SharePointConfig
    {
        public int Id { get; set; }
        public string FilePath { get; set; }
        public string URL { get; set; }
        public string LibraryPath { get; set; }
        public string ErrorLog { get; set; }
        public string ErrorLogCellAddress { get; set; }

        public SharePointConfig()
        {
        }

        public SharePointConfig(int id, string filePath, string url, string libraryPath, string errorLog, string errorLogCellAddress)
        {
            Id = id;
            FilePath = filePath;
            URL = url;
            LibraryPath = libraryPath;
            ErrorLog = errorLog;
            ErrorLogCellAddress = errorLogCellAddress;
        }

        public SharePointConfig(int id)
        {
            Id = id;
            FilePath = string.Empty;
            URL = string.Empty;
            LibraryPath = string.Empty;
            ErrorLog = string.Empty;
            ErrorLogCellAddress = string.Empty;
        }
    }

}

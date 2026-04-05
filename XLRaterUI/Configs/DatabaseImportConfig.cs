using System.Collections.Generic;
using Newtonsoft.Json;

namespace XLRaterUI.Configs
{
    public class DatabaseImportConfig
    {
        public int Id { get; set; }
        public string DataBase { get; set; }
        public string Header { get; set; }
        public string Delimiter { get; set; }
        public bool ImportAsText { get; set; }
        public int TotalColumnsToImportAsText { get; set; }
        public string DataSource { get; set; }
        public string UserId { get; set; }
        public string Password { get; set; }
        public string Query { get; set; }
        public string OutputSheet { get; set; }
        public bool AppendData { get; set; }
        public string ErrorLog { get; set; }
        public string ErrorLogCellAddress { get; set; }
        public bool Import { get; set; }

        public DatabaseImportConfig(int id)
        {
            Id = id;
            DataBase = string.Empty;
            Header = string.Empty;
            Delimiter = string.Empty;
            ImportAsText = false;
            TotalColumnsToImportAsText = 0;
            DataSource = string.Empty;
            UserId = string.Empty;
            Password = string.Empty;
            Query = string.Empty;
            OutputSheet = string.Empty;
            AppendData = false;
            ErrorLog = string.Empty;
            ErrorLogCellAddress = string.Empty;
            Import = true;
        }

      
    }

}

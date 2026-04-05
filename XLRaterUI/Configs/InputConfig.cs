using System.Collections.Generic;
using Newtonsoft.Json;

namespace XLRaterUI.Configs
{
    public class InputConfig
    {
        public int Id { get; set; }
        public string FilePath { get; set; }
        public string SheetName { get; set; }
        public string Header { get; set; }
        public string Range { get; set; }
        public bool ImportAsText { get; set; }
        public int TotalColumnsToImportAsText { get; set; }
        public string Columns { get; set; }
        public string Conditions { get; set; }
        public string Where { get; set; }
        public List<string> GroupBy { get; set; }
        public string UniqueKey { get; set; }
        public string OutputSheet { get; set; }
        public bool AppendData { get; set; }
        public string ErrorLog { get; set; }
        public string ErrorLogCellAddress { get; set; }
        public bool Import { get; set; }

        public InputConfig(int id)
        {
            Id = id;
            FilePath = "";
            SheetName = "";
            Header = "";
            Range = "";
            ImportAsText = false;
            TotalColumnsToImportAsText = 0;
            Columns = "";
            Conditions = "";
            Where = "";
            GroupBy = null;
            UniqueKey = "";
            OutputSheet = "";
            AppendData = false;
            ErrorLog = "";
            ErrorLogCellAddress = "";
            Import = false;
        }
    }
}

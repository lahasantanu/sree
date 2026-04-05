namespace XLRaterUI.Configs
{
    public class ProcessConfig
    {
        public int Id { get; set; }
        public string DataSheetName { get; set; }
        public string Query { get; set; }
        public string RefreshMethod { get; set; }
        public int NumberOfRowsColumnsToBeRefreshed { get; set; }
        public string ClearMethod { get; set; }
        public string ErrorLog { get; set; }
        public string ErrorLogCellAddress { get; set; }

        public ProcessConfig(int id)
        {
            Id = id;
            DataSheetName = string.Empty;
            Query = "SELECT 1";
            RefreshMethod = "Sheet";
            NumberOfRowsColumnsToBeRefreshed = 1;
            ClearMethod = "Delete";
            ErrorLogCellAddress = string.Empty;
        }
    }


}
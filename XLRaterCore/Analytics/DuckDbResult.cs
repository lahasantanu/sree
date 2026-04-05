using System.Data;

namespace XLRaterCore.Analytics
{
    public sealed class DuckDbResult
    {
        public bool IsSuccess { get; }
        public string Error { get; }
        public DataTable Table { get; }

        private DuckDbResult(bool success, DataTable table, string error)
        {
            IsSuccess = success;
            Table = table;
            Error = error;
        }

        public static DuckDbResult Success(DataTable table)
            => new DuckDbResult(true, table, null);

        public static DuckDbResult Failure(string error)
            => new DuckDbResult(false, null, error);
    }
}

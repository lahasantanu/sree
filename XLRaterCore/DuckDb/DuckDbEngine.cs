using DuckDB.NET.Data;

namespace XLRaterCore.DuckDB
{
    public static class DuckDbEngine
    {
        private static DuckDBConnection _connection;

        public static DuckDBConnection GetConnection()
        {
            if (_connection == null)
            {
                _connection = new DuckDBConnection("DataSource=:memory:");
                _connection.Open();
            }

            return _connection;
        }
    }
}
using System;
using System.Data;
using System.Data.OleDb;
using System.IO;
using System.Linq;
using System.Text;
using System.Xml;

namespace XLRaterUI
{
    static internal class Connection
    {
        public static DataTable GetDataFromExcelFile(string fileName, string query, bool hasHeader = true)
        {
            var hdr = hasHeader ? "Yes" : "No";
            var dt = new DataTable();

            using (var conn = new OleDbConnection($"Provider=Microsoft.ACE.OLEDB.12.0; Data Source = {fileName};Extended Properties = \"Excel 12.0 Xml;HDR={hdr};IMEX=1\";"))
            {
                conn.Open();
                using (var adapter = new OleDbDataAdapter(query, conn))
                {
                    adapter.Fill(dt);
                }
            }

            return dt;
        }

        public static DataTable GetDataFromTextFile(string fullFileName, string query, string delimiter, bool importAsText, int totalColumnsToImportAsText, bool hasHeader = true)
        {
            var hdr = hasHeader ? "Yes" : "No";
            var directoryName = System.IO.Path.GetDirectoryName(fullFileName);
            var dt = new DataTable();

            WriteSchemaFile(fullFileName, delimiter, importAsText, totalColumnsToImportAsText, hasHeader);

            using (var conn = new OleDbConnection($"Provider=Microsoft.ACE.OLEDB.12.0; Data Source = {directoryName};Extended Properties = \"text;HDR={hdr};IMEX=1\";"))
            {
                conn.Open();
                using (var adapter = new OleDbDataAdapter(query, conn))
                {
                    adapter.Fill(dt);
                }
            }
            return dt;
        }

        public static DataTable GetDataFromOracle(string dataSourceConnection, string query)
        {
            var dt = new DataTable();
            using (var conn = new OleDbConnection($"Provider=OraOLEDB.Oracle; Data Source = {dataSourceConnection};"))
            {
                conn.Open();
                using (var adapter = new OleDbDataAdapter(query, conn))
                {
                    adapter.Fill(dt);
                }
            }
            return dt;
        }

        private static void WriteSchemaFile(string fullFileName, string delimiter, bool importAsText, int totalColumnsToImportAsText, bool hasHeader)
        {
            var directoryName = System.IO.Path.GetDirectoryName(fullFileName) ?? string.Empty;
            var file = Path.GetFileName(fullFileName);
            var fileType = Path.GetExtension(fullFileName) ?? string.Empty;
            var header = hasHeader ? "True" : "False";

            using (FileStream stream = File.Open(Path.Combine(directoryName, "schema.ini"), FileMode.Create, FileAccess.Write, FileShare.None))
            {
                using (var writer = new StreamWriter(stream))
                {
                    writer.WriteLine($"[{file}]");
                    writer.WriteLine($"ColNameHeader={header}");

                    writer.WriteLine(Equals(GetEncoding(fullFileName), Encoding.ASCII)
                        ? "CharacterSet = ANSI"
                        : "CharacterSet = UNICODE");

                    if (delimiter.Trim() == "")
                    {
                        if (fileType.Contains("txt"))
                            writer.WriteLine("Format=TabDelimited");
                        else if (fileType.Contains("csv"))
                            writer.WriteLine("Format=CsvDelimited");
                    }
                    else
                    {
                        writer.WriteLine($"Format=Delimited({delimiter})");
                    }

                    if (importAsText)
                    {
                        writer.WriteLine("MaxScanRows = 0");
                        if (totalColumnsToImportAsText == 0)
                        {
                            writer.WriteLine("ImportMixedTypes=Text");
                        }
                        else
                        {
                            for (int i = 1; i <= totalColumnsToImportAsText; i++)
                            {
                                writer.WriteLine($"Col{i}=F{i} Char");
                            }
                        }
                    }
                }
            }
        }

        public static Encoding GetEncoding(string filename)
        {
            // Read the BOM
            var bom = new byte[4];
            using (var file = new FileStream(filename, FileMode.Open, FileAccess.Read))
            {
                file.Read(bom, 0, 4);
            }

            // Analyze the BOM
            if (bom[0] == 0x2b && bom[1] == 0x2f && bom[2] == 0x76) return Encoding.UTF7;
            if (bom[0] == 0xef && bom[1] == 0xbb && bom[2] == 0xbf) return Encoding.UTF8;
            if (bom[0] == 0xff && bom[1] == 0xfe) return Encoding.Unicode; //UTF-16LE
            if (bom[0] == 0xfe && bom[1] == 0xff) return Encoding.BigEndianUnicode; //UTF-16BE
            if (bom[0] == 0 && bom[1] == 0 && bom[2] == 0xfe && bom[3] == 0xff) return Encoding.UTF32;
            return Encoding.ASCII;
        }

        public static DataTable GetDataFromXmlFile(string dataSource, string query = "")
        {
            var xml = System.IO.File.ReadAllText(dataSource);
            var fileName = System.IO.Path.GetFileName(dataSource);
            var fileExtension = System.IO.Path.GetExtension(dataSource);

            var csvFileName = fileName.Replace(fileExtension, ".csv");

            var filePath = Path.Combine(Path.GetTempPath(), csvFileName);

            if (string.IsNullOrWhiteSpace(query))
            {
                query = $"SELECT * FROM [{csvFileName}]";
            }

            query = query.Replace(fileName, csvFileName);

            var dt = ParseXmlToDataTable(xml);
            dt.ToCsv(filePath);
            return GetDataFromTextFile(filePath, query, ",", false, 0);
        }

        private static DataTable ParseXmlToDataTable(string xml)
        {
            try
            {
                DataSet ds = new DataSet();
                ds.ReadXml(new XmlTextReader(new StringReader(xml)));
                return ds.Tables[0];
            }
            catch (Exception exception)
            {
                throw new Exception($"Error in parsing XML \r{exception.Message}");
            }
        }


        /// <summary>
        /// This method retrieves the excel sheet names from 
        /// an excel workbook.
        /// </summary>

        public static string[] GetExcelSheetNames(string excelFile)
        {
            OleDbConnection objConn = null;
            System.Data.DataTable dt = null;

            try
            {
                // Connection String. Change the excel file to the file you
                // will search.
                string connString = $"Provider=Microsoft.ACE.OLEDB.12.0; " +
                                    $"Data Source = {excelFile};Extended Properties = \"Excel 12.0 Xml;\";";
                // Create connection object by using the preceding connection string.
                objConn = new OleDbConnection(connString);
                // Edit connection with the database.
                objConn.Open();
                // Get the data table containing the schema guid.
                dt = objConn.GetOleDbSchemaTable(OleDbSchemaGuid.Tables, null);

                if (dt == null)
                {
                    return null;
                }

                var excelSheets = new string[dt.Rows.Count];
                int i = 0;

                // Add the sheet name to the string array.
                foreach (DataRow row in dt.Rows)
                {
                    if (!row["TABLE_NAME"].ToString().ToLower().Contains("filterdatabase"))
                    {
                        excelSheets[i] = row["TABLE_NAME"].ToString();
                        i++;
                    }
                }

                return excelSheets;
            }
            catch 
            {
                return null;
            }
            finally
            {
                // Clean up.
                if (objConn != null)
                {
                    objConn.Close();
                    objConn.Dispose();
                }

                dt?.Dispose();
            }
        }

        public static DataTable GetDataFromAccess(string dataSource, string query)
        {
            var dt = new DataTable();
            using (var conn = new OleDbConnection($"Provider=Microsoft.ACE.OLEDB.12.0; Data Source = {dataSource};"))
            {
                conn.Open();
                using (var adapter = new OleDbDataAdapter(query, conn))
                {
                    adapter.Fill(dt);
                }
            }
            return dt;
        }

        public static string[] GetAccessTableNames(string dataSource)
        {
            string[] tables = new string[] { };

            using (var conn = new OleDbConnection($"Provider=Microsoft.ACE.OLEDB.12.0; Data Source = {dataSource};"))
            {
                conn.Open();
                var dt = conn.GetOleDbSchemaTable(OleDbSchemaGuid.Tables, null);
                if (dt != null)
                    tables = dt.AsEnumerable().Select(r => r.Field<string>("TABLE_NAME")).ToArray();
            }

            return tables;
        }
    }
}

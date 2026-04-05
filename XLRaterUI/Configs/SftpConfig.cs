namespace XLRaterUI.Configs
{
    public class SftpConfig
    {
        public int Id { get; set; }
        public string LocalFilePath { get; set; }
        public string ServerFolderPath { get; set; }
        public string Host { get; set; }
        public string UserName { get; set; }
        public string PublicKeyPath { get; set; }
        public string  Port { get; set; }
        public string ErrorLog { get; set; }
        public string ErrorLogCellAddress { get; set; }

        public SftpConfig(int id, string localFilePath, string serverFolderPath, string host, string port, string userName, string publicKeyPath, string errorLog, string errorLogCellAddress)
        {
            Id = id;
            LocalFilePath = localFilePath;
            ServerFolderPath = serverFolderPath;
            Host = host;
            UserName = userName;
            PublicKeyPath = publicKeyPath;
            Port = port;
            ErrorLog = errorLog;
            ErrorLogCellAddress = errorLogCellAddress;
        }

        public SftpConfig()
        {
            
        }

        public SftpConfig(int id)
        {
            Id = id;
            LocalFilePath = string.Empty;
            ServerFolderPath = string.Empty;
            Host = string.Empty;
            UserName = string.Empty;
            PublicKeyPath = string.Empty;
            Port = string.Empty;
            ErrorLog = string.Empty;
            ErrorLogCellAddress = string.Empty;
        }

    }

}

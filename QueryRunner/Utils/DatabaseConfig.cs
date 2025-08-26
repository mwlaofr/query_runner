using System;

namespace QueryRunner
{
    internal class DatabaseConfig
    {
        public string Name { get; set; }
        public string Vpn { get; set; } = "GCP";
        public bool Org { get; set; } = true;
        public bool SqlServer { get; set; } = true;
        public string ConnectionString { get; set; }
        public string EncryptedConnectionString { get; set; }
        public string CustomQuery { get; set; } = null;

        // Método para descriptografar a ConnectionString
        public string GetDecryptedConnectionString()
        {
            return CryptoHelper.Decrypt(EncryptedConnectionString);
        }
    }
}

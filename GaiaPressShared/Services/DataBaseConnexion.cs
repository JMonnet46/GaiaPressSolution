// GaiaPressShared/Services/DatabaseConnection.cs
using Microsoft.Data.SqlClient;

namespace GaiaPressShared.Services
{
    public static class DatabaseConnection
    {
        // Chaîne de connexion sécurisée (à adapter selon ton environnement)
        private static readonly string _connectionString =
            "Server=tcp:your-server.database.windows.net,1433;" +
            "Initial Catalog=your_database;" +
            "Persist Security Info=False;" +
            "User ID=your_username;" +
            "Password=your_password;" +
            "MultipleActiveResultSets=False;" +
            "Encrypt=True;" +
            "TrustServerCertificate=False;" +
            "Connection Timeout=30;";

        /// <summary>
        /// Obtient la chaîne de connexion
        /// </summary>
        public static string ConnectionString => _connectionString;

        /// <summary>
        /// Teste la connexion à la BD
        /// </summary>
        public static bool TestConnection()
        {
            try
            {
                using (var connection = new SqlConnection(_connectionString))
                {
                    connection.Open();
                    return connection.State == System.Data.ConnectionState.Open;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erreur de connexion : {ex.Message}");
                return false;
            }
        }
    }
}

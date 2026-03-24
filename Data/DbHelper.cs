
using Microsoft.Data.SqlClient;

namespace CipherNotes.Data
{
    public class DbHelper
    {
        private readonly string _connectionString;//connectionString store

        public DbHelper(IConfiguration config)
        {
            _connectionString = config.GetConnectionString("DefaultConnection");
        }

        public SqlConnection GetConnection()
        {
            return new SqlConnection(_connectionString);
        }

    }
}

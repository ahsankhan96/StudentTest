using System.Data;
using Microsoft.Data.SqlClient;

namespace Infrastructure.Database
{
    public class SqlConnectionFactory
    {
        private readonly string _connection;

        public SqlConnectionFactory(string connection)
        {
            _connection = connection;
        }

        public IDbConnection Create() => new SqlConnection(_connection);
    }
}

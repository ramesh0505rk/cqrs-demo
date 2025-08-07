using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System.Data;
using Microsoft.Extensions.Logging;

namespace Employee.Infrastructure.Presistence
{
    public class DbConnectionFactory : IDbConnectionFactory, IDisposable
    {
        private readonly IConfiguration _configuration;
        private readonly ILogger<DbConnectionFactory> _logger;

        public DbConnectionFactory(IConfiguration configuration, ILogger<DbConnectionFactory> logger)
        {
            _configuration = configuration;
            _logger = logger;
        }

        public async Task<IDbConnection> GetOpenConnection(CancellationToken cancellationToken)
        {
            try
            {
                var connectionString = _configuration.GetConnectionString("Employee");
                var connection = new SqlConnection(connectionString);
                await connection.OpenAsync(cancellationToken);
                return connection;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to open DB connection.");
                throw;
            }
        }

        public void Dispose() { }
    }
}

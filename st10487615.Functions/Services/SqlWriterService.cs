using Dapper;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using st10487615.Shared.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace st10487615.Functions.Services
{
    public class SqlWriterService
    {
        private readonly string _connectionString;
        private readonly ILogger<SqlWriterService> _logger;
        public SqlWriterService(IConfiguration config, ILogger<SqlWriterService> logger)
        {
            _connectionString = config["SqlConnectionString"];
            _logger = logger;
        }

        public async Task WriteAsync(ProcessedEvent e)
        {
            const string sql = @"INSERT INTO ProcessedEvents (EventId, Source, EventType, Payload, ProcessedAt, ProcessingLatencyMs)
                                 VALUES (@EventId, @Source, @EventType, @Payload, @ProcessedAt, @ProcessingLatencyMs)";
            try
            {
                await using var conn = new SqlConnection(_connectionString);
                await conn.OpenAsync();
                await conn.ExecuteAsync(sql, e);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "SQL write failed");
                throw;
            }
        }
    }
}

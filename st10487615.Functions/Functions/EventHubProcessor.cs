
using Microsoft.Azure.WebJobs;
using Microsoft.Extensions.Logging;
using st10487615.Functions.Services;
using st10487615.Shared.Models;
using System;
using System.Text.Json;
using System.Threading.Tasks;

namespace st10487615.Functions.Functions
{
    public class EventHubProcessor
    {
        private readonly SqlWriterService _sqlWriter;
        private readonly CosmosWriterService _cosmosWriter;
        private readonly ILogger<EventHubProcessor> _logger;

        public EventHubProcessor(SqlWriterService sqlWriter, CosmosWriterService cosmosWriter, ILogger<EventHubProcessor> logger)
        {
            _sqlWriter = sqlWriter;
            _cosmosWriter = cosmosWriter;
            _logger = logger;
        }

        [FunctionName("EventHubProcessor")]
        public async Task Run([EventHubTrigger("sales-events", Connection = "EventHubConnection")] string[] messages)
        {
            foreach (var msg in messages)
            {
                _logger.LogInformation("Processing message: {msg}", msg);
                try
                {
                    // parse minimally
                    var doc = JsonDocument.Parse(msg);
                    var evt = new ProcessedEvent
                    {
                        EventId = Guid.NewGuid().ToString(),
                        Payload = msg,
                        EventType = doc.RootElement.TryGetProperty("type", out var t) ? t.GetString() ?? "unknown" : "unknown",
                        Source = doc.RootElement.TryGetProperty("source", out var s) ? s.GetString() ?? "unknown" : "unknown",
                        ProcessedAt = DateTime.UtcNow
                    };

                    // write raw to Cosmos for replay + analytics
                    await _cosmosWriter.WriteAsync(evt);

                    // optionally enrich / transform then write relational row to SQL
                    await _sqlWriter.WriteAsync(evt);

                    _logger.LogInformation("Processed and stored event {eventId}", evt.EventId);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Failed to process message");
                }
            }
        }
    }
}

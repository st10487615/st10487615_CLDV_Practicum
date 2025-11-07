using Microsoft.Azure.Cosmos;
using Microsoft.Extensions.Configuration;
using st10487615.Shared.Models;
using System.Threading.Tasks;

namespace st10487615.Functions.Services
{
    public class CosmosWriterService
    {
        private readonly CosmosClient _client;
        private readonly Container _container;
        public CosmosWriterService(IConfiguration config)
        {
            var endpoint = config["CosmosEndpoint"];
            var key = config["CosmosKey"];
            var dbName = config["CosmosDatabase"];
            var containerName = config["CosmosContainer"];
            _client = new CosmosClient(endpoint, key);
            _container = _client.GetContainer(dbName, containerName);
        }

        public async Task WriteAsync(ProcessedEvent evt)
        {
            // set partition key property
            var item = new
            {
                id = evt.EventId,
                source = evt.Source ?? "unknown",
                eventType = evt.EventType ?? "unknown",
                payload = evt.Payload,
                processedAt = evt.ProcessedAt
            };
            await _container.CreateItemAsync(item, new PartitionKey(item.source));
        }
    }
}

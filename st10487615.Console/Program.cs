using Azure.Messaging.EventHubs;
using Azure.Messaging.EventHubs.Producer;
using Microsoft.Extensions.Configuration;
using System.Text.Json;

var config = new ConfigurationBuilder()
    .AddJsonFile("appsettings.json", optional: true)
    .AddEnvironmentVariables()
    .Build();

var connectionString = config["EventHub:ConnectionString"];
var eventHubName = config["EventHub:Name"];

var producer = new EventHubProducerClient(connectionString, eventHubName);

for (int batchNum = 0; batchNum < 100; batchNum++)
{
    using EventDataBatch batch = await producer.CreateBatchAsync();
    for (int i = 0; i < 200; i++)
    {
        var payload = JsonSerializer.Serialize(new
        {
            type = "purchase",
            source = "web",
            amount = new Random().Next(50, 1000),
            timestamp = DateTime.UtcNow
        });

        batch.TryAdd(new EventData(BinaryData.FromString(payload)));
    }

    await producer.SendAsync(batch);
    Console.WriteLine($"Batch {batchNum + 1} sent successfully!");
}

Console.WriteLine("✅ All events sent.");
await producer.DisposeAsync();

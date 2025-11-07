using st10487615.Functions.Services;
using Microsoft.Azure.Functions.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection;
using st10487615.Functions.Services;

[assembly: FunctionsStartup(typeof(ClDV.Functions.Startup))]

namespace ClDV.Functions
{
    public class Startup : FunctionsStartup
    {
        public override void Configure(IFunctionsHostBuilder builder)
        {
            builder.Services.AddSingleton<SqlWriterService>();
            builder.Services.AddSingleton<CosmosWriterService>();
        }
    }
}
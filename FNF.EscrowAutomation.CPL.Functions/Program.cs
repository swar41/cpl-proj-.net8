using FNF.EscrowAutomation.CPL.Core.IService.External;
using FNF.EscrowAutomation.CPL.Core.IService.Persistence;
using FNF.EscrowAutomation.CPL.Infrastructure.ExternalService;
using FNF.EscrowAutomation.CPL.Persistence.Context;
using FNF.EscrowAutomation.CPL.Persistence.Service;
using Microsoft.Azure.Functions.Worker;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

var host = new HostBuilder()
    .ConfigureFunctionsWorkerDefaults()
    .ConfigureServices(services =>
    {
        // DB — swap UseSqlServer for your actual connection string env var
        services.AddDbContext<CplDbContext>(options =>
            options.UseSqlServer(Environment.GetEnvironmentVariable("CplDbContext_Connection")));

        services.AddScoped<IValidationService, ValidationService>();

        services.AddHttpClient<ISpsOrderServiceClient, SpsOrderServiceClient>(client =>
        {
            client.BaseAddress = new Uri(Environment.GetEnvironmentVariable("SpsService__BaseUrl") ?? "https://localhost");
        });

        services.AddHttpClient<IAgentTraxServiceClient, AgentTraxServiceClient>(client =>
        {
            client.BaseAddress = new Uri(Environment.GetEnvironmentVariable("AgentTraxService__BaseUrl") ?? "https://localhost");
        });

        services.AddHttpClient<ISmartViewServiceClient, SmartViewServiceClient>(client =>
        {
            client.BaseAddress = new Uri(Environment.GetEnvironmentVariable("SmartViewService__BaseUrl") ?? "https://localhost");
        });

        services.AddScoped<ISpsDocumentDistributionServiceClient, SpsDocumentDistributionServiceClient>();
        services.AddScoped<IContentExtractionService, ContentExtractionService>();
        services.AddScoped<IDataVerificationService, DataVerificationService>();
    })
    .Build();

host.Run();
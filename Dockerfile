# Build stage
FROM mcr.microsoft.com/dotnet/sdk:10.0-preview AS build
WORKDIR /src

# Copy project files for restore
COPY FNF.EscrowAutomation.CPL.Core/FNF.EscrowAutomation.CPL.Core.csproj FNF.EscrowAutomation.CPL.Core/
COPY FNF.EscrowAutomation.CPL.Infrastructure/FNF.EscrowAutomation.CPL.Infrastructure.csproj FNF.EscrowAutomation.CPL.Infrastructure/
COPY FNF.EscrowAutomation.CPL.Persistence/FNF.EscrowAutomation.CPL.Persistence.csproj FNF.EscrowAutomation.CPL.Persistence/
COPY FNF.EscrowAutomation.CPL.Functions/FNF.EscrowAutomation.CPL.Functions.csproj FNF.EscrowAutomation.CPL.Functions/

RUN dotnet restore FNF.EscrowAutomation.CPL.Functions/FNF.EscrowAutomation.CPL.Functions.csproj

# Copy all source and publish
COPY . .
RUN dotnet publish FNF.EscrowAutomation.CPL.Functions/FNF.EscrowAutomation.CPL.Functions.csproj \
    -c Release \
    -o /home/site/wwwroot \
    --no-restore

# Runtime stage - using dotnet-isolated base for Azure Functions v4
FROM mcr.microsoft.com/azure-functions/dotnet-isolated:4-dotnet-isolated8.0 AS runtime
ENV AzureWebJobsScriptRoot=/home/site/wwwroot \
    AzureFunctionsJobHost__Logging__Console__IsEnabled=true \
    FUNCTIONS_WORKER_RUNTIME=dotnet-isolated

# Install .NET 10 runtime into the Functions base image
COPY --from=mcr.microsoft.com/dotnet/runtime:10.0-preview /usr/share/dotnet /usr/share/dotnet

COPY --from=build /home/site/wwwroot /home/site/wwwroot

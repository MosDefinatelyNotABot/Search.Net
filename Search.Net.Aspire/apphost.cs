#:package Aspire.Hosting.AppHost@17.0.1
#:package Aspire.Hosting.Dotnet@17.0.1
#:package Aspire.Hosting.SqlServer@17.0.1
#:package CommunityToolkit.Aspire.Hosting.Ollama@17.0.0
#:package CommunityToolkit.Aspire.Hosting.SqlDatabaseProjects@17.0.0
#:project ../Search.Net.API/Search.Net.API.csproj
#:project ../Search.Net.Web/Search.Net.Web.csproj

var builder = DistributedApplication.CreateBuilder(args);

var sql = builder.AddSqlServer("sql")
    .WithImageTag("2025-latest")
    .WithBindMount("../Search.Net.Dataabse/Data", "/import", isReadOnly: true);

var database = sql.AddDatabase("SearchNetDatabase");

var databaseProject = builder.AddSqlProject("database")
    .WithDacpac("../Search.Net.Dataabse/bin/Debug/Search.Net.Database.dacpac")
    .WithReference(database);

var ollama = builder.AddOllama("ollama")
    .WithDataVolume();

var embeddingModel = ollama.AddModel("embedding", "qwen3-embedding:0.6b");

var api = builder.AddDotnetProject("api", "../Search.Net.API/Search.Net.API.csproj")
    .WithHttpHealthCheck("/health")
    .WithReference(database)
    .WithReference(embeddingModel)
    .WaitFor(databaseProject)
    .WaitFor(ollama)
    .WaitFor(embeddingModel);

builder.AddDotnetProject("web", "../Search.Net.Web/Search.Net.Web.csproj")
    .WithReference(api)
    .WaitFor(api);

builder.Build().Run();

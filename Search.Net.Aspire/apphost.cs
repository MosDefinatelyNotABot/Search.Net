#:package Aspire.Hosting.AppHost@17.0.1
#:package Aspire.Hosting.Dotnet@17.0.1
#:package Aspire.Hosting.SqlServer@17.0.1
#:package CommunityToolkit.Aspire.Hosting.SqlDatabaseProjects@17.0.0
#:project ../Search.Net.Application/Search.Net.Application.csproj

var builder = DistributedApplication.CreateBuilder(args);

var sql = builder.AddSqlServer("sql")
    .WithImageTag("2025-latest")
    .WithBindMount("../Search.Net.Dataabse/Data", "/import", isReadOnly: true);

var database = sql.AddDatabase("SearchNetDatabase");

var databaseProject = builder.AddSqlProject("database")
    .WithDacpac("../Search.Net.Dataabse/bin/Debug/Search.Net.Database.dacpac")
    .WithReference(database);

builder.AddDotnetProject("application", "../Search.Net.Application/Search.Net.Application.csproj")
    .WithHttpHealthCheck("/health")
    .WithReference(database)
    .WaitFor(databaseProject);

builder.Build().Run();

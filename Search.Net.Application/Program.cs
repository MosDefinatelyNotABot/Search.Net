using Microsoft.EntityFrameworkCore;
using Search.Net.Application.Endpoints;
using Search.Net.Models.Models;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();
builder.Services.AddHealthChecks();
builder.Services.AddDbContext<SearchNetDatabaseContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("SearchNetDatabase")));

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.MapHealthChecks("/health");
app.MapCustomerEndpoints();
app.MapOrderEndpoints();
app.MapProductEndpoints();
app.MapSaleEndpoints();

app.Run();

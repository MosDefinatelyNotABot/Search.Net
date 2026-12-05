using Microsoft.EntityFrameworkCore;
using Search.Net.API.Endpoints;
using Search.Net.API.Extensions;
using Search.Net.API.Services.Search;
using Search.Net.Models.Models;

var builder = WebApplication.CreateBuilder(args);

builder.AddTelemetry();
builder.Services.AddOpenApi();
builder.Services.AddHealthChecks();
builder.Services.AddDbContext<SearchNetDatabaseContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("SearchNetDatabase")));
builder.Services.AddScoped<CustomerSearchService>();
builder.Services.AddScoped<OrderSearchService>();
builder.Services.AddScoped<ProductSearchService>();
builder.Services.AddScoped<SaleSearchService>();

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

using Microsoft.EntityFrameworkCore;
using Search.Net.Models.Models;

namespace Search.Net.Application.Endpoints;

public static class CustomerEndpoints
{
    public static RouteGroupBuilder MapCustomerEndpoints(this IEndpointRouteBuilder routes)
    {
        var group = routes.MapGroup("/api/customers").WithTags("Customers");

        group.MapGet("/", async (SearchNetDatabaseContext db) =>
            await db.Customers.AsNoTracking().ToListAsync());

        group.MapGet("/{id:int}", async (int id, SearchNetDatabaseContext db) =>
            await db.Customers.AsNoTracking().FirstOrDefaultAsync(c => c.CustomerId == id) is { } customer
                ? Results.Ok(customer)
                : Results.NotFound());

        group.MapPost("/", async (Customer customer, SearchNetDatabaseContext db) =>
        {
            db.Customers.Add(customer);
            await db.SaveChangesAsync();
            return Results.Created($"/api/customers/{customer.CustomerId}", customer);
        });

        group.MapPut("/{id:int}", async (int id, Customer updated, SearchNetDatabaseContext db) =>
        {
            var existing = await db.Customers.FindAsync(id);
            if (existing is null)
            {
                return Results.NotFound();
            }

            existing.CustomerName = updated.CustomerName;
            existing.Gender = updated.Gender;
            existing.Age = updated.Age;
            existing.HomeAddress = updated.HomeAddress;
            existing.ZipCode = updated.ZipCode;
            existing.City = updated.City;
            existing.State = updated.State;
            existing.Country = updated.Country;

            await db.SaveChangesAsync();
            return Results.NoContent();
        });

        group.MapDelete("/{id:int}", async (int id, SearchNetDatabaseContext db) =>
        {
            var existing = await db.Customers.FindAsync(id);
            if (existing is null)
            {
                return Results.NotFound();
            }

            db.Customers.Remove(existing);
            await db.SaveChangesAsync();
            return Results.NoContent();
        });

        return group;
    }
}

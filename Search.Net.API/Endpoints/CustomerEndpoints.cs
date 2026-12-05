using Microsoft.EntityFrameworkCore;
using Search.Net.API.Services.Search;
using Search.Net.Models.Models;

namespace Search.Net.API.Endpoints;

public static class CustomerEndpoints
{
    public static RouteGroupBuilder MapCustomerEndpoints(this IEndpointRouteBuilder routes)
    {
        var group = routes.MapGroup("/api/customers").WithTags("Customers");

        group.MapGet("/", async (SearchNetDatabaseContext db) =>
            await db.Customers.AsNoTracking().ToListAsync());

        group.MapGet("/genders", async (SearchNetDatabaseContext db, CancellationToken cancellationToken) =>
            await db.Customers.AsNoTracking()
                .Select(c => c.Gender)
                .Distinct()
                .OrderBy(x => x)
                .ToListAsync(cancellationToken));

        group.MapGet("/states", async (SearchNetDatabaseContext db, CancellationToken cancellationToken) =>
            await db.Customers.AsNoTracking()
                .Select(c => c.State)
                .Distinct()
                .OrderBy(x => x)
                .ToListAsync(cancellationToken));

        group.MapGet("/countries", async (SearchNetDatabaseContext db, CancellationToken cancellationToken) =>
            await db.Customers.AsNoTracking()
                .Select(c => c.Country)
                .Distinct()
                .OrderBy(x => x)
                .ToListAsync(cancellationToken));

        group.MapGet("/search", async (
            CustomerSearchService searchService,
            CancellationToken cancellationToken,
            string? gender = null,
            int? minAge = null,
            int? maxAge = null,
            string? city = null,
            string? state = null,
            string? country = null,
            string? zipCode = null,
            int page = 1,
            int pageSize = 20,
            string? sortBy = null,
            bool isDescending = false,
            bool fullTextSearch = false,
            bool vectorSearch = false) =>
        {
            var parameters = new CustomerSearchParameters
            {
                Gender = gender,
                MinAge = minAge,
                MaxAge = maxAge,
                City = city,
                State = state,
                Country = country,
                ZipCode = zipCode,
                Page = page,
                PageSize = pageSize,
                Sort = (sortBy, isDescending),
                SearchFeatures = (fullTextSearch, vectorSearch)
            };

            return Results.Ok(await searchService.SearchAsync(parameters, cancellationToken));
        });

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

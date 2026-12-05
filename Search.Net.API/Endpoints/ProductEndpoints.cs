using Microsoft.EntityFrameworkCore;
using Search.Net.API.Services.Search;
using Search.Net.Models.Models;

namespace Search.Net.API.Endpoints;

public static class ProductEndpoints
{
    public static RouteGroupBuilder MapProductEndpoints(this IEndpointRouteBuilder routes)
    {
        var group = routes.MapGroup("/api/products").WithTags("Products");

        group.MapGet("/", async (SearchNetDatabaseContext db) =>
            await db.Products.AsNoTracking().ToListAsync());

        group.MapGet("/types", async (SearchNetDatabaseContext db, CancellationToken cancellationToken) =>
            await db.Products.AsNoTracking()
                .Select(p => p.ProductType)
                .Distinct()
                .OrderBy(x => x)
                .ToListAsync(cancellationToken));

        group.MapGet("/sizes", async (SearchNetDatabaseContext db, CancellationToken cancellationToken) =>
            await db.Products.AsNoTracking()
                .Select(p => p.Size)
                .Distinct()
                .OrderBy(x => x)
                .ToListAsync(cancellationToken));

        group.MapGet("/colours", async (SearchNetDatabaseContext db, CancellationToken cancellationToken) =>
            await db.Products.AsNoTracking()
                .Select(p => p.Colour)
                .Distinct()
                .OrderBy(x => x)
                .ToListAsync(cancellationToken));

        group.MapGet("/search", async (
            ProductSearchService searchService,
            CancellationToken cancellationToken,
            string? searchQuery = null,
            string? productType = null,
            string? size = null,
            string? colour = null,
            decimal? minPrice = null,
            decimal? maxPrice = null,
            int page = 1,
            int pageSize = 20,
            string? sortBy = null,
            bool isDescending = false,
            bool fullTextSearch = false,
            bool vectorSearch = false) =>
        {
            var parameters = new ProductSearchParamters
            {
                SearchQuery = searchQuery,
                ProductType = productType,
                Size = size,
                Colour = colour,
                MinPrice = minPrice,
                MaxPrice = maxPrice,
                Page = page,
                PageSize = pageSize,
                Sort = (sortBy, isDescending),
                SearchFeatures = (fullTextSearch, vectorSearch)
            };

            return Results.Ok(await searchService.SearchAsync(parameters, cancellationToken));
        });

        group.MapGet("/{id:int}", async (int id, SearchNetDatabaseContext db) =>
            await db.Products.AsNoTracking().FirstOrDefaultAsync(p => p.ProductId == id) is { } product
                ? Results.Ok(product)
                : Results.NotFound());

        group.MapPost("/", async (Product product, SearchNetDatabaseContext db) =>
        {
            db.Products.Add(product);
            await db.SaveChangesAsync();
            return Results.Created($"/api/products/{product.ProductId}", product);
        });

        group.MapPut("/{id:int}", async (int id, Product updated, SearchNetDatabaseContext db) =>
        {
            var existing = await db.Products.FindAsync(id);
            if (existing is null)
            {
                return Results.NotFound();
            }

            existing.ProductType = updated.ProductType;
            existing.ProductName = updated.ProductName;
            existing.Size = updated.Size;
            existing.Colour = updated.Colour;
            existing.Price = updated.Price;
            existing.Quantity = updated.Quantity;
            existing.Description = updated.Description;

            await db.SaveChangesAsync();
            return Results.NoContent();
        });

        group.MapDelete("/{id:int}", async (int id, SearchNetDatabaseContext db) =>
        {
            var existing = await db.Products.FindAsync(id);
            if (existing is null)
            {
                return Results.NotFound();
            }

            db.Products.Remove(existing);
            await db.SaveChangesAsync();
            return Results.NoContent();
        });

        return group;
    }
}

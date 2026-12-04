using Microsoft.EntityFrameworkCore;
using Search.Net.Models.Models;

namespace Search.Net.Application.Endpoints;

public static class ProductEndpoints
{
    public static RouteGroupBuilder MapProductEndpoints(this IEndpointRouteBuilder routes)
    {
        var group = routes.MapGroup("/api/products").WithTags("Products");

        group.MapGet("/", async (SearchNetDatabaseContext db) =>
            await db.Products.AsNoTracking().ToListAsync());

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

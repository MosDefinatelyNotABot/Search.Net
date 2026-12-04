using Microsoft.EntityFrameworkCore;
using Search.Net.Models.Models;

namespace Search.Net.Application.Endpoints;

public static class OrderEndpoints
{
    public static RouteGroupBuilder MapOrderEndpoints(this IEndpointRouteBuilder routes)
    {
        var group = routes.MapGroup("/api/orders").WithTags("Orders");

        group.MapGet("/", async (SearchNetDatabaseContext db) =>
            await db.Orders.AsNoTracking().ToListAsync());

        group.MapGet("/{id:int}", async (int id, SearchNetDatabaseContext db) =>
            await db.Orders.AsNoTracking().FirstOrDefaultAsync(o => o.OrderId == id) is { } order
                ? Results.Ok(order)
                : Results.NotFound());

        group.MapPost("/", async (Order order, SearchNetDatabaseContext db) =>
        {
            db.Orders.Add(order);
            await db.SaveChangesAsync();
            return Results.Created($"/api/orders/{order.OrderId}", order);
        });

        group.MapPut("/{id:int}", async (int id, Order updated, SearchNetDatabaseContext db) =>
        {
            var existing = await db.Orders.FindAsync(id);
            if (existing is null)
            {
                return Results.NotFound();
            }

            existing.CustomerId = updated.CustomerId;
            existing.Payment = updated.Payment;
            existing.OrderDate = updated.OrderDate;
            existing.DeliveryDate = updated.DeliveryDate;

            await db.SaveChangesAsync();
            return Results.NoContent();
        });

        group.MapDelete("/{id:int}", async (int id, SearchNetDatabaseContext db) =>
        {
            var existing = await db.Orders.FindAsync(id);
            if (existing is null)
            {
                return Results.NotFound();
            }

            db.Orders.Remove(existing);
            await db.SaveChangesAsync();
            return Results.NoContent();
        });

        return group;
    }
}

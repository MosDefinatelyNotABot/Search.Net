using Microsoft.EntityFrameworkCore;
using Search.Net.API.Services.Search;
using Search.Net.Models.Models;

namespace Search.Net.API.Endpoints;

public static class OrderEndpoints
{
    public static RouteGroupBuilder MapOrderEndpoints(this IEndpointRouteBuilder routes)
    {
        var group = routes.MapGroup("/api/orders").WithTags("Orders");

        group.MapGet("/", async (SearchNetDatabaseContext db) =>
            await db.Orders.AsNoTracking().ToListAsync());

        group.MapGet("/search", async (
            OrderSearchService searchService,
            CancellationToken cancellationToken,
            int? customerId = null,
            decimal? minPayment = null,
            decimal? maxPayment = null,
            DateOnly? orderDateFrom = null,
            DateOnly? orderDateTo = null,
            DateOnly? deliveryDateFrom = null,
            DateOnly? deliveryDateTo = null,
            int page = 1,
            int pageSize = 20,
            string? sortBy = null,
            bool isDescending = false,
            bool fullTextSearch = false,
            bool vectorSearch = false) =>
        {
            var parameters = new OrderSearchParameters
            {
                CustomerId = customerId,
                MinPayment = minPayment,
                MaxPayment = maxPayment,
                OrderDateFrom = orderDateFrom,
                OrderDateTo = orderDateTo,
                DeliveryDateFrom = deliveryDateFrom,
                DeliveryDateTo = deliveryDateTo,
                Page = page,
                PageSize = pageSize,
                Sort = (sortBy, isDescending),
                SearchFeatures = (fullTextSearch, vectorSearch)
            };

            return Results.Ok(await searchService.SearchAsync(parameters, cancellationToken));
        });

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

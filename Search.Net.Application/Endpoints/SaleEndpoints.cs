using Microsoft.EntityFrameworkCore;
using Search.Net.Models.Models;

namespace Search.Net.Application.Endpoints;

public static class SaleEndpoints
{
    public static RouteGroupBuilder MapSaleEndpoints(this IEndpointRouteBuilder routes)
    {
        var group = routes.MapGroup("/api/sales").WithTags("Sales");

        group.MapGet("/", async (SearchNetDatabaseContext db) =>
            await db.Sales.AsNoTracking().ToListAsync());

        group.MapGet("/order/{orderId:int}", async (int orderId, SearchNetDatabaseContext db) =>
            await db.Sales.AsNoTracking().Where(s => s.OrderId == orderId).ToListAsync());

        group.MapGet("/product/{productId:int}", async (int productId, SearchNetDatabaseContext db) =>
            await db.Sales.AsNoTracking().Where(s => s.ProductId == productId).ToListAsync());

        return group;
    }
}

using Microsoft.EntityFrameworkCore;
using Search.Net.API.Services.Search;
using Search.Net.Models.Models;

namespace Search.Net.API.Endpoints;

public static class SaleEndpoints
{
    public static RouteGroupBuilder MapSaleEndpoints(this IEndpointRouteBuilder routes)
    {
        var group = routes.MapGroup("/api/sales").WithTags("Sales");

        group.MapGet("/", async (SearchNetDatabaseContext db) =>
            await db.Sales.AsNoTracking().ToListAsync());

        group.MapGet("/search", async (
            SaleSearchService searchService,
            CancellationToken cancellationToken,
            int? orderId = null,
            int? productId = null,
            decimal? minPricePerUnit = null,
            decimal? maxPricePerUnit = null,
            int? minQuantity = null,
            int? maxQuantity = null,
            decimal? minTotalPrice = null,
            decimal? maxTotalPrice = null,
            int page = 1,
            int pageSize = 20,
            string? sortBy = null,
            bool isDescending = false,
            bool fullTextSearch = false,
            bool vectorSearch = false) =>
        {
            var parameters = new SaleSearchParameters
            {
                OrderId = orderId,
                ProductId = productId,
                MinPricePerUnit = minPricePerUnit,
                MaxPricePerUnit = maxPricePerUnit,
                MinQuantity = minQuantity,
                MaxQuantity = maxQuantity,
                MinTotalPrice = minTotalPrice,
                MaxTotalPrice = maxTotalPrice,
                Page = page,
                PageSize = pageSize,
                Sort = (sortBy, isDescending),
                SearchFeatures = (fullTextSearch, vectorSearch)
            };

            return Results.Ok(await searchService.SearchAsync(parameters, cancellationToken));
        });

        group.MapGet("/order/{orderId:int}", async (int orderId, SearchNetDatabaseContext db) =>
            await db.Sales.AsNoTracking().Where(s => s.OrderId == orderId).ToListAsync());

        group.MapGet("/product/{productId:int}", async (int productId, SearchNetDatabaseContext db) =>
            await db.Sales.AsNoTracking().Where(s => s.ProductId == productId).ToListAsync());

        return group;
    }
}

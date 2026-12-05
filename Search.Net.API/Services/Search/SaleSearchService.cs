using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using Search.Net.API.Interfaces;
using Search.Net.Models.Models;

namespace Search.Net.API.Services.Search;

public record SaleSearchParameters : ISearchParameters<Sale>
{
    public string? SearchQuery => null;
    public (bool FullTextSearch, bool VectorSearch) SearchFeatures { get; set; }
    public int? OrderId { get; set; }
    public int? ProductId { get; set; }
    public decimal? MinPricePerUnit { get; set; }
    public decimal? MaxPricePerUnit { get; set; }
    public int? MinQuantity { get; set; }
    public int? MaxQuantity { get; set; }
    public decimal? MinTotalPrice { get; set; }
    public decimal? MaxTotalPrice { get; set; }
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 20;
    public (string? SortBy, bool IsDescending) Sort { get; set; }

    public IEnumerable<Expression<Func<Sale, bool>>>? SearchCriteria =>
        new (bool Enabled, Expression<Func<Sale, bool>> Predicate)[]
        {
            (OrderId.HasValue, s => s.OrderId == OrderId!.Value),
            (ProductId.HasValue, s => s.ProductId == ProductId!.Value),
            (MinPricePerUnit.HasValue, s => s.PricePerUnit >= MinPricePerUnit!.Value),
            (MaxPricePerUnit.HasValue, s => s.PricePerUnit <= MaxPricePerUnit!.Value),
            (MinQuantity.HasValue, s => s.Quantity >= MinQuantity!.Value),
            (MaxQuantity.HasValue, s => s.Quantity <= MaxQuantity!.Value),
            (MinTotalPrice.HasValue, s => s.TotalPrice >= MinTotalPrice!.Value),
            (MaxTotalPrice.HasValue, s => s.TotalPrice <= MaxTotalPrice!.Value),
        }
        .Where(f => f.Enabled)
        .Select(f => f.Predicate);
}

public class SaleSearchService(SearchNetDatabaseContext db) : ISearch<Sale, SaleSearchParameters>
{
    public IReadOnlyDictionary<string, Func<IQueryable<Sale>, bool, IOrderedQueryable<Sale>>> SortMap { get; } =
        new Dictionary<string, Func<IQueryable<Sale>, bool, IOrderedQueryable<Sale>>>(StringComparer.OrdinalIgnoreCase)
        {
            ["orderId"] = (q, desc) => desc ? q.OrderByDescending(s => s.OrderId) : q.OrderBy(s => s.OrderId),
            ["productId"] = (q, desc) => desc ? q.OrderByDescending(s => s.ProductId) : q.OrderBy(s => s.ProductId),
            ["pricePerUnit"] = (q, desc) => desc ? q.OrderByDescending(s => s.PricePerUnit) : q.OrderBy(s => s.PricePerUnit),
            ["quantity"] = (q, desc) => desc ? q.OrderByDescending(s => s.Quantity) : q.OrderBy(s => s.Quantity),
            ["totalPrice"] = (q, desc) => desc ? q.OrderByDescending(s => s.TotalPrice) : q.OrderBy(s => s.TotalPrice),
        };

    public Func<IQueryable<Sale>, bool, IOrderedQueryable<Sale>> DefaultSort { get; } =
        (q, desc) => desc ? q.OrderByDescending(s => s.OrderId).ThenByDescending(s => s.ProductId) : q.OrderBy(s => s.OrderId).ThenBy(s => s.ProductId);

    public async Task<IPaginated<Sale>> SearchAsync(
        SaleSearchParameters parameters,
        CancellationToken cancellationToken = default) =>
            await db.Sales
                .AsNoTracking()
                .ApplyFilters(parameters.SearchCriteria)
                .ApplyOrderBy(SortMap, DefaultSort, parameters.Sort.SortBy, parameters.Sort.IsDescending)
                .ToPaginatedResultAsync(parameters.Page, parameters.PageSize, cancellationToken: cancellationToken);
}

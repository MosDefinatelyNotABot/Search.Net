using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using Search.Net.API.Interfaces;
using Search.Net.Models.Models;

namespace Search.Net.API.Services.Search;

public record ProductSearchParamters : ISearchParameters<Product>
{
    public string? SearchQuery { get; set; }
    public (bool FullTextSearch, bool VectorSearch) SearchFeatures { get; set; }
    public string? ProductType { get; set; }
    public string? Size { get; set; }
    public string? Colour { get; set; }
    public decimal? MinPrice { get; set; }
    public decimal? MaxPrice { get; set; }
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 20;
    public (string? SortBy, bool IsDescending) Sort { get; set; }

    public IEnumerable<Expression<Func<Product, bool>>>? SearchCriteria =>
        new (bool Enabled, Expression<Func<Product, bool>> Predicate)[]
        {
            (!string.IsNullOrWhiteSpace(ProductType), p => p.ProductType == ProductType!.Trim()),
            (!string.IsNullOrWhiteSpace(Size), p => p.Size == Size!.Trim()),
            (!string.IsNullOrWhiteSpace(Colour), p => p.Colour == Colour!.Trim()),
            (MinPrice.HasValue, p => p.Price >= MinPrice!.Value),
            (MaxPrice.HasValue, p => p.Price <= MaxPrice!.Value),
        }
        .Where(f => f.Enabled)
        .Select(f => f.Predicate);
}

public class ProductSearchService(SearchNetDatabaseContext db) : ISearch<Product, ProductSearchParamters>
{
    public IReadOnlyDictionary<string, Func<IQueryable<Product>, bool, IOrderedQueryable<Product>>> SortMap { get; } =
        new Dictionary<string, Func<IQueryable<Product>, bool, IOrderedQueryable<Product>>>(StringComparer.OrdinalIgnoreCase)
        {
            ["productId"] = (q, desc) => desc ? q.OrderByDescending(p => p.ProductId) : q.OrderBy(p => p.ProductId),
            ["productType"] = (q, desc) => desc ? q.OrderByDescending(p => p.ProductType) : q.OrderBy(p => p.ProductType),
            ["productName"] = (q, desc) => desc ? q.OrderByDescending(p => p.ProductName) : q.OrderBy(p => p.ProductName),
            ["size"] = (q, desc) => desc ? q.OrderByDescending(p => p.Size) : q.OrderBy(p => p.Size),
            ["colour"] = (q, desc) => desc ? q.OrderByDescending(p => p.Colour) : q.OrderBy(p => p.Colour),
            ["price"] = (q, desc) => desc ? q.OrderByDescending(p => p.Price) : q.OrderBy(p => p.Price),
            ["quantity"] = (q, desc) => desc ? q.OrderByDescending(p => p.Quantity) : q.OrderBy(p => p.Quantity),
        };

    public Func<IQueryable<Product>, bool, IOrderedQueryable<Product>> DefaultSort { get; } =
        (q, desc) => desc ? q.OrderByDescending(p => p.ProductId) : q.OrderBy(p => p.ProductId);

    public async Task<IPaginated<Product>> SearchAsync(
        ProductSearchParamters parameters,
        CancellationToken cancellationToken = default) =>
            await db.Products
                .AsNoTracking()
                .ApplyFilters(parameters.SearchCriteria)
                .ApplyOrderBy(SortMap, DefaultSort, parameters.Sort.SortBy, parameters.Sort.IsDescending)
                .ToPaginatedResultAsync(parameters.Page, parameters.PageSize, cancellationToken: cancellationToken);
}

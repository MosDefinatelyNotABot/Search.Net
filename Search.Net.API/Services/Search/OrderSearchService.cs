using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using Search.Net.API.Interfaces;
using Search.Net.Models.Models;

namespace Search.Net.API.Services.Search;

public record OrderSearchParameters : ISearchParameters<Order>
{
    public string? SearchQuery => null;
    public (bool FullTextSearch, bool VectorSearch) SearchFeatures { get; set; }
    public int? CustomerId { get; set; }
    public decimal? MinPayment { get; set; }
    public decimal? MaxPayment { get; set; }
    public DateOnly? OrderDateFrom { get; set; }
    public DateOnly? OrderDateTo { get; set; }
    public DateOnly? DeliveryDateFrom { get; set; }
    public DateOnly? DeliveryDateTo { get; set; }
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 20;
    public (string? SortBy, bool IsDescending) Sort { get; set; }

    public IEnumerable<Expression<Func<Order, bool>>>? SearchCriteria =>
        new (bool Enabled, Expression<Func<Order, bool>> Predicate)[]
        {
            (CustomerId.HasValue, o => o.CustomerId == CustomerId!.Value),
            (MinPayment.HasValue, o => o.Payment >= MinPayment!.Value),
            (MaxPayment.HasValue, o => o.Payment <= MaxPayment!.Value),
            (OrderDateFrom.HasValue, o => o.OrderDate >= OrderDateFrom!.Value),
            (OrderDateTo.HasValue, o => o.OrderDate <= OrderDateTo!.Value),
            (DeliveryDateFrom.HasValue, o => o.DeliveryDate >= DeliveryDateFrom!.Value),
            (DeliveryDateTo.HasValue, o => o.DeliveryDate <= DeliveryDateTo!.Value),
        }
        .Where(f => f.Enabled)
        .Select(f => f.Predicate);
}

public class OrderSearchService(SearchNetDatabaseContext db) : ISearch<Order, OrderSearchParameters>
{
    public IReadOnlyDictionary<string, Func<IQueryable<Order>, bool, IOrderedQueryable<Order>>> SortMap { get; } =
        new Dictionary<string, Func<IQueryable<Order>, bool, IOrderedQueryable<Order>>>(StringComparer.OrdinalIgnoreCase)
        {
            ["orderId"] = (q, desc) => desc ? q.OrderByDescending(o => o.OrderId) : q.OrderBy(o => o.OrderId),
            ["customerId"] = (q, desc) => desc ? q.OrderByDescending(o => o.CustomerId) : q.OrderBy(o => o.CustomerId),
            ["payment"] = (q, desc) => desc ? q.OrderByDescending(o => o.Payment) : q.OrderBy(o => o.Payment),
            ["orderDate"] = (q, desc) => desc ? q.OrderByDescending(o => o.OrderDate) : q.OrderBy(o => o.OrderDate),
            ["deliveryDate"] = (q, desc) => desc ? q.OrderByDescending(o => o.DeliveryDate) : q.OrderBy(o => o.DeliveryDate),
        };

    public Func<IQueryable<Order>, bool, IOrderedQueryable<Order>> DefaultSort { get; } =
        (q, desc) => desc ? q.OrderByDescending(o => o.OrderId) : q.OrderBy(o => o.OrderId);

    public async Task<IPaginated<Order>> SearchAsync(
        OrderSearchParameters parameters,
        CancellationToken cancellationToken = default) =>
            await db.Orders
                .AsNoTracking()
                .ApplyFilters(parameters.SearchCriteria)
                .ApplyOrderBy(SortMap, DefaultSort, parameters.Sort.SortBy, parameters.Sort.IsDescending)
                .ToPaginatedResultAsync(parameters.Page, parameters.PageSize, cancellationToken: cancellationToken);
}

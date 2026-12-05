using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using Search.Net.API.Interfaces;
using Search.Net.Models.Models;

namespace Search.Net.API.Services.Search;

public record CustomerSearchParameters : ISearchParameters<Customer>
{
    public string? SearchQuery => null;
    public (bool FullTextSearch, bool VectorSearch) SearchFeatures { get; set; }
    public string? Gender { get; set; }
    public int? MinAge { get; set; }
    public int? MaxAge { get; set; }
    public string? City { get; set; }
    public string? State { get; set; }
    public string? Country { get; set; }
    public string? ZipCode { get; set; }
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 20;
    public (string? SortBy, bool IsDescending) Sort { get; set; }

    public IEnumerable<Expression<Func<Customer, bool>>>? SearchCriteria =>
        new (bool Enabled, Expression<Func<Customer, bool>> Predicate)[]
        {
            (!string.IsNullOrWhiteSpace(Gender), c => c.Gender == Gender!.Trim()),
            (MinAge.HasValue, c => c.Age >= MinAge!.Value),
            (MaxAge.HasValue, c => c.Age <= MaxAge!.Value),
            (!string.IsNullOrWhiteSpace(City), c => c.City == City!.Trim()),
            (!string.IsNullOrWhiteSpace(State), c => c.State == State!.Trim()),
            (!string.IsNullOrWhiteSpace(Country), c => c.Country == Country!.Trim()),
            (!string.IsNullOrWhiteSpace(ZipCode), c => c.ZipCode == ZipCode!.Trim()),
        }
        .Where(f => f.Enabled)
        .Select(f => f.Predicate);
}

public class CustomerSearchService(SearchNetDatabaseContext db) : ISearch<Customer, CustomerSearchParameters>
{
    public IReadOnlyDictionary<string, Func<IQueryable<Customer>, bool, IOrderedQueryable<Customer>>> SortMap { get; } =
        new Dictionary<string, Func<IQueryable<Customer>, bool, IOrderedQueryable<Customer>>>(StringComparer.OrdinalIgnoreCase)
        {
            ["customerId"] = (q, desc) => desc ? q.OrderByDescending(c => c.CustomerId) : q.OrderBy(c => c.CustomerId),
            ["customerName"] = (q, desc) => desc ? q.OrderByDescending(c => c.CustomerName) : q.OrderBy(c => c.CustomerName),
            ["gender"] = (q, desc) => desc ? q.OrderByDescending(c => c.Gender) : q.OrderBy(c => c.Gender),
            ["age"] = (q, desc) => desc ? q.OrderByDescending(c => c.Age) : q.OrderBy(c => c.Age),
            ["city"] = (q, desc) => desc ? q.OrderByDescending(c => c.City) : q.OrderBy(c => c.City),
            ["state"] = (q, desc) => desc ? q.OrderByDescending(c => c.State) : q.OrderBy(c => c.State),
            ["country"] = (q, desc) => desc ? q.OrderByDescending(c => c.Country) : q.OrderBy(c => c.Country),
            ["zipCode"] = (q, desc) => desc ? q.OrderByDescending(c => c.ZipCode) : q.OrderBy(c => c.ZipCode),
        };

    public Func<IQueryable<Customer>, bool, IOrderedQueryable<Customer>> DefaultSort { get; } =
        (q, desc) => desc ? q.OrderByDescending(c => c.CustomerId) : q.OrderBy(c => c.CustomerId);

    public async Task<IPaginated<Customer>> SearchAsync(
        CustomerSearchParameters parameters,
        CancellationToken cancellationToken = default) =>
            await db.Customers
                .AsNoTracking()
                .ApplyFilters(parameters.SearchCriteria)
                .ApplyOrderBy(SortMap, DefaultSort, parameters.Sort.SortBy, parameters.Sort.IsDescending)
                .ToPaginatedResultAsync(parameters.Page, parameters.PageSize, cancellationToken: cancellationToken);
}

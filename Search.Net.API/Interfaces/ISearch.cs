using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;

namespace Search.Net.API.Interfaces;

public interface IPaginated<out T>
{
    IReadOnlyList<T> Items { get; }
    int Page { get; }
    int PageSize { get; }
    int TotalCount { get; }
    int TotalPages { get; }
    bool HasPreviousPage { get; }
    bool HasNextPage { get; }
}

public sealed record PaginatedResult<T>(
    IReadOnlyList<T> Items,
    int Page,
    int PageSize,
    int TotalCount) : IPaginated<T>
{
    public int TotalPages => PageSize > 0
        ? (int)Math.Ceiling(TotalCount / (double)PageSize)
        : 0;
    public bool HasPreviousPage => Page > 1;
    public bool HasNextPage => Page < TotalPages;
}

public interface ISearchParameters<T>
{
    IEnumerable<Expression<Func<T, bool>>>? SearchCriteria { get; }
    string? SearchQuery { get; }
    (bool FullTextSearch, bool VectorSearch) SearchFeatures { get; }
    int Page { get; }
    int PageSize { get; }
    (string? SortBy, bool IsDescending) Sort { get; }
}

public interface ISearch<T, in TParameters>
    where TParameters : ISearchParameters<T>
{
    IReadOnlyDictionary<string, Func<IQueryable<T>, bool, IOrderedQueryable<T>>> SortMap { get; }
    Func<IQueryable<T>, bool, IOrderedQueryable<T>> DefaultSort { get; }

    Task<IPaginated<T>> SearchAsync(
        TParameters parameters,
        CancellationToken cancellationToken = default);
}

public static class QueryableExtensions
{
    public static IQueryable<T> ApplyFilters<T>(
        this IQueryable<T> query,
        IEnumerable<Expression<Func<T, bool>>>? filters) =>
            filters?.Aggregate(
                query, (current, filter) => current.Where(filter)) ?? query;

    public static IQueryable<T> ApplyPagination<T>(
        this IQueryable<T> query,
        int page,
        int pageSize,
        int maxPageSize = 50)
    {
        int validPageSize = Math.Clamp(pageSize, 1, maxPageSize);

        return query
            .Skip((Math.Max(1, page) - 1) * validPageSize)
            .Take(validPageSize);
    }

    public static IOrderedQueryable<T> ApplyOrderBy<T>(
        this IQueryable<T> query,
        IReadOnlyDictionary<string, Func<IQueryable<T>, bool, IOrderedQueryable<T>>> orderMap,
        Func<IQueryable<T>, bool, IOrderedQueryable<T>> defaultOrdering,
        string? orderBy,
        bool isDescending = false)
    {
        var sort = !string.IsNullOrWhiteSpace(orderBy) && orderMap.TryGetValue(orderBy, out var mapped)
            ? mapped
            : defaultOrdering;

        return sort(query, isDescending);
    }

    public static async Task<PaginatedResult<T>> ToPaginatedResultAsync<T>(
        this IQueryable<T> query,
        int page,
        int pageSize,
        int maxPageSize = 50,
        CancellationToken cancellationToken = default)
    {
        var validPage = Math.Max(1, page);
        var validPageSize = Math.Clamp(pageSize, 1, maxPageSize);
        var totalCount = await query.CountAsync(cancellationToken);

        var items = await query
            .ApplyPagination(validPage, validPageSize, maxPageSize)
            .ToListAsync(cancellationToken);

        return new PaginatedResult<T>(items, validPage, validPageSize, totalCount);
    }
}

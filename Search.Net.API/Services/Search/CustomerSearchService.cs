using System.Linq.Expressions;
using Search.Net.API.Interfaces;
using Search.Net.Models.Models;

namespace Search.Net.API.Services.Search;

public class CustomerSearchParameters : ISearchParameters<Customer>
{
    public IEnumerable<Expression<Func<Customer, bool>>>? SearchCriteria => throw new NotImplementedException();

    public string? SearchQuery => throw new NotImplementedException();

    public int Page => throw new NotImplementedException();

    public int PageSize => throw new NotImplementedException();

    public (string? SortBy, bool IsDescending) Sort => throw new NotImplementedException();
}


public class CustomerSearchService : ISearch<Customer, CustomerSearchParameters>
{
    public IReadOnlyDictionary<string, Func<IQueryable<Customer>, bool, IOrderedQueryable<Customer>>> SortMap => throw new NotImplementedException();

    public Func<IQueryable<Customer>, bool, IOrderedQueryable<Customer>> DefaultSort => throw new NotImplementedException();

    public Task<IPaginated<Customer>> SearchAsync(CustomerSearchParameters parameters, CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException();
    }
}

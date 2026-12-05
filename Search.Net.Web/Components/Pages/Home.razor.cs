using System.Globalization;
using BlazorBlueprint.Components;
using BlazorBlueprint.Primitives;
using BlazorBlueprint.Primitives.DataGrid;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.WebUtilities;
using Search.Net.API.Interfaces;
using Search.Net.API.Services.Search;
using Search.Net.Models.Models;
using Search.Net.Web.Extensions;

namespace Search.Net.Web.Components.Pages;

public partial class Home
{
    private static readonly string[] tables = ["Customers", "Orders", "Products", "Sales"];

    [Inject]
    private IHttpClientFactory HttpClientFactory { get; set; } = default!;

    private string selectedTable = "Products";
    private string? searchQuery;
    private (bool FullTextSearch, bool VectorSearch) searchFeatures = (true, false);
    private string? errorMessage;

    private readonly CustomerSearchParameters customerFilters = new();
    private readonly OrderSearchParameters orderFilters = new();
    private readonly ProductSearchParamters productFilters = new();
    private readonly SaleSearchParameters saleFilters = new();

    private BlazorBlueprint.Components.BbDataGrid<Customer>? customerGrid;
    private BlazorBlueprint.Components.BbDataGrid<Order>? orderGrid;
    private BlazorBlueprint.Components.BbDataGrid<Product>? productGrid;
    private BlazorBlueprint.Components.BbDataGrid<Sale>? saleGrid;

    private Task HandleSearch()
    {
        errorMessage = null;
        return selectedTable switch
        {
            "Customers" when customerGrid is not null => customerGrid.RefreshDataAsync(),
            "Orders" when orderGrid is not null => orderGrid.RefreshDataAsync(),
            "Products" when productGrid is not null => productGrid.RefreshDataAsync(),
            "Sales" when saleGrid is not null => saleGrid.RefreshDataAsync(),
            _ => Task.CompletedTask,
        };
    }

    private ValueTask<DataGridResult<Customer>> LoadCustomersAsync(DataGridRequest request) =>
        FetchGridPageAsync<Customer>(
            "/api/customers/search",
            new Dictionary<string, string?>()
                .AddIfNotWhiteSpace("gender", customerFilters.Gender)
                .AddIfHasValue("minAge", customerFilters.MinAge)
                .AddIfHasValue("maxAge", customerFilters.MaxAge)
                .AddIfNotWhiteSpace("city", customerFilters.City)
                .AddIfNotWhiteSpace("state", customerFilters.State)
                .AddIfNotWhiteSpace("country", customerFilters.Country)
                .AddIfNotWhiteSpace("zipCode", customerFilters.ZipCode),
            request);

    private ValueTask<DataGridResult<Order>> LoadOrdersAsync(DataGridRequest request) =>
        FetchGridPageAsync<Order>(
            "/api/orders/search",
            new Dictionary<string, string?>()
                .AddIfHasValue("customerId", orderFilters.CustomerId)
                .AddIfHasValue("minPayment", orderFilters.MinPayment)
                .AddIfHasValue("maxPayment", orderFilters.MaxPayment)
                .AddIfHasValue("orderDateFrom", orderFilters.OrderDateFrom)
                .AddIfHasValue("orderDateTo", orderFilters.OrderDateTo)
                .AddIfHasValue("deliveryDateFrom", orderFilters.DeliveryDateFrom)
                .AddIfHasValue("deliveryDateTo", orderFilters.DeliveryDateTo),
            request);

    private ValueTask<DataGridResult<Product>> LoadProductsAsync(DataGridRequest request) =>
        FetchGridPageAsync<Product>(
            "/api/products/search",
            new Dictionary<string, string?>()
                .AddIfNotWhiteSpace("searchQuery", searchQuery)
                .AddIfNotWhiteSpace("productType", productFilters.ProductType)
                .AddIfNotWhiteSpace("size", productFilters.Size)
                .AddIfNotWhiteSpace("colour", productFilters.Colour)
                .AddIfHasValue("minPrice", productFilters.MinPrice)
                .AddIfHasValue("maxPrice", productFilters.MaxPrice),
            request);

    private ValueTask<DataGridResult<Sale>> LoadSalesAsync(DataGridRequest request) =>
        FetchGridPageAsync<Sale>(
            "/api/sales/search",
            new Dictionary<string, string?>()
                .AddIfHasValue("orderId", saleFilters.OrderId)
                .AddIfHasValue("productId", saleFilters.ProductId)
                .AddIfHasValue("minPricePerUnit", saleFilters.MinPricePerUnit)
                .AddIfHasValue("maxPricePerUnit", saleFilters.MaxPricePerUnit)
                .AddIfHasValue("minQuantity", saleFilters.MinQuantity)
                .AddIfHasValue("maxQuantity", saleFilters.MaxQuantity)
                .AddIfHasValue("minTotalPrice", saleFilters.MinTotalPrice)
                .AddIfHasValue("maxTotalPrice", saleFilters.MaxTotalPrice),
            request);

    private async ValueTask<DataGridResult<T>> FetchGridPageAsync<T>(
        string endpoint,
        Dictionary<string, string?> query,
        DataGridRequest request)
    {
        errorMessage = null;
        var pageSize = request.Count is > 0 ? request.Count.Value : 10;
        var page = (request.StartIndex / pageSize) + 1;

        query["page"] = page.ToString(CultureInfo.InvariantCulture);
        query["pageSize"] = pageSize.ToString(CultureInfo.InvariantCulture);
        query["fullTextSearch"] = searchFeatures.FullTextSearch.ToString();
        query["vectorSearch"] = searchFeatures.VectorSearch.ToString();

        var sort = request.SortDefinitions?.FirstOrDefault();
        if (sort is not null && !string.IsNullOrWhiteSpace(sort.ColumnId))
        {
            query["sortBy"] = sort.ColumnId;
            query["isDescending"] = (sort.Direction == SortDirection.Descending).ToString();
        }

        try
        {
            var client = HttpClientFactory.CreateClient("api");
            var url = QueryHelpers.AddQueryString(endpoint, query);
            var response = await client.GetFromJsonAsync<PaginatedResult<T>>(url, request.CancellationToken);

            return response is null
                ? new DataGridResult<T> { Items = [], TotalItemCount = 0 }
                : new DataGridResult<T>
                {
                    Items = response.Items as ICollection<T> ?? [.. response.Items],
                    TotalItemCount = response.TotalCount,
                };
        }
        catch (OperationCanceledException)
        {
            return new DataGridResult<T> { Items = [], TotalItemCount = 0 };
        }
        catch (Exception ex)
        {
            errorMessage = $"Failed to load {selectedTable.ToLowerInvariant()}: {ex.Message}";
            await InvokeAsync(StateHasChanged);
            return new DataGridResult<T> { Items = [], TotalItemCount = 0 };
        }
    }
}

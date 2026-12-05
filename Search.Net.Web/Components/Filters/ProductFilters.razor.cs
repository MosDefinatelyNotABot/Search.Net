using System.Globalization;
using System.Net.Http.Json;
using BlazorBlueprint.Primitives;
using Microsoft.AspNetCore.Components;
using Search.Net.API.Services.Search;

namespace Search.Net.Web.Components.Filters;

public partial class ProductFilters
{
    [Inject]
    private IHttpClientFactory HttpClientFactory { get; set; } = default!;

    [Parameter, EditorRequired]
    public ProductSearchParamters Filters { get; set; } = new();

    [Parameter]
    public EventCallback OnApply { get; set; }

    [Parameter]
    public EventCallback OnClear { get; set; }

    private SelectOption<string>[] productTypeOptions = [];
    private SelectOption<string>[] sizeOptions = [];
    private SelectOption<string>[] colourOptions = [];

    private string? MinPriceText
    {
        get => Filters.MinPrice?.ToString(CultureInfo.InvariantCulture);
        set => Filters.MinPrice = decimal.TryParse(value, NumberStyles.Number, CultureInfo.InvariantCulture, out var parsed) ? parsed : null;
    }

    private string? MaxPriceText
    {
        get => Filters.MaxPrice?.ToString(CultureInfo.InvariantCulture);
        set => Filters.MaxPrice = decimal.TryParse(value, NumberStyles.Number, CultureInfo.InvariantCulture, out var parsed) ? parsed : null;
    }

    protected override async Task OnInitializedAsync()
    {
        var client = HttpClientFactory.CreateClient("api");
        var typesTask = FetchOptionsAsync(client, "/api/products/types");
        var sizesTask = FetchOptionsAsync(client, "/api/products/sizes");
        var coloursTask = FetchOptionsAsync(client, "/api/products/colours");

        await Task.WhenAll(typesTask, sizesTask, coloursTask);

        productTypeOptions = await typesTask;
        sizeOptions = await sizesTask;
        colourOptions = await coloursTask;
    }

    private static async Task<SelectOption<string>[]> FetchOptionsAsync(HttpClient client, string endpoint)
    {
        try
        {
            var values = await client.GetFromJsonAsync<List<string>>(endpoint) ?? [];
            return [.. values.Select(SelectOption.FromValue)];
        }
        catch
        {
            return [];
        }
    }

    private Task HandleApply() => OnApply.InvokeAsync();

    private async Task HandleClear()
    {
        Filters.ProductType = null;
        Filters.Size = null;
        Filters.Colour = null;
        Filters.MinPrice = null;
        Filters.MaxPrice = null;
        await OnClear.InvokeAsync();
    }
}

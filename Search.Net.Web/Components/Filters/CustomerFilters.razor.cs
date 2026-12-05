using System.Globalization;
using System.Net.Http.Json;
using BlazorBlueprint.Primitives;
using Microsoft.AspNetCore.Components;
using Search.Net.API.Services.Search;

namespace Search.Net.Web.Components.Filters;

public partial class CustomerFilters
{
    [Inject]
    private IHttpClientFactory HttpClientFactory { get; set; } = default!;

    [Parameter, EditorRequired]
    public CustomerSearchParameters Filters { get; set; } = new();

    [Parameter]
    public EventCallback OnApply { get; set; }

    [Parameter]
    public EventCallback OnClear { get; set; }

    private SelectOption<string>[] genderOptions = [];
    private SelectOption<string>[] stateOptions = [];
    private SelectOption<string>[] countryOptions = [];

    private string? MinAgeText
    {
        get => Filters.MinAge?.ToString(CultureInfo.InvariantCulture);
        set => Filters.MinAge = int.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out var parsed) ? parsed : null;
    }

    private string? MaxAgeText
    {
        get => Filters.MaxAge?.ToString(CultureInfo.InvariantCulture);
        set => Filters.MaxAge = int.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out var parsed) ? parsed : null;
    }

    protected override async Task OnInitializedAsync()
    {
        var client = HttpClientFactory.CreateClient("api");
        var gendersTask = FetchOptionsAsync(client, "/api/customers/genders");
        var statesTask = FetchOptionsAsync(client, "/api/customers/states");
        var countriesTask = FetchOptionsAsync(client, "/api/customers/countries");

        await Task.WhenAll(gendersTask, statesTask, countriesTask);

        genderOptions = await gendersTask;
        stateOptions = await statesTask;
        countryOptions = await countriesTask;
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
        Filters.Gender = null;
        Filters.MinAge = null;
        Filters.MaxAge = null;
        Filters.City = null;
        Filters.State = null;
        Filters.Country = null;
        Filters.ZipCode = null;
        await OnClear.InvokeAsync();
    }
}

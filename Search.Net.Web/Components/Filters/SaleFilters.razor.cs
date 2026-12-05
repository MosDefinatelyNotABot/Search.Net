using System.Globalization;
using Microsoft.AspNetCore.Components;
using Search.Net.API.Services.Search;

namespace Search.Net.Web.Components.Filters;

public partial class SaleFilters
{
    [Parameter, EditorRequired]
    public SaleSearchParameters Filters { get; set; } = new();

    [Parameter]
    public EventCallback OnApply { get; set; }

    [Parameter]
    public EventCallback OnClear { get; set; }

    private string? OrderIdText
    {
        get => Filters.OrderId?.ToString(CultureInfo.InvariantCulture);
        set => Filters.OrderId = int.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out var parsed) ? parsed : null;
    }

    private string? ProductIdText
    {
        get => Filters.ProductId?.ToString(CultureInfo.InvariantCulture);
        set => Filters.ProductId = int.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out var parsed) ? parsed : null;
    }

    private string? MinPricePerUnitText
    {
        get => Filters.MinPricePerUnit?.ToString(CultureInfo.InvariantCulture);
        set => Filters.MinPricePerUnit = decimal.TryParse(value, NumberStyles.Number, CultureInfo.InvariantCulture, out var parsed) ? parsed : null;
    }

    private string? MaxPricePerUnitText
    {
        get => Filters.MaxPricePerUnit?.ToString(CultureInfo.InvariantCulture);
        set => Filters.MaxPricePerUnit = decimal.TryParse(value, NumberStyles.Number, CultureInfo.InvariantCulture, out var parsed) ? parsed : null;
    }

    private string? MinQuantityText
    {
        get => Filters.MinQuantity?.ToString(CultureInfo.InvariantCulture);
        set => Filters.MinQuantity = int.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out var parsed) ? parsed : null;
    }

    private string? MaxQuantityText
    {
        get => Filters.MaxQuantity?.ToString(CultureInfo.InvariantCulture);
        set => Filters.MaxQuantity = int.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out var parsed) ? parsed : null;
    }

    private string? MinTotalPriceText
    {
        get => Filters.MinTotalPrice?.ToString(CultureInfo.InvariantCulture);
        set => Filters.MinTotalPrice = decimal.TryParse(value, NumberStyles.Number, CultureInfo.InvariantCulture, out var parsed) ? parsed : null;
    }

    private string? MaxTotalPriceText
    {
        get => Filters.MaxTotalPrice?.ToString(CultureInfo.InvariantCulture);
        set => Filters.MaxTotalPrice = decimal.TryParse(value, NumberStyles.Number, CultureInfo.InvariantCulture, out var parsed) ? parsed : null;
    }

    private Task HandleApply() => OnApply.InvokeAsync();

    private async Task HandleClear()
    {
        Filters.OrderId = null;
        Filters.ProductId = null;
        Filters.MinPricePerUnit = null;
        Filters.MaxPricePerUnit = null;
        Filters.MinQuantity = null;
        Filters.MaxQuantity = null;
        Filters.MinTotalPrice = null;
        Filters.MaxTotalPrice = null;
        await OnClear.InvokeAsync();
    }
}

using System.Globalization;
using Microsoft.AspNetCore.Components;
using Search.Net.API.Services.Search;

namespace Search.Net.Web.Components.Filters;

public partial class OrderFilters
{
    [Parameter, EditorRequired]
    public OrderSearchParameters Filters { get; set; } = new();

    [Parameter]
    public EventCallback OnApply { get; set; }

    [Parameter]
    public EventCallback OnClear { get; set; }

    private string? CustomerIdText
    {
        get => Filters.CustomerId?.ToString(CultureInfo.InvariantCulture);
        set => Filters.CustomerId = int.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out var parsed) ? parsed : null;
    }

    private string? MinPaymentText
    {
        get => Filters.MinPayment?.ToString(CultureInfo.InvariantCulture);
        set => Filters.MinPayment = decimal.TryParse(value, NumberStyles.Number, CultureInfo.InvariantCulture, out var parsed) ? parsed : null;
    }

    private string? MaxPaymentText
    {
        get => Filters.MaxPayment?.ToString(CultureInfo.InvariantCulture);
        set => Filters.MaxPayment = decimal.TryParse(value, NumberStyles.Number, CultureInfo.InvariantCulture, out var parsed) ? parsed : null;
    }

    private DateTime? OrderDateFrom
    {
        get => Filters.OrderDateFrom?.ToDateTime(TimeOnly.MinValue);
        set => Filters.OrderDateFrom = value.HasValue ? DateOnly.FromDateTime(value.Value) : null;
    }

    private DateTime? OrderDateTo
    {
        get => Filters.OrderDateTo?.ToDateTime(TimeOnly.MinValue);
        set => Filters.OrderDateTo = value.HasValue ? DateOnly.FromDateTime(value.Value) : null;
    }

    private DateTime? DeliveryDateFrom
    {
        get => Filters.DeliveryDateFrom?.ToDateTime(TimeOnly.MinValue);
        set => Filters.DeliveryDateFrom = value.HasValue ? DateOnly.FromDateTime(value.Value) : null;
    }

    private DateTime? DeliveryDateTo
    {
        get => Filters.DeliveryDateTo?.ToDateTime(TimeOnly.MinValue);
        set => Filters.DeliveryDateTo = value.HasValue ? DateOnly.FromDateTime(value.Value) : null;
    }

    private Task HandleApply() => OnApply.InvokeAsync();

    private async Task HandleClear()
    {
        Filters.CustomerId = null;
        Filters.MinPayment = null;
        Filters.MaxPayment = null;
        Filters.OrderDateFrom = null;
        Filters.OrderDateTo = null;
        Filters.DeliveryDateFrom = null;
        Filters.DeliveryDateTo = null;
        await OnClear.InvokeAsync();
    }
}

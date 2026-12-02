using Microsoft.AspNetCore.Components;
using Dottor.Blazor11.Web.Models;

namespace Dottor.Blazor11.Web.Components.Pages.Demos;

public partial class OtherFeatures
{
    private readonly NewOrderModel _sample = new();
    private BrowserOptions? _browserOptions;

    [CascadingParameter]
    public HttpContext? HttpContext { get; set; }

    protected override void OnInitialized()
    {
        if (HttpContext is not null)
        {
            _browserOptions = BrowserOptions.GetBrowserOptions(HttpContext);
        }
    }
}

using Microsoft.AspNetCore.Components;

namespace Dottor.Blazor11.Web.Client.Shared;

public partial class ObserveBox
{
    [Parameter] public RenderFragment? ChildContent { get; set; }
}

using Microsoft.AspNetCore.Components;
using MudBlazor;
using UI.Application.Services;
using UI.Domain.Models;

namespace UI.Components.Pages;

public partial class Home : ComponentBase, IDisposable
{
    [Inject] ILogger<Home> Logger { get; set; } = null!;
    [Inject] NavigationManager NavigationManager { get; set; } = null!;
    [Inject] CredentialGroupStateService GroupState { get; set; } = null!;
    
    private bool _groupGrouping = true;
    private bool _groupExpanded = true;

    private readonly Func<CredentialViewModel, object> _groupByGroup = x => x.Environment;

    private IReadOnlyList<CredentialViewModel> Credentials =>
        GroupState.Groups
            .SelectMany(g => g.Credentials.Select(c =>
            {
                c.Environment = g.Environment;
                return c;
            }))
            .ToList();

    protected override void OnInitialized()
    {
        GroupState.OnChange += StateHasChanged;
    }

    public void Dispose()
    {
        GroupState.OnChange -= StateHasChanged;
    }

    private void OnRowClick(DataGridRowClickEventArgs<CredentialViewModel> args)
    {
        if (args.Item.Id != Guid.Empty)
            NavigationManager.NavigateTo($"credentials/{args.Item.Id}");
    }
}

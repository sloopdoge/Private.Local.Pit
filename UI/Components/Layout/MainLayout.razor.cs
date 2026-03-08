using Microsoft.AspNetCore.Components;
using MudBlazor;
using UI.Application.Interfaces;
using UI.Application.Services;

namespace UI.Components.Layout;

public partial class MainLayout : LayoutComponentBase, IDisposable
{
    [Inject] private ILogger<MainLayout> Logger { get; set; }
    [Inject] private CredentialGroupStateService CredentialGroupStateService { get; set; }
    [Inject] private ICredentialGroupApiClient CredentialGroupApiClient { get; set; }
    [Inject] private ISnackbar Snackbar { get; set; }
    
    private bool _sideBarOpened = false;

    protected override async Task OnInitializedAsync()
    {
        CredentialGroupStateService.OnChange += StateHasChanged;
        CredentialGroupStateService.OnRefresh += OnRefresh;

        await InitData();
    }

    private void OnRefresh() => _ = InitData();

    private async Task InitData()
    {
        try
        {
            var groups = await CredentialGroupApiClient.GetAllAsync(includeCredentials: true);

            if (groups is not null)
                CredentialGroupStateService.Set(groups);
        }
        catch (Exception e)
        {
            Logger.LogError(e, e.Message);
            Snackbar.Add("Something went wrong", Severity.Error);
        }
    }

    private void OnSideBarToggle(bool value)
    {
        _sideBarOpened = value;
        StateHasChanged();
    }

    public void Dispose()
    {
        CredentialGroupStateService.OnChange -= StateHasChanged;
        CredentialGroupStateService.OnRefresh -= OnRefresh;
    }
}
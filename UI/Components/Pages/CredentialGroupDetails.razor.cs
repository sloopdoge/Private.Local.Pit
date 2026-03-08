using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;
using MudBlazor;
using UI.Application.Interfaces;
using UI.Application.Services;
using UI.Components.Shared.Dialogs;
using UI.Domain.Models;

namespace UI.Components.Pages;

public partial class CredentialGroupDetails : ComponentBase
{
    [Inject] private ILogger<CredentialDetails> Logger { get; set; } = null!;
    [Inject] private ICredentialGroupApiClient CredentialGroupApiClient { get; set; } = null!;
    [Inject] private CredentialGroupStateService GroupState { get; set; } = null!;
    [Inject] private IJSRuntime JS { get; set; } = null!;
    [Inject] private ISnackbar Snackbar { get; set; } = null!;
    [Inject] private NavigationManager NavigationManager { get; set; } = null!;
    [Inject] private IDialogService DialogService { get; set; } = null!;

    [Parameter] public Guid Id { get; set; }

    private CredentialGroupViewModel? _group;

    protected override async Task OnParametersSetAsync()
        => await LoadGroup();

    private async Task LoadGroup()
    {
        if (Id == Guid.Empty)
            return;

        try
        {
            var group = await CredentialGroupApiClient.GetByIdAsync(Id);
            if (group is not null)
            {
                _group = group;
            }
            else
            {
                Snackbar.Add("Credential group not found", Severity.Error);
                NavigationManager.NavigateTo("/");
            }
        }
        catch (Exception e)
        {
            Logger.LogError(e, e.Message);
            Snackbar.Add("Something went wrong", Severity.Error);
        }
    }

    private async Task Copy(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            return;

        await JS.InvokeVoidAsync("navigator.clipboard.writeText", value);
        Snackbar.Add("Copied to clipboard", Severity.Success);
    }

    private async Task OpenEnvironmentPage()
    {
        if (!string.IsNullOrWhiteSpace(_group?.EnvironmentUrl))
            await JS.InvokeVoidAsync("open", _group.EnvironmentUrl, "_blank");
    }

    private void EditGroup()
    {
        if (_group is not null)
            NavigationManager.NavigateTo($"credentials/groups/{_group.Id}/edit");
    }

    private async Task DeleteGroup()
    {
        if (_group is not null)
        {
            try
            {
                var options = new DialogOptions
                {
                    CloseButton = true,
                    MaxWidth = MaxWidth.Medium,
                    FullWidth = true
                };

                var dialog = await DialogService.ShowAsync<ConfirmationDialog>("Are you sure?", options);
                var result = await dialog.Result;

                if (result is { Canceled: false })
                {
                    var deleteResult = await CredentialGroupApiClient.DeleteAsync(_group.Id);

                    if (deleteResult)
                    {
                        Snackbar.Add("Credential group deleted", Severity.Success);
                        GroupState.NeedRefreshData();
                    }
                    else
                    {
                        Logger.LogError("Credential group not deleted");
                        Snackbar.Add("Credential group not deleted", Severity.Error);
                    }
                }
            }
            catch (Exception e)
            {
                Logger.LogError(e, e.Message);
                Snackbar.Add("Something went wrong", Severity.Error);
            }
        }
    }
    
    private void OnRowClick(DataGridRowClickEventArgs<CredentialViewModel> args)
    {
        if (args.Item.Id != Guid.Empty)
            NavigationManager.NavigateTo($"credentials/{args.Item.Id}");
    }
}
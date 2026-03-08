using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using MudBlazor;
using UI.Application.Interfaces;
using UI.Application.Services;
using UI.Components.Shared.Dialogs;
using UI.Domain.Models;

namespace UI.Components.Shared;

public partial class NavMenu : ComponentBase, IDisposable
{
    [Inject] private IDialogService DialogService { get; set; } = null!;
    [Inject] private ICredentialApiClient CredentialApiClient { get; set; } = null!;
    [Inject] private ICredentialGroupApiClient CredentialGroupApiClient { get; set; } = null!;
    [Inject] private CredentialGroupStateService GroupState { get; set; } = null!;
    [Inject] private ISnackbar Snackbar { get; set; } = null!;
    [Inject] private ILogger<NavMenu> Logger { get; set; } = null!;
    [Inject] private NavigationManager NavigationManager { get; set; } = null!;

    protected override void OnInitialized()
    {
        GroupState.OnChange += StateHasChanged;
    }

    public void Dispose()
    {
        GroupState.OnChange -= StateHasChanged;
    }
    
    private async Task AddGroup()
    {
        try
        {
            var options = new DialogOptions
            {
                CloseButton = true,
                MaxWidth = MaxWidth.Medium,
                FullWidth = true
            };

            var dialog = await DialogService.ShowAsync<AddCredentialGroupDialog>("Add Group", options);
            var result = await dialog.Result;

            if (result is { Canceled: false, Data: not null })
            {
                var credentialGroup = (CredentialGroupViewModel)result.Data;
                var createResult = await CredentialGroupApiClient.CreateAsync(credentialGroup);

                if (createResult is not null)
                {
                    Logger.LogInformation("Credential group added: {Env}", credentialGroup.Environment);
                    Snackbar.Add("Credential group added", Severity.Success);
                    GroupState.AddGroup(credentialGroup);
                }
                else
                {
                    Logger.LogError("Credential group not created: {Env}", credentialGroup.Environment);
                    Snackbar.Add("Credential group not added", Severity.Success);
                }
            }
        }
        catch (Exception e)
        {
            Logger.LogError(e, e.Message);
            Snackbar.Add("Something went wrong", Severity.Error);
        }
    }
    
    private void OpenGroupDetails(Guid groupId)
    {
        if (groupId != Guid.Empty)
            NavigationManager.NavigateTo($"credentials/groups/{groupId.ToString()}");
    }
    
    private void EditGroup(Guid groupId)
    {
        if (groupId != Guid.Empty)
            NavigationManager.NavigateTo($"credentials/groups/{groupId.ToString()}/edit");
    }
    
    private async Task DeleteGroup(Guid groupId)
    {
        if (groupId == Guid.Empty)
            return;
        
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
                var deleteResult = await CredentialGroupApiClient.DeleteAsync(groupId);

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
    
    private async Task AddCredential(Guid groupId)
    {
        try
        {
            var parameters = new DialogParameters
            {
                ["DefaultGroupId"] = groupId
            };

            var options = new DialogOptions
            {
                CloseButton = true,
                MaxWidth = MaxWidth.Medium,
                FullWidth = true
            };

            var dialog = await DialogService.ShowAsync<AddCredentialDialog>(
                "Add credential",
                parameters,
                options);

            var result = await dialog.Result;

            if (result is { Canceled: false, Data: CredentialViewModel model })
            {
                var createResult = await CredentialApiClient.CreateAsync(model);

                if (createResult is not null)
                {
                    Snackbar.Add("Credential added", Severity.Success);
                    GroupState.NeedRefreshData();
                }
                else
                {
                    Snackbar.Add("Credential not added", Severity.Error);
                }
            }
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Failed to add credential");
            Snackbar.Add("Failed to add credential", Severity.Error);
        }
    }
}

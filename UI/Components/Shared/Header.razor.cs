using Microsoft.AspNetCore.Components;
using MudBlazor;
using UI.Application.Interfaces;
using UI.Application.Services;
using UI.Components.Shared.Dialogs;
using UI.Domain.Models;

namespace UI.Components.Shared;

public partial class Header : ComponentBase
{
    [Inject] private ILogger<Header> Logger { get; set; }
    [Inject] private NavigationManager NavigationManager { get; set; }
    [Inject] private IDialogService DialogService {get; set; }
    [Inject] private ICredentialApiClient CredentialApiClient { get; set; }
    [Inject] private ICredentialGroupApiClient CredentialGroupApiClient { get; set; }
    [Inject] private ISnackbar Snackbar { get; set; }
    [Inject] private CredentialGroupStateService GroupState { get; set; }
    
    [Parameter] public EventCallback<bool> OnSideBarToggle { get; set; }

    private bool _sideBarOpened = false;
    
    private void ToggleSidebar()
    {
        _sideBarOpened = !_sideBarOpened;
        OnSideBarToggle.InvokeAsync(_sideBarOpened);
        StateHasChanged();
    }
    
    private async Task AddCredential()
    {
        try
        {
            var options = new DialogOptions
            {
                CloseButton = true,
                MaxWidth = MaxWidth.Medium,
                FullWidth = true
            };

            var dialog = await DialogService.ShowAsync<AddCredentialDialog>("Add credential", options);
            var result = await dialog.Result;

            if (result is { Canceled: false, Data: not null })
            {
                var credential = (CredentialViewModel)result.Data;
                var createResult = await CredentialApiClient.CreateAsync(credential);

                if (createResult is not null)
                {
                    Logger.LogInformation("Credential added: {Env}", credential.Title);
                    Snackbar.Add("Credential added", Severity.Success);
                    GroupState.AddCredential(credential);
                    NavigationManager.NavigateTo($"credentials/{credential.Id}");
                }
                else
                {
                    Logger.LogError("Credential not created: {Env}", credential.Title);
                }
            }
        }
        catch (Exception e)
        {
            Logger.LogError(e, e.Message);
            Snackbar.Add("Something went wrong", Severity.Error);
        }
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
                    Logger.LogInformation("Credential Group added: {Env}", credentialGroup.Environment);
                    Snackbar.Add("Credential Group added", Severity.Success);
                    GroupState.AddGroup(credentialGroup);
                }
                else
                {
                    Logger.LogError("Credential Group not created: {Env}", credentialGroup.Environment);
                }
            }
        }
        catch (Exception e)
        {
            Logger.LogError(e, e.Message);
            Snackbar.Add("Something went wrong", Severity.Error);
        }
    }

    private void GoToMainPage()
    {
        NavigationManager.NavigateTo("/");
    }
}
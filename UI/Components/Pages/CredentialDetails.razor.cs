using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;
using MudBlazor;
using UI.Application.ApiClients;
using UI.Application.Interfaces;
using UI.Application.Services;
using UI.Components.Shared.Dialogs;
using UI.Domain.Models;

namespace UI.Components.Pages;

public partial class CredentialDetails : ComponentBase
{
    [Inject] private ILogger<CredentialDetails> Logger { get; set; } = null!;
    [Inject] private ICredentialApiClient CredentialApiClient { get; set; } = null!;
    [Inject] private CredentialGroupStateService GroupState { get; set; } = null!;
    [Inject] private IJSRuntime JS { get; set; } = null!;
    [Inject] private ISnackbar Snackbar { get; set; } = null!;
    [Inject] private NavigationManager NavigationManager { get; set; } = null!;
    [Inject] private IDialogService DialogService { get; set; } = null!;

    [Parameter] public Guid Id { get; set; }

    private CredentialViewModel? _credential;

    private CredentialGroupViewModel? Group =>
        _credential is null
            ? null
            : GroupState.Groups.FirstOrDefault(g => g.Id == _credential.GroupId);

    protected override async Task OnParametersSetAsync()
        => await LoadCredential();

    private async Task LoadCredential()
    {
        if (Id == Guid.Empty)
            return;

        try
        {
            var credential = await CredentialApiClient.GetByIdAsync(Id);
            if (credential is not null)
            {
                _credential = credential;
            }
            else
            {
                Snackbar.Add("Credential not found", Severity.Error);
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
        if (!string.IsNullOrWhiteSpace(Group?.EnvironmentUrl))
            await JS.InvokeVoidAsync("open", Group.EnvironmentUrl, "_blank");
    }

    private void EditCredential()
    {
        if (_credential is not null)
            NavigationManager.NavigateTo($"credentials/{_credential.Id}/edit");
    }

    private async Task DeleteCredential()
    {
        if (_credential is not null)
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
                    var deleteResult = await CredentialApiClient.DeleteAsync(_credential.Id);

                    if (deleteResult)
                    {
                        Snackbar.Add("Credential deleted", Severity.Success);
                        GroupState.RemoveCredential(_credential.Id);
                    }
                    else
                    {
                        Logger.LogError("Credential not deleted");
                        Snackbar.Add("Credential not deleted", Severity.Error);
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
}

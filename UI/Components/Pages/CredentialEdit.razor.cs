using Microsoft.AspNetCore.Components;
using MudBlazor;
using UI.Application.Interfaces;
using UI.Application.Services;
using UI.Domain.Models;

namespace UI.Components.Pages;

public partial class CredentialEdit : ComponentBase
{
    [Parameter] public Guid Id { get; set; }

    [Inject] private ICredentialApiClient CredentialApiClient { get; set; } = null!;
    [Inject] private CredentialGroupStateService GroupState { get; set; } = null!;
    [Inject] private NavigationManager NavigationManager { get; set; } = null!;
    [Inject] private ILogger<CredentialEdit> Logger { get; set; } = null!;
    [Inject] private ISnackbar Snackbar { get; set; } = null!;

    private CredentialViewModel? _credential;
    private MudForm _form = null!;
    private bool _isValid;
    private bool _loading = true;

    private IReadOnlyList<CredentialGroupViewModel> Groups =>
        GroupState.Groups;

    private CredentialGroupViewModel? _selectedGroup =>
        Groups.FirstOrDefault(g => g.Id == _credential?.GroupId);

    protected override async Task OnParametersSetAsync()
    {
        try
        {
            _loading = true;

            var credential = await CredentialApiClient.GetByIdAsync(Id);
            if (credential is null)
            {
                Snackbar.Add("Credential not found", Severity.Error);
                NavigationManager.NavigateTo("/");
                return;
            }

            _credential = credential;
        }
        catch (Exception e)
        {
            Logger.LogError(e, e.Message);
            Snackbar.Add("Something went wrong", Severity.Error);
        }
        finally
        {
            _loading = false;
        }
    }

    private async Task Save()
    {
        await _form.Validate();
        if (!_form.IsValid || _credential is null)
            return;

        try
        {
            var updateResult = await CredentialApiClient.UpdateAsync(_credential);

            if (updateResult)
            {
                GroupState.NeedRefreshData();
                Snackbar.Add("Credential updated", Severity.Success);

                NavigationManager.NavigateTo($"/credentials/{_credential.Id}");
            }
            else
            {
                Snackbar.Add("Credential not updated", Severity.Error);
            }
        }
        catch (Exception e)
        {
            Logger.LogError(e, e.Message);
            Snackbar.Add("Something went wrong", Severity.Error);
        }
    }

    private void Cancel()
        => NavigationManager.NavigateTo($"/credentials/{Id}");
}

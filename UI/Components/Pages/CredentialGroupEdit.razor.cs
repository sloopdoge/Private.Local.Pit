using Microsoft.AspNetCore.Components;
using MudBlazor;
using UI.Application.Interfaces;
using UI.Application.Services;
using UI.Domain.Models;

namespace UI.Components.Pages;

public partial class CredentialGroupEdit : ComponentBase
{
    [Parameter] public Guid Id { get; set; }

    [Inject] private ICredentialGroupApiClient CredentialGroupApiClient { get; set; } = null!;
    [Inject] private CredentialGroupStateService GroupState { get; set; } = null!;
    [Inject] private NavigationManager NavigationManager { get; set; } = null!;
    [Inject] private ILogger<CredentialEdit> Logger { get; set; } = null!;
    [Inject] private ISnackbar Snackbar { get; set; } = null!;

    private CredentialGroupViewModel? _group;
    private MudForm _form = null!;
    private bool _isValid;
    private bool _loading = true;

    protected override async Task OnParametersSetAsync()
    {
        try
        {
            _loading = true;

            var group = await CredentialGroupApiClient.GetByIdAsync(Id);
            if (group is null)
            {
                Snackbar.Add("Credential not found", Severity.Error);
                NavigationManager.NavigateTo("/");
                return;
            }

            _group = group;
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
    
    private string? ValidateUrl(string? url)
    {
        if (string.IsNullOrWhiteSpace(url))
            return null;

        if (!Uri.TryCreate(url, UriKind.Absolute, out var uri))
            return "Invalid URL format";

        if (uri.Scheme != Uri.UriSchemeHttp &&
            uri.Scheme != Uri.UriSchemeHttps)
            return "Only http/https URLs are allowed";

        return null;
    }

    private async Task Save()
    {
        await _form.Validate();
        if (!_form.IsValid || _group is null)
            return;

        try
        {
            var updateResult = await CredentialGroupApiClient.UpdateAsync(_group);

            if (updateResult)
            {
                GroupState.NeedRefreshData();
                Snackbar.Add("Credential group updated", Severity.Success);
                GroupState.NeedRefreshData();
                NavigationManager.NavigateTo($"/credentials/groups/{_group.Id}");
            }
            else
            {
                Snackbar.Add("Credential group not updated", Severity.Error);
            }
        }
        catch (Exception e)
        {
            Logger.LogError(e, e.Message);
            Snackbar.Add("Something went wrong", Severity.Error);
        }
    }

    private void Cancel()
        => NavigationManager.NavigateTo($"/credentials/groups/{Id}");
}
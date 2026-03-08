using Microsoft.AspNetCore.Components;
using MudBlazor;
using UI.Domain.Models;

namespace UI.Components.Shared.Dialogs;

public partial class AddCredentialGroupDialog : ComponentBase
{
    [CascadingParameter] private IMudDialogInstance MudDialog { get; set; } = null!;

    private MudForm _form = null!;
    private bool _isValid;

    private string _environment = string.Empty;
    private string? _environmentUrl;

    private string? ValidateUrl(string? url)
    {
        if (string.IsNullOrWhiteSpace(url))
            return null; // URL optional

        if (!Uri.TryCreate(url, UriKind.Absolute, out var uri))
            return "Invalid URL format";

        if (uri.Scheme != Uri.UriSchemeHttp &&
            uri.Scheme != Uri.UriSchemeHttps)
            return "Only http/https URLs are allowed";

        return null;
    }

    private async Task Submit()
    {
        await _form.Validate();
        if (!_form.IsValid)
            return;

        var model = new CredentialGroupViewModel
        {
            Id = Guid.NewGuid(),
            Environment = _environment,
            EnvironmentUrl = _environmentUrl
        };

        MudDialog.Close(DialogResult.Ok(model));
    }

    private void Cancel()
        => MudDialog.Cancel();
}
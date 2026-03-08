using Microsoft.AspNetCore.Components;
using MudBlazor;
using UI.Application.Services;
using UI.Domain.Models;

namespace UI.Components.Shared.Dialogs;

public partial class AddCredentialDialog : ComponentBase
{
    [CascadingParameter] private IMudDialogInstance MudDialog { get; set; } = null!;
    [Parameter] public Guid? DefaultGroupId { get; set; }
    
    [Inject] private CredentialGroupStateService GroupState { get; set; } = null!;

    private MudForm _form = null!;
    private bool _isValid;

    private Guid _groupId;
    private string _title = string.Empty;
    private string _login = string.Empty;
    private string _password = string.Empty;

    private IReadOnlyList<CredentialGroupViewModel> Groups =>
        GroupState.Groups;

    protected override void OnInitialized()
    {
        if (DefaultGroupId.HasValue)
            _groupId = DefaultGroupId.Value;
    }
    
    private async Task Submit()
    {
        await _form.Validate();
        if (!_form.IsValid)
            return;

        var model = new CredentialViewModel
        {
            Id = Guid.NewGuid(),
            GroupId = _groupId,
            Title = _title,
            Login = _login,
            Password = _password
        };

        MudDialog.Close(DialogResult.Ok(model));
    }

    private void Cancel()
        => MudDialog.Cancel();
}
using UI.Domain.Models;

namespace UI.Application.Services;

public class CredentialGroupStateService
{
    public event Action? OnChange;
    public event Action? OnRefresh;

    private List<CredentialGroupViewModel> _groups = [];

    public IReadOnlyList<CredentialGroupViewModel> Groups => _groups;

    public void Set(IEnumerable<CredentialGroupViewModel> groups)
    {
        _groups = groups.ToList();
        Notify();
    }

    public void AddGroup(CredentialGroupViewModel group)
    {
        _groups.Add(group);
        Notify();
    }

    public void RemoveGroup(Guid groupId)
    {
        _groups.RemoveAll(g => g.Id == groupId);
        Notify();
    }

    public void AddCredential(CredentialViewModel credential)
    {
        var group = _groups.FirstOrDefault(g => g.Id == credential.GroupId);
        group?.Credentials.Add(credential);
        Notify();
    }

    public void RemoveCredential(Guid credentialId)
    {
        foreach (var group in _groups)
        {
            if (group.Credentials.RemoveAll(c => c.Id == credentialId) > 0)
                break;
        }

        Notify();
    }

    public void NeedRefreshData() => OnRefresh?.Invoke();
    private void Notify() => OnChange?.Invoke();
}

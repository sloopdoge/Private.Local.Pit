using UI.Domain.Models;

namespace UI.Application.Services;

public class CredentialStateService
{
    public event Action? OnChange;
    public event Action? OnRefresh;

    private List<CredentialViewModel> _credentials = [];

    public IReadOnlyList<CredentialViewModel> Credentials => _credentials;

    public void Set(IEnumerable<CredentialViewModel> credentials)
    {
        _credentials = credentials.ToList();
        Notify();
    }

    public void Add(CredentialViewModel credential)
    {
        _credentials.Add(credential);
        Notify();
    }

    public void Remove(Guid id)
    {
        _credentials.RemoveAll(x => x.Id == id);
        Notify();
    }

    public void NeedRefreshData() => OnRefresh?.Invoke();

    private void Notify() => OnChange?.Invoke();
}
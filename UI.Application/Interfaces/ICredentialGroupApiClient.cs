using UI.Domain.Models;

namespace UI.Application.Interfaces;

public interface ICredentialGroupApiClient
{
    Task<List<CredentialGroupViewModel>?> GetAllAsync(bool includeCredentials = true,
        CancellationToken cancellationToken = default);

    Task<CredentialGroupViewModel?> CreateAsync(CredentialGroupViewModel model,
        CancellationToken cancellationToken = default);

    Task<bool> UpdateAsync(CredentialGroupViewModel model,
        CancellationToken cancellationToken = default);

    Task<bool> DeleteAsync(Guid id,
        CancellationToken cancellationToken = default);

    Task<CredentialGroupViewModel?> GetByIdAsync(Guid id, bool includeCredentials = true,
        CancellationToken cancellationToken = default);
}
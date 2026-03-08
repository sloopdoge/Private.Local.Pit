using API.Domain.Entities;

namespace API.Infrastructure.Interfaces;

public interface ICredentialGroupService
{
    Task<List<CredentialGroup>> GetAllAsync(bool includeCredentials,
        CancellationToken cancellationToken = default);

    Task<CredentialGroup?> GetByIdAsync(Guid id,
        bool includeCredentials,
        CancellationToken cancellationToken = default);

    Task<CredentialGroup?> CreateAsync(CredentialGroup group,
        CancellationToken cancellationToken = default);

    Task<bool> UpdateAsync(CredentialGroup group,
        CancellationToken cancellationToken = default);

    Task<bool> DeleteAsync(Guid id,
        CancellationToken cancellationToken = default);
}

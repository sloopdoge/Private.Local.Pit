using API.Domain.Entities;

namespace API.Repository.Interfaces;

public interface ICredentialGroupRepository
{
    Task<List<CredentialGroup>> GetAllAsync(bool includeCredentials = false,
        CancellationToken cancellationToken = default);

    Task<CredentialGroup?> GetByIdAsync(Guid id, bool includeCredentials = false,
        CancellationToken cancellationToken = default);

    Task<CredentialGroup?> AddAsync(CredentialGroup group, CancellationToken cancellationToken = default);

    Task<bool> UpdateAsync(CredentialGroup group, CancellationToken cancellationToken = default);

    Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default);
}
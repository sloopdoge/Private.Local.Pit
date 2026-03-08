using API.Domain.Entities;
using API.Infrastructure.Interfaces;
using API.Repository.Interfaces;

namespace API.Infrastructure.Services;

public class CredentialGroupService(ICredentialGroupRepository repository) : ICredentialGroupService
{
    public Task<List<CredentialGroup>> GetAllAsync(bool includeCredentials,
        CancellationToken cancellationToken = default)
    {
        return repository.GetAllAsync(includeCredentials, cancellationToken);
    }

    public async Task<CredentialGroup?> GetByIdAsync(Guid id,
        bool includeCredentials,
        CancellationToken cancellationToken = default)
    {
        if (id == Guid.Empty)
            return null;

        return await repository.GetByIdAsync(id, includeCredentials, cancellationToken);
    }

    public Task<CredentialGroup?> CreateAsync(CredentialGroup group,
        CancellationToken cancellationToken = default)
    {
        return repository.AddAsync(group, cancellationToken);
    }

    public Task<bool> UpdateAsync(CredentialGroup group,
        CancellationToken cancellationToken = default)
    {
        return repository.UpdateAsync(group, cancellationToken);
    }

    public async Task<bool> DeleteAsync(Guid id,
        CancellationToken cancellationToken = default)
    {
        if (id == Guid.Empty)
            return false;

        return await repository.DeleteAsync(id, cancellationToken);
    }
}

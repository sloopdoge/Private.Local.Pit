using API.Domain.Entities;
using API.Infrastructure.Interfaces;
using API.Repository.Interfaces;

namespace API.Infrastructure.Services;

public class CredentialService(ICredentialRepository repository) : ICredentialService
{
    public Task<List<Credential>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return repository.GetAllAsync(cancellationToken);
    }

    public Task<Credential?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        if (id == Guid.Empty)
            return Task.FromResult<Credential?>(null);

        return repository.GetByIdAsync(id, cancellationToken);
    }

    public Task<Credential?> CreateAsync(Credential credential, CancellationToken cancellationToken = default)
    {
        return repository.AddAsync(credential, cancellationToken);
    }

    public Task<bool> UpdateAsync(Credential credential, CancellationToken cancellationToken = default)
    {
        return repository.UpdateAsync(credential, cancellationToken);
    }

    public Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return repository.DeleteAsync(id, cancellationToken);
    }
}
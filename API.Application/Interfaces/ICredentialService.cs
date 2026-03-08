using API.Domain.Entities;

namespace API.Infrastructure.Interfaces;

public interface ICredentialService
{
    Task<List<Credential>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<Credential?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

    Task<Credential?> CreateAsync(Credential credential, CancellationToken cancellationToken = default);

    Task<bool> UpdateAsync(Credential credential, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken);
}
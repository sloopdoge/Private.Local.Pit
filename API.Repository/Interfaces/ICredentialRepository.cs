using API.Domain.Entities;

namespace API.Repository.Interfaces;

public interface ICredentialRepository
{
    Task<List<Credential>> GetAllAsync(CancellationToken cancellationToken = default);
    
    Task<Credential?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    
    Task<Credential?> AddAsync(Credential credential, CancellationToken cancellationToken = default);
    
    Task<bool> UpdateAsync(Credential credential, CancellationToken cancellationToken = default);
    
    Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken);
}
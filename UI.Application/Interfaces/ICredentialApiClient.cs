using UI.Domain.Models;

namespace UI.Application.Interfaces;

public interface ICredentialApiClient
{
    Task<List<CredentialViewModel>?> GetAllAsync(CancellationToken cancellationToken = default);
    
    Task<CredentialViewModel?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    
    Task<CredentialViewModel?> CreateAsync(CredentialViewModel model, CancellationToken cancellationToken = default);
    
    Task<bool> UpdateAsync(CredentialViewModel model, CancellationToken cancellationToken = default);
    
    Task<bool> DeleteAsync(Guid credentialId, CancellationToken cancellationToken = default);
}
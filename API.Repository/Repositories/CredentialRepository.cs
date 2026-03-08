using API.Domain.Entities;
using API.Repository.Interfaces;
using API.Repository.Persistence;
using Microsoft.EntityFrameworkCore;

namespace API.Repository.Repositories;

public class CredentialRepository(AppDbContext db) : ICredentialRepository
{
    public Task<List<Credential>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return db.Credentials
            .AsNoTracking()
            .Include(x => x.Group)
            .ToListAsync(cancellationToken);
    }

    public Task<Credential?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return db.Credentials
            .AsNoTracking()
            .Include(x => x.Group)
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
    }

    public async Task<Credential?> AddAsync(
        Credential credential,
        CancellationToken cancellationToken = default)
    {
        await db.Credentials.AddAsync(credential, cancellationToken);

        var result = await db.SaveChangesAsync(cancellationToken) > 0;
        return result ? credential : null;
    }

    public async Task<bool> UpdateAsync(
        Credential credential,
        CancellationToken cancellationToken = default)
    {
        var result = await db.Credentials
            .Where(c => c.Id == credential.Id)
            .ExecuteUpdateAsync(s =>
            {
                s.SetProperty(c => c.Title, credential.Title);
                s.SetProperty(c => c.Login, credential.Login);
                s.SetProperty(c => c.EncryptedPassword, credential.EncryptedPassword);
                s.SetProperty(c => c.GroupId, credential.GroupId);
            }, cancellationToken);

        return result > 0;
    }

    public async Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken)
    {
        var deleteResult = await db.Credentials.Where(c => c.Id == id)
            .ExecuteDeleteAsync(cancellationToken: cancellationToken);
        
        return deleteResult > 0;
    }
}
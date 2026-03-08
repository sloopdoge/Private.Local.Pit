using API.Domain.Entities;
using API.Repository.Interfaces;
using API.Repository.Persistence;
using Microsoft.EntityFrameworkCore;

namespace API.Repository.Repositories;

public class CredentialGroupRepository(AppDbContext db) : ICredentialGroupRepository
{
    public Task<List<CredentialGroup>> GetAllAsync(bool includeCredentials = false, 
        CancellationToken cancellationToken = default)
    {
        var query = db.CredentialGroups.AsNoTracking();

        if (includeCredentials)
        {
            query = query.Include(g => g.Credentials);
        }

        return query
            .OrderBy(g => g.Environment)
            .ToListAsync(cancellationToken);
    }

    public Task<CredentialGroup?> GetByIdAsync(Guid id, bool includeCredentials = false,
        CancellationToken cancellationToken = default)
    {
        IQueryable<CredentialGroup> query = db.CredentialGroups.AsNoTracking();

        if (includeCredentials)
        {
            query = query.Include(g => g.Credentials);
        }

        return query.FirstOrDefaultAsync(g => g.Id == id, cancellationToken);
    }

    public async Task<CredentialGroup?> AddAsync(CredentialGroup group, 
        CancellationToken cancellationToken = default)
    {
        await db.CredentialGroups.AddAsync(group, cancellationToken);

        var result = await db.SaveChangesAsync(cancellationToken) > 0;
        return result ? group : null;
    }

    public async Task<bool> UpdateAsync(CredentialGroup group, 
        CancellationToken cancellationToken = default)
    {
        var result = await db.CredentialGroups
            .Where(g => g.Id == group.Id)
            .ExecuteUpdateAsync(s =>
            {
                s.SetProperty(g => g.Environment, group.Environment);
                s.SetProperty(g => g.EnvironmentUrl, group.EnvironmentUrl);
            }, cancellationToken);

        return result > 0;
    }

    public async Task<bool> DeleteAsync(Guid id, 
        CancellationToken cancellationToken = default)
    {
        var result = await db.CredentialGroups
            .Where(g => g.Id == id)
            .ExecuteDeleteAsync(cancellationToken);

        return result > 0;
    }
}
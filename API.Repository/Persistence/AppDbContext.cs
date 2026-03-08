using API.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace API.Repository.Persistence;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Credential> Credentials => Set<Credential>();
    public DbSet<CredentialGroup> CredentialGroups => Set<CredentialGroup>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Credential>(e =>
        {
            e.HasKey(x => x.Id);

            e.Property(x => x.Title).IsRequired();
            e.Property(x => x.Login).IsRequired();
            e.Property(x => x.EncryptedPassword).IsRequired();

            e.HasOne(x => x.Group)
                .WithMany(g => g.Credentials)
                .HasForeignKey(x => x.GroupId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<CredentialGroup>(e =>
        {
            e.HasKey(x => x.Id);

            e.Property(x => x.Environment).IsRequired();
        });
    }
}

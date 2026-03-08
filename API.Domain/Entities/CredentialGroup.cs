namespace API.Domain.Entities;

public class CredentialGroup
{
    public Guid Id { get; set; }
    public string Environment { get; set; }
    public string? EnvironmentUrl { get; set; }

    public ICollection<Credential> Credentials { get; set; } = new List<Credential>();
}
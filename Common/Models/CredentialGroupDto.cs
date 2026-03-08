namespace Common.Models;

public class CredentialGroupDto
{
    public Guid Id { get; set; }
    public string Environment { get; set; }
    public string? EnvironmentUrl { get; set; }

    public List<CredentialDto> Credentials { get; set; } = [];
}
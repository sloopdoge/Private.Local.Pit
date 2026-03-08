using Common.Models;

namespace UI.Domain.Models;

public class CredentialGroupBaseViewModel
{
    public Guid Id { get; set; }
    public string Environment { get; set; }
    public string? EnvironmentUrl { get; set; }

    public CredentialGroupBaseViewModel() { }
    
    public CredentialGroupBaseViewModel(CredentialGroupDto dto)
    {
        Id = dto.Id;
        Environment = dto.Environment;
        EnvironmentUrl = dto.EnvironmentUrl;
    }

    public CredentialGroupBaseViewModel(Guid id, string environment, string? environmentUrl)
    {
        Id = id;
        Environment = environment;
        EnvironmentUrl = environmentUrl;
    }
}
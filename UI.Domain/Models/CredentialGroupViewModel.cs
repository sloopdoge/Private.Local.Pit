using Common.Models;

namespace UI.Domain.Models;

public class CredentialGroupViewModel : CredentialGroupBaseViewModel
{
    public List<CredentialViewModel> Credentials { get; set; } = [];

    public CredentialGroupViewModel() { }

    public CredentialGroupViewModel(CredentialGroupDto dto)
    {
        Id = dto.Id;
        Environment = dto.Environment;
        EnvironmentUrl = dto.EnvironmentUrl;

        Credentials = dto.Credentials.Select(x => new CredentialViewModel(x)).ToList();
    }

    public CredentialGroupViewModel(Guid id, string environment, string? environmentUrl, List<CredentialViewModel> credentials)
    {
        Id = id;
        Environment = environment;
        EnvironmentUrl = environmentUrl;
        
        Credentials = credentials;
    }

    public CredentialGroupDto ToDto()
    {
        return new()
        {
            Id = Id,
            Environment = Environment,
            EnvironmentUrl = EnvironmentUrl,
            
            Credentials = Credentials.Select(x => x.ToDto()).ToList(),
        };
    }
}
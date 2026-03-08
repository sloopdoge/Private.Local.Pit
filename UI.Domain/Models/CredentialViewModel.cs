using Common.Models;

namespace UI.Domain.Models;

public class CredentialViewModel
{
    public Guid Id { get; set; }
    public string Title { get; set; }
    public string Login { get; set; }
    public string Password { get; set; }
    
    public Guid GroupId { get; set; }
    
    public string Environment { get; set; }

    public CredentialViewModel() { }

    public CredentialViewModel(Guid id, string title, string environmentUrl, string login, string password, Guid groupId)
    {
        Id = id;
        Title = title;
        Login = login;
        Password = password;

        GroupId = groupId;
    }

    public CredentialViewModel(CredentialDto dto)
    {
        Id = dto.Id;
        Title = dto.Title;
        Login = dto.Login;
        Password = dto.Password;
        
        GroupId = dto.GroupId;
    }

    public CredentialDto ToDto()
    {
        return new CredentialDto
        {
            Id = Id,
            Title = Title,
            Login = Login,
            Password = Password,
            
            GroupId = GroupId
        };
    }
}
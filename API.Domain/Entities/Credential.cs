namespace API.Domain.Entities;

public class Credential
{
    public Guid Id { get; set; }
    public string Title { get; set; }
    public string Login { get; set; }
    public string EncryptedPassword { get; set; }
    
    public Guid GroupId { get; set; }
    public CredentialGroup Group { get; set; }
}
namespace Common.Models;

public class CredentialDto
{
    public Guid Id { get; set; }
    public string Title { get; set; }
    public string Login { get; set; }
    public string Password { get; set; }
    
    public Guid GroupId { get; set; }
}
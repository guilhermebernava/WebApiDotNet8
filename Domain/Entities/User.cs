namespace Domain.Entities;

public class User : Entity
{
    public User(string username, string email, string passwordHash)
    {
        Username = username;
        Email = email;
        PasswordHash = passwordHash;
    }

    public string Username { get; set; }
    public string Email { get; set; }
    public string PasswordHash { get; set; }
}

namespace StartupFunding.Domain.Entities;


//their will be total 5 types of users 
//1 Founder
//2 Investor
//3 Admin
//4 reviewer
public class User
{
    public int Id { get; set; }
    public string Username { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty; 
}

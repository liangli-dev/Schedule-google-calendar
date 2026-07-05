public class User
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Email { get; set; } 

    public string Password { get; set; }
    public string Role { get; set; } = "user";
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public Employee? Employee { get; set; }
    public Guid? EmployeeId { get; set; }
    public ICollection<OAuthAccount> OAuthAccounts { get; set; }  // un user peut avoir plusieurs OAuth（Google + Microsoft etc ..）
}
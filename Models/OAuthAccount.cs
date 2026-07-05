public class OAuthAccount
{
    public Guid Id { get; set; }  = Guid.NewGuid();
    public Guid UserId { get; set; }
    public User User { get; set; }
    public string Provider { get; set; } // Google / Microsoft / Pinterest etc...
    public string AccessToken { get; set; } 
    public DateTime AccessTokenExpiresAt { get; set; } 
    public string RefreshToken { get; set; } 
    public string Scope { get; set; }  // ex: "calendar.readonly"
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

}
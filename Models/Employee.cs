public class Employee
{
    public Guid Id { get; set; }  = Guid.NewGuid();
    public string Email { get; set; }
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public ICollection<CalendarEvent> CalendarEvents { get; set; }
    public User User { get; set; }
    public Guid UserId { get; set; } 
}
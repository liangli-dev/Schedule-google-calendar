public class CalendarEvent
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid EmployeeId { get; set; }
    public Employee Employee { get; set; }
    public string Title { get; set; }
    public string EventType { get; set; }  // "absence" / "meeting"
    public DateTime Start { get; set; }
    public DateTime End { get; set; }
    public bool IsAllDay { get; set; }
    public string? GoogleEventId { get; set; }
}
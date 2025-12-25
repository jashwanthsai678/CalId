using CalId.Api.Models;

public class User
{
    public int Id { get; set; }

    public string CalId { get; set; } = Guid.NewGuid().ToString();

    public string Name { get; set; }

    public string Email { get; set; }

    public string PasswordHash { get; set; }

    public string Role { get; set; } = "User";

    public string? TimeZone { get; set; }

    public string? Links { get; set; }

    public string? PhotoUrl { get; set; }

    public ICollection<MeetingType>? MeetingTypes { get; set; }
}

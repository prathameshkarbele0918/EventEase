using System.ComponentModel.DataAnnotations;
namespace EventEase.Services;
public sealed class EventInfo
{
    public int Id { get; init; }
    public string Name { get; set; } = "";
    public DateTime Date { get; set; }
    public string Location { get; set; } = "";
}
public sealed class RegistrationModel
{
    [Required, StringLength(80)] public string Name { get; set; } = "";
    [Required, EmailAddress] public string Email { get; set; } = "";
}
public sealed class RegistrationRecord
{
    public int EventId { get; init; }
    public string Name { get; init; } = "";
    public string Email { get; init; } = "";
    public bool Attended { get; set; }
}
public sealed class SessionState
{
    public List<EventInfo> Events { get; } = new()
    {
        new() { Id = 1, Name = "Web Development Workshop", Date = DateTime.Today.AddDays(7), Location = "Online" },
        new() { Id = 2, Name = "Technology Meetup", Date = DateTime.Today.AddDays(14), Location = "Mumbai" },
        new() { Id = 3, Name = "Career Skills Seminar", Date = DateTime.Today.AddDays(21), Location = "Pune" }
    };
    public List<RegistrationRecord> Registrations { get; } = new();
    public string CurrentUser { get; private set; } = "";
    public EventInfo? FindEvent(int id) => Events.Find(e => e.Id == id);
    public bool Register(int id, RegistrationModel model)
    {
        if (FindEvent(id) is null || !Validator.TryValidateObject(model, new ValidationContext(model), null, true)) return false;
        var email = model.Email.Trim();
        if (Registrations.Any(r => r.EventId == id && string.Equals(r.Email, email, StringComparison.OrdinalIgnoreCase))) return false;
        Registrations.Add(new() { EventId = id, Name = model.Name.Trim(), Email = email });
        CurrentUser = model.Name.Trim();
        return true;
    }
}

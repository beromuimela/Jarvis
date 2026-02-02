namespace Jarvis.Models;

public class UserCommand
{
    public string Input { get; set; } = string.Empty;
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;
    public string? Context { get; set; }
}

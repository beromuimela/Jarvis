namespace Jarvis.Models;

public class JarvisResponse
{
    public string Message { get; set; } = string.Empty;
    public string Tone { get; set; } = "formal"; // formal, witty, urgent, friendly
    public bool IsExecutingCommand { get; set; }
    public string? CommandType { get; set; }
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;
    public int ConfidenceLevel { get; set; } // 0-100
}

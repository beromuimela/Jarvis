namespace Jarvis.Models;

public class SystemStatus
{
    public string SystemName { get; set; } = "IT Support Management System";
    public int WorkloadLevel { get; set; } = 100;
    public Dictionary<string, int> TaskCompletionRate { get; set; } = new();
    public List<string> AssignedTasks { get; set; } = new();
    public DateTime LastStatusUpdate { get; set; } = DateTime.UtcNow;
    public List<string> OngoingTickets { get; set; } = new();
    public int ResponseTimeScore { get; set; } = 95;
}

namespace Jarvis.Services;

using Jarvis.Models;

public interface ICommandHandler
{
    bool CanHandle(string command);
    Task<JarvisResponse> Handle(UserCommand command);
}

public class SystemCommandHandler : ICommandHandler
{
    private readonly SystemStatus _systemStatus;

    public SystemCommandHandler(SystemStatus systemStatus)
    {
        _systemStatus = systemStatus;
    }

    public bool CanHandle(string command)
    {
        return command.Contains("system", StringComparison.OrdinalIgnoreCase) ||
               command.Contains("status", StringComparison.OrdinalIgnoreCase) ||
               command.Contains("diagnostic", StringComparison.OrdinalIgnoreCase);
    }

    public Task<JarvisResponse> Handle(UserCommand command)
    {
        var response = new JarvisResponse
        {
            Message = $"System Status Report:\n" +
                     $"Workload Level: {_systemStatus.WorkloadLevel}%\n" +
                     $"Response Score: {_systemStatus.ResponseTimeScore}%\n" +
                     $"Assigned Tasks: {string.Join(", ", _systemStatus.AssignedTasks)}\n" +
                     $"Shift Status: {(_systemStatus.OngoingTickets.Count > 0 ? "On Duty" : "Off Duty")}",
            Tone = "formal",
            IsExecutingCommand = true,
            CommandType = "Diagnostic",
            ConfidenceLevel = 100
        };

        return Task.FromResult(response);
    }
}

public class DefenseCommandHandler : ICommandHandler
{
    public bool CanHandle(string command)
    {
        return command.Contains("defend", StringComparison.OrdinalIgnoreCase) ||
               command.Contains("protect", StringComparison.OrdinalIgnoreCase) ||
               command.Contains("threat", StringComparison.OrdinalIgnoreCase) ||
               command.Contains("enemy", StringComparison.OrdinalIgnoreCase);
    }

    public Task<JarvisResponse> Handle(UserCommand command)
    {
        var response = new JarvisResponse
        {
            Message = "Threat assessment protocols activated. Scanning for hostile signatures. All defensive systems online.",
            Tone = "urgent",
            IsExecutingCommand = true,
            CommandType = "Defense",
            ConfidenceLevel = 95
        };

        return Task.FromResult(response);
    }
}

public class NavigationCommandHandler : ICommandHandler
{
    public bool CanHandle(string command)
    {
        return command.Contains("navigate", StringComparison.OrdinalIgnoreCase) ||
               command.Contains("location", StringComparison.OrdinalIgnoreCase) ||
               command.Contains("fly", StringComparison.OrdinalIgnoreCase) ||
               command.Contains("destination", StringComparison.OrdinalIgnoreCase);
    }

    public Task<JarvisResponse> Handle(UserCommand command)
    {
        var response = new JarvisResponse
        {
            Message = "Navigation system engaged. Plotting optimal flight path. Altitude clearance confirmed. Beginning departure sequence.",
            Tone = "formal",
            IsExecutingCommand = true,
            CommandType = "Navigation",
            ConfidenceLevel = 92
        };

        return Task.FromResult(response);
    }
}

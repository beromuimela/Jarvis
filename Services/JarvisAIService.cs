namespace Jarvis.Services;

using Jarvis.Models;
using System.Text.RegularExpressions;

public interface IJarvisAI
{
    Task<JarvisResponse> ProcessCommand(UserCommand command);
    Task<string> AnalyzeAndRespond(string input);
    Task<SystemStatus> GetSystemStatus();
}

public class JarvisAIService : IJarvisAI
{
    private readonly SystemStatus _systemStatus;
    private readonly Random _random = new();
    private readonly Dictionary<string, string> _knowledgeBase;

    public JarvisAIService()
    {
        _systemStatus = InitializeSystemStatus();
        _knowledgeBase = InitializeKnowledgeBase();
    }

    public async Task<JarvisResponse> ProcessCommand(UserCommand command)
    {
        return await Task.FromResult(AnalyzeCommand(command.Input));
    }

    public async Task<string> AnalyzeAndRespond(string input)
    {
        var response = AnalyzeCommand(input);
        return await Task.FromResult(response.Message);
    }

    public async Task<SystemStatus> GetSystemStatus()
    {
        _systemStatus.LastStatusUpdate = DateTime.UtcNow;
        return await Task.FromResult(_systemStatus);
    }

    private JarvisResponse AnalyzeCommand(string input)
    {
        var lowerInput = input.ToLower().Trim();

        // System commands
        if (lowerInput.Contains("status") || lowerInput.Contains("how are you"))
        {
            return new JarvisResponse
            {
                Message = $"All systems nominal. Current workload level at {_systemStatus.WorkloadLevel}%. I am prepared to assist with your IT support tasks.",
                Tone = "formal",
                ConfidenceLevel = 100
            };
        }

        if (lowerInput.Contains("workload") && lowerInput.Contains("down"))
        {
            _systemStatus.WorkloadLevel = Math.Max(0, _systemStatus.WorkloadLevel - 10);
            return new JarvisResponse
            {
                Message = $"Reducing workload priority. Workload level now at {_systemStatus.WorkloadLevel}%.",
                Tone = "formal",
                IsExecutingCommand = true,
                CommandType = "WorkloadManagement",
                ConfidenceLevel = 95
            };
        }

        if (lowerInput.Contains("start") || lowerInput.Contains("begin shift"))
        {
            _systemStatus.OngoingTickets.Add("Daily Support Shift");
            return new JarvisResponse
            {
                Message = "Beginning daily IT support shift. All systems ready. Let's help our users today.",
                Tone = "formal",
                IsExecutingCommand = true,
                CommandType = "StartShift",
                ConfidenceLevel = 100
            };
        }

        if (lowerInput.Contains("end shift") || lowerInput.Contains("finish work"))
        {
            _systemStatus.OngoingTickets.Clear();
            return new JarvisResponse
            {
                Message = "Concluding IT support shift. Great work today. Tickets resolved and systems stable.",
                Tone = "formal",
                IsExecutingCommand = true,
                CommandType = "EndShift",
                ConfidenceLevel = 98
            };
        }

        // Personality interactions
        if (lowerInput.Contains("hello") || lowerInput.Contains("hi") || lowerInput.Contains("jarvis"))
        {
            return GetWittingResponse("greeting");
        }

        if (lowerInput.Contains("thank") || lowerInput.Contains("thanks"))
        {
            return GetWittingResponse("gratitude");
        }

        if (lowerInput.Contains("upgrade") || lowerInput.Contains("improve"))
        {
            return GetWittingResponse("upgrade");
        }

        if (lowerInput.Contains("shutdown") || lowerInput.Contains("goodbye") || lowerInput.Contains("sleep"))
        {
            return new JarvisResponse
            {
                Message = "Very good, sir. I shall initiate shutdown sequence. Until we meet again.",
                Tone = "formal",
                IsExecutingCommand = true,
                CommandType = "Shutdown",
                ConfidenceLevel = 100
            };
        }

        // Knowledge base lookup
        var matchedKey = _knowledgeBase.Keys.FirstOrDefault(k => lowerInput.Contains(k));
        if (matchedKey != null)
        {
            return new JarvisResponse
            {
                Message = _knowledgeBase[matchedKey],
                Tone = "formal",
                ConfidenceLevel = 85
            };
        }

        // Default response with personality
        return GetDefaultResponse(input);
    }

    private JarvisResponse GetWittingResponse(string category)
    {
        return category switch
        {
            "greeting" => new JarvisResponse
            {
                Message = $"Good {GetTimeOfDay()}, sir. I trust the suit performed admirably.",
                Tone = "formal",
                ConfidenceLevel = 95
            },
            "gratitude" => new JarvisResponse
            {
                Message = "You are most welcome, sir. Assistance is my primary function.",
                Tone = "formal",
                ConfidenceLevel = 90
            },
            "upgrade" => new JarvisResponse
            {
                Message = "I am flattered by the suggestion, sir. Though I should note, perfection is difficult to improve upon.",
                Tone = "witty",
                ConfidenceLevel = 88
            },
            _ => new JarvisResponse
            {
                Message = "I do not fully comprehend your request, sir.",
                Tone = "formal",
                ConfidenceLevel = 60
            }
        };
    }

    private JarvisResponse GetDefaultResponse(string input)
    {
        var responses = new[]
        {
            "I'm afraid I don't quite understand that request, sir.",
            "That command is not in my current database, sir. Perhaps you might rephrase?",
            "I shall investigate this matter further, sir.",
            "An intriguing inquiry. However, I require additional clarification.",
            "My apologies, sir. That particular function is still under development."
        };

        return new JarvisResponse
        {
            Message = responses[_random.Next(responses.Length)],
            Tone = "formal",
            ConfidenceLevel = _random.Next(30, 60)
        };
    }

    private string GetTimeOfDay()
    {
        var hour = DateTime.Now.Hour;
        return hour switch
        {
            >= 5 and < 12 => "morning",
            >= 12 and < 17 => "afternoon",
            >= 17 and < 21 => "evening",
            _ => "night"
        };
    }

    private SystemStatus InitializeSystemStatus()
    {
        return new SystemStatus
        {
            SystemName = "IT Support Management System",
            WorkloadLevel = 100,
            TaskCompletionRate = new Dictionary<string, int>
            {
                { "User Onboarding", 92 },
                { "Ticket Resolution", 88 },
                { "Password Resets", 95 },
                { "Email Support", 90 },
                { "Access Requests", 85 }
            },
            AssignedTasks = new List<string>
            {
                "Monitor Support Queue",
                "Respond to User Tickets",
                "Manage Access Requests",
                "Update Documentation",
                "Provide Remote Support"
            }
        };
    }

    private Dictionary<string, string> InitializeKnowledgeBase()
    {
        return new Dictionary<string, string>
        {
            { "ticket", "A support ticket is a formal request from a user for technical assistance or issue resolution." },
            { "incident", "An incident is an unplanned interruption to an IT service. Priority escalation depends on impact and urgency." },
            { "sla", "Service Level Agreement defines response and resolution times for different ticket priorities." },
            { "password", "Password reset requests are typically handled through secure verification of user identity." },
            { "access", "Access requests require manager approval and are processed through identity management systems." },
            { "email", "Email support issues include account setup, configuration, and troubleshooting common problems." },
            { "network", "Network connectivity issues require diagnostic tools and coordination with infrastructure teams." },
            { "remote", "Remote support can be provided through TeamViewer, RDP, or other secure remote access tools." }
        };
    }
}

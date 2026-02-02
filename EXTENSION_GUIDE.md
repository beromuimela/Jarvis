# JARVIS - Extension Guide

Learn how to extend and customize the JARVIS AI Assistant system.

## Adding New Commands

### Example 1: Add a "Music" Command

Edit `JarvisAIService.cs` in the `AnalyzeCommand` method:

```csharp
if (lowerInput.Contains("music") || lowerInput.Contains("play"))
{
    return new JarvisResponse
    {
        Message = "Initializing audio system. Now playing your favorite selection, sir.",
        Tone = "formal",
        IsExecutingCommand = true,
        CommandType = "Music",
        ConfidenceLevel = 92
    };
}
```

### Example 2: Add an "Alert" Command

```csharp
if (lowerInput.Contains("alert") || lowerInput.Contains("alarm"))
{
    _systemStatus.ActiveSystems.Add("Alert System");
    return new JarvisResponse
    {
        Message = "Activating alert protocols. All personnel will be notified immediately.",
        Tone = "urgent",
        IsExecutingCommand = true,
        CommandType = "Alert",
        ConfidenceLevel = 98
    };
}
```

### Example 3: Add a "Time" Command

```csharp
if (lowerInput.Contains("time") || lowerInput.Contains("what time"))
{
    var currentTime = DateTime.Now.ToString("hh:mm tt");
    return new JarvisResponse
    {
        Message = $"The current time is {currentTime}, sir.",
        Tone = "formal",
        ConfidenceLevel = 100
    };
}
```

---

## Creating Custom Command Handlers

### Implement ICommandHandler Interface

```csharp
using Jarvis.Models;

public class WeatherCommandHandler : ICommandHandler
{
    public bool CanHandle(string command)
    {
        return command.Contains("weather", StringComparison.OrdinalIgnoreCase) ||
               command.Contains("temperature", StringComparison.OrdinalIgnoreCase) ||
               command.Contains("forecast", StringComparison.OrdinalIgnoreCase);
    }

    public Task<JarvisResponse> Handle(UserCommand command)
    {
        var response = new JarvisResponse
        {
            Message = "Current conditions in New York: Clear skies, 72°F. Optimal flight conditions, sir.",
            Tone = "formal",
            IsExecutingCommand = true,
            CommandType = "Weather",
            ConfidenceLevel = 85
        };

        return Task.FromResult(response);
    }
}
```

### Register in Program.cs (Future Enhancement)

```csharp
// Add to dependency injection
builder.Services.AddSingleton<ICommandHandler, WeatherCommandHandler>();
builder.Services.AddSingleton<ICommandHandler, SystemCommandHandler>();
builder.Services.AddSingleton<ICommandHandler, DefenseCommandHandler>();
builder.Services.AddSingleton<ICommandHandler, NavigationCommandHandler>();

// Create a command processor
app.MapPost("/api/command", async (UserCommand command, 
    IEnumerable<ICommandHandler> handlers) =>
{
    var handler = handlers.FirstOrDefault(h => h.CanHandle(command.Input));
    if (handler != null)
    {
        var response = await handler.Handle(command);
        return Results.Ok(response);
    }
    
    // Fallback to default
    return Results.Ok(new JarvisResponse { Message = "Command not recognized." });
});
```

---

## Expanding the Knowledge Base

### Add New Topics to Knowledge Base

Edit the `InitializeKnowledgeBase()` method in `JarvisAIService.cs`:

```csharp
private Dictionary<string, string> InitializeKnowledgeBase()
{
    return new Dictionary<string, string>
    {
        // Existing entries...
        { "arc reactor", "The Arc Reactor provides unlimited clean energy..." },
        
        // New entries:
        { "shield", "The vibranium shield is Captain America's primary weapon." },
        { "infinity stone", "Infinity stones are ancient artifacts of immense power." },
        { "vision", "Vision is an android created from Jarvis and the Mind Stone." },
        { "quantum realm", "The quantum realm exists within the atomic structure." },
        { "time stone", "The Time Stone grants control over temporal forces." },
        { "nanotech", "Nanotechnology enables flexible armor configurations." }
    };
}
```

---

## Custom UI Modifications

### Modify Web Interface Colors

Edit `index.html`, update the CSS variables:

```html
<style>
    :root {
        --primary-color: #00d4ff;
        --primary-dark: #00a8cc;
        --background-dark: #1a1a2e;
        --background-darker: #16213e;
        --accent-warning: #ff6400;
        --accent-success: #00ff00;
    }
    
    :root {
        color: var(--primary-color);
    }
</style>
```

### Add Custom Buttons to UI

```html
<div class="quick-commands">
    <button onclick="sendCommand('Suit up')">Suit Up</button>
    <button onclick="sendCommand('System Status')">Status</button>
    <button onclick="sendCommand('Stand Down')">Stand Down</button>
    <!-- NEW BUTTONS -->
    <button onclick="sendCommand('Deploy weapons')">Weapons</button>
    <button onclick="sendCommand('Full power')">Full Power</button>
    <button onclick="sendCommand('Self-destruct')">Emergency</button>
</div>
```

---

## Advanced Response Generation

### Create Multi-part Responses

```csharp
if (lowerInput.Contains("diagnostic") || lowerInput.Contains("scan"))
{
    var diagnosticReport = new StringBuilder();
    diagnosticReport.AppendLine("=== FULL SYSTEM DIAGNOSTIC ===");
    diagnosticReport.AppendLine($"Power Level: {_systemStatus.PowerLevel}%");
    diagnosticReport.AppendLine($"Arc Reactor: {_systemStatus.ArcReactorOutput}%");
    diagnosticReport.AppendLine("Component Status:");
    
    foreach (var component in _systemStatus.ComponentHealth)
    {
        diagnosticReport.AppendLine($"  {component.Key}: {component.Value}%");
    }
    
    diagnosticReport.AppendLine($"Active Systems: {string.Join(", ", _systemStatus.ActiveSystems)}");
    diagnosticReport.AppendLine("Diagnostic complete, sir.");
    
    return new JarvisResponse
    {
        Message = diagnosticReport.ToString(),
        Tone = "formal",
        IsExecutingCommand = true,
        CommandType = "FullDiagnostic",
        ConfidenceLevel = 100
    };
}
```

### Dynamic Response Based on System State

```csharp
if (lowerInput.Contains("report") || lowerInput.Contains("summary"))
{
    string tone = _systemStatus.PowerLevel < 30 ? "urgent" : "formal";
    string message = _systemStatus.IsArmored 
        ? "Armor engaged. All defensive systems operational."
        : "Armor disengaged. Ready for deployment.";
    
    if (_systemStatus.PowerLevel < 20)
    {
        message += " WARNING: Critical power levels detected.";
    }
    
    return new JarvisResponse
    {
        Message = message,
        Tone = tone,
        ConfidenceLevel = 95
    };
}
```

---

## WebSocket Custom Handlers

### Create a Custom WebSocket Handler

```csharp
public async Task HandleCustomCommand(WebSocket webSocket, string command)
{
    var response = new JarvisResponse();
    
    switch (command.ToLower())
    {
        case "scan":
            response.Message = "Initiating threat scan. Systems online.";
            response.CommandType = "Scan";
            break;
            
        case "analyze":
            response.Message = "Running analysis on incoming data.";
            response.CommandType = "Analysis";
            break;
            
        default:
            response.Message = "Custom command recognized.";
            break;
    }
    
    await SendResponse(webSocket, response);
}
```

---

## API Endpoint Extensions

### Add a New Endpoint

```csharp
// Add to Program.cs

app.MapPost("/api/custom", async (dynamic input, IJarvisAI jarvis) =>
{
    string command = input.command ?? "";
    string parameter = input.parameter ?? "";
    
    var userCommand = new UserCommand 
    { 
        Input = command,
        Context = parameter 
    };
    
    var response = await jarvis.ProcessCommand(userCommand);
    return Results.Ok(response);
})
.WithName("CustomCommand");

// Call it:
// POST /api/custom
// { "command": "navigate", "parameter": "Stark Tower" }
```

---

## Adding Voice Feedback

### Text-to-Speech Integration

```javascript
// Add to index.html script section

function speak(text) {
    const utterance = new SpeechSynthesisUtterance(text);
    utterance.rate = 1.0;
    utterance.pitch = 0.8;
    utterance.volume = 0.8;
    
    // JARVIS voice characteristics
    utterance.voiceURI = 'Google UK English Male'; // or similar
    
    speechSynthesis.speak(utterance);
}

// Modify message display
async function sendCommand(input) {
    addMessage(input, 'user');
    
    try {
        const response = await fetch(`${API_BASE}/command`, {
            method: 'POST',
            headers: { 'Content-Type': 'application/json' },
            body: JSON.stringify({ input: input })
        });
        
        const data = await response.json();
        addMessage(data.message, 'jarvis');
        
        // NEW: Speak the response
        speak(data.message);
        
        updateStatus();
    } catch (error) {
        addMessage('Connection error.', 'jarvis');
    }
}
```

---

## Database Integration (Future)

### Example: Persist Conversation History

```csharp
// Future implementation with Entity Framework Core

public class ConversationLog
{
    public int Id { get; set; }
    public string UserInput { get; set; }
    public string JarvisResponse { get; set; }
    public string ResponseTone { get; set; }
    public int ConfidenceLevel { get; set; }
    public DateTime Timestamp { get; set; }
}

public class JarvisContext : DbContext
{
    public DbSet<ConversationLog> Conversations { get; set; }
    
    protected override void OnConfiguring(DbContextOptionsBuilder options)
    {
        options.UseSqlite("Data Source=jarvis.db");
    }
}

// In JarvisAIService
public async Task LogConversation(UserCommand command, JarvisResponse response)
{
    using var context = new JarvisContext();
    context.Conversations.Add(new ConversationLog
    {
        UserInput = command.Input,
        JarvisResponse = response.Message,
        ResponseTone = response.Tone,
        ConfidenceLevel = response.ConfidenceLevel,
        Timestamp = DateTime.UtcNow
    });
    await context.SaveChangesAsync();
}
```

---

## Machine Learning Integration (Advanced)

### Sentiment Analysis

```csharp
// Future: Using ML.NET

using Microsoft.ML;
using Microsoft.ML.Data;

public class SentimentPrediction
{
    [ColumnName("PredictedLabel")]
    public bool Prediction { get; set; }
    public float Probability { get; set; }
}

public async Task<string> AnalyzeSentiment(string input)
{
    var mlContext = new MLContext();
    
    // Load pre-trained model
    var model = mlContext.Model.Load("sentimentModel.zip", out var inputSchema);
    
    var predictionEngine = mlContext.Model.CreatePredictionEngine<InputData, 
        SentimentPrediction>(model);
    
    var result = predictionEngine.Predict(new InputData { Text = input });
    
    return result.Prediction ? "positive" : "negative";
}
```

---

## Testing Extensions

### Unit Test Example

```csharp
// Create Jarvis.Tests project
using Xunit;
using Jarvis.Models;
using Jarvis.Services;

public class JarvisAIServiceTests
{
    [Fact]
    public async Task ProcessCommand_SuitUp_ReturnsActivateSuit()
    {
        // Arrange
        var service = new JarvisAIService();
        var command = new UserCommand { Input = "Suit up" };
        
        // Act
        var response = await service.ProcessCommand(command);
        
        // Assert
        Assert.Equal("ActivateSuit", response.CommandType);
        Assert.True(response.IsExecutingCommand);
        Assert.Equal(100, response.ConfidenceLevel);
    }
    
    [Fact]
    public async Task ProcessCommand_Unknown_ReturnsLowConfidence()
    {
        // Arrange
        var service = new JarvisAIService();
        var command = new UserCommand { Input = "xyz123unknown" };
        
        // Act
        var response = await service.ProcessCommand(command);
        
        // Assert
        Assert.True(response.ConfidenceLevel < 70);
    }
}
```

---

## Performance Optimization Tips

1. **Cache Knowledge Base**: Pre-load and cache frequently accessed data
2. **Async Operations**: Use async/await for all I/O operations
3. **Response Streaming**: For large diagnostic reports, stream responses
4. **Connection Pooling**: Implement WebSocket connection pooling
5. **Rate Limiting**: Add throttling for repeated commands

---

## Security Considerations

1. **Input Validation**: Always validate user input
2. **Authentication**: Add user authentication for production
3. **HTTPS/WSS**: Use HTTPS and WSS in production
4. **Rate Limiting**: Prevent command flooding
5. **Logging**: Log all commands for audit trail

---

## Complete Extension Example: "System Reboot" Command

```csharp
// Add to JarvisAIService.AnalyzeCommand()

if (lowerInput.Contains("reboot") || lowerInput.Contains("restart"))
{
    // Simulate reboot sequence
    _systemStatus.PowerLevel = 0;
    _systemStatus.IsArmored = false;
    _systemStatus.ActiveSystems.Clear();
    
    await Task.Delay(1000); // Simulated shutdown
    
    // Restart systems
    _systemStatus.PowerLevel = 100;
    _systemStatus.ActiveSystems = new List<string> 
    { 
        "Core AI", "Surveillance", "Environmental Control", "Communications" 
    };
    
    return new JarvisResponse
    {
        Message = "System reboot initiated. All systems going offline... Reboot sequence complete. All systems operational.",
        Tone = "formal",
        IsExecutingCommand = true,
        CommandType = "SystemReboot",
        ConfidenceLevel = 99
    };
}
```

---

## Integration Checklist

When adding new features, ensure:
- ✅ Code follows existing patterns
- ✅ Exception handling is in place
- ✅ Responses are properly formatted
- ✅ SystemStatus is updated if needed
- ✅ Confidence level is realistic
- ✅ Tone matches the command type
- ✅ Documentation is updated

---

*Happy extending! The sky's the limit.*

**Remember**: Great AI assistants are built with attention to detail, personality, and user experience.

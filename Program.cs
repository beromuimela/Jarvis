using Jarvis.Models;
using Jarvis.Services;
using System.Net;

var builder = WebApplication.CreateBuilder(args);

// Add services
builder.Services.AddSingleton<IJarvisAI, JarvisAIService>();
builder.Services.AddSingleton<SystemStatus>();
builder.Services.AddSingleton<JarvisWebSocketService>();
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", builder =>
    {
        builder.AllowAnyOrigin()
               .AllowAnyMethod()
               .AllowAnyHeader();
    });
});

var app = builder.Build();

app.UseCors("AllowAll");
app.UseDefaultFiles();
app.UseStaticFiles();

// WebSocket middleware
app.UseWebSockets();

app.Use(async (context, next) =>
{
    if (context.Request.Path == "/ws")
    {
        if (context.WebSockets.IsWebSocketRequest)
        {
            using var webSocket = await context.WebSockets.AcceptWebSocketAsync();
            var wsService = context.RequestServices.GetRequiredService<JarvisWebSocketService>();
            await wsService.HandleConnection(webSocket);
        }
        else
        {
            context.Response.StatusCode = (int)HttpStatusCode.BadRequest;
        }
    }
    else
    {
        await next(context);
    }
});

// Routes
app.MapGet("/", () => Results.Ok(new { message = "JARVIS System Online", version = "1.0.0", status = "Ready" }))
   .WithName("Root");

app.MapPost("/api/command", async (UserCommand command, IJarvisAI jarvis) =>
{
    var response = await jarvis.ProcessCommand(command);
    return Results.Ok(response);
})
.WithName("ProcessCommand");

app.MapPost("/api/query", async (dynamic input, IJarvisAI jarvis) =>
{
    string query = input.query ?? input.input ?? "";
    var response = await jarvis.AnalyzeAndRespond(query);
    return Results.Ok(new { response });
})
.WithName("Query");

app.MapGet("/api/status", async (IJarvisAI jarvis) =>
{
    var status = await jarvis.GetSystemStatus();
    return Results.Ok(status);
})
.WithName("GetStatus");

app.MapGet("/api/info", () =>
{
    return Results.Ok(new
    {
        system = "JARVIS - Just A Rather Very Intelligent System",
        version = "1.0.0",
        capabilities = new[]
        {
            "Voice Command Processing",
            "System Diagnostics",
            "Threat Assessment",
            "Navigation Control",
            "Armor Management",
            "Mission Planning"
        },
        status = "Operational"
    });
})
.WithName("SystemInfo");

app.MapPost("/api/start-shift", async (IJarvisAI jarvis) =>
{
    var command = new UserCommand { Input = "begin shift" };
    var response = await jarvis.ProcessCommand(command);
    return Results.Ok(response);
})
.WithName("StartShift");

app.MapPost("/api/end-shift", async (IJarvisAI jarvis) =>
{
    var command = new UserCommand { Input = "end shift" };
    var response = await jarvis.ProcessCommand(command);
    return Results.Ok(response);
})
.WithName("EndShift");

app.Run();

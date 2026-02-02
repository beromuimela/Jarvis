namespace Jarvis.Services;

using Jarvis.Models;
using System.Net.WebSockets;
using System.Text;
using System.Text.Json;

public class JarvisWebSocketService
{
    private readonly IJarvisAI _jarvisAI;
    private readonly ILogger<JarvisWebSocketService> _logger;

    public JarvisWebSocketService(IJarvisAI jarvisAI, ILogger<JarvisWebSocketService> logger)
    {
        _jarvisAI = jarvisAI;
        _logger = logger;
    }

    public async Task HandleConnection(WebSocket webSocket)
    {
        var buffer = new byte[1024 * 4];

        try
        {
            // Send greeting
            var greeting = new JarvisResponse
            {
                Message = "JARVIS online. Standing by for orders.",
                Tone = "formal",
                ConfidenceLevel = 100
            };

            await SendResponse(webSocket, greeting);

            while (webSocket.State == WebSocketState.Open)
            {
                var result = await webSocket.ReceiveAsync(
                    new ArraySegment<byte>(buffer),
                    CancellationToken.None);

                if (result.MessageType == WebSocketMessageType.Text)
                {
                    var message = Encoding.UTF8.GetString(buffer, 0, result.Count);
                    _logger.LogInformation($"Received command: {message}");

                    try
                    {
                        var command = JsonSerializer.Deserialize<UserCommand>(message);
                        if (command != null)
                        {
                            var response = await _jarvisAI.ProcessCommand(command);
                            await SendResponse(webSocket, response);
                        }
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError($"Error processing command: {ex.Message}");
                        var errorResponse = new JarvisResponse
                        {
                            Message = "I apologize, sir. I encountered an error processing that command.",
                            Tone = "formal",
                            ConfidenceLevel = 0
                        };
                        await SendResponse(webSocket, errorResponse);
                    }
                }
                else if (result.MessageType == WebSocketMessageType.Close)
                {
                    await webSocket.CloseAsync(
                        WebSocketCloseStatus.NormalClosure,
                        "Closing",
                        CancellationToken.None);
                }
            }
        }
        catch (Exception ex)
        {
            _logger.LogError($"WebSocket error: {ex.Message}");
        }
        finally
        {
            webSocket?.Dispose();
        }
    }

    private async Task SendResponse(WebSocket webSocket, JarvisResponse response)
    {
        var json = JsonSerializer.Serialize(response);
        var bytes = Encoding.UTF8.GetBytes(json);

        await webSocket.SendAsync(
            new ArraySegment<byte>(bytes),
            WebSocketMessageType.Text,
            true,
            CancellationToken.None);
    }
}

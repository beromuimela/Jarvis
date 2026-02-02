# JARVIS Quick Start Guide

## Run the Application

### Option 1: Visual Studio Code Terminal

1. Open the integrated terminal in VS Code
2. Navigate to the project:
   ```bash
   cd "c:\Users\muimelab\VSCode\Jarvis"
   ```
3. Run the application:
   ```bash
   dotnet run
   ```
4. Open your browser to `http://localhost:5000`

### Option 2: Command Line

```bash
cd c:\Users\muimelab\VSCode\Jarvis
dotnet build
dotnet run
```

## First Interaction

Once running, the interface shows:
- **Chat Area**: Where you type commands and see responses
- **Status Panel**: Real-time system information
- **Voice Button**: Microphone for voice commands
- **Quick Buttons**: Preset commands

## Try These Commands

1. **"Hello Jarvis"** - Greeting response
2. **"Suit up"** - Engage armor (watch status update)
3. **"System status"** - Get detailed system info
4. **"Stand down"** - Disengage armor
5. **"What is an arc reactor?"** - Knowledge base query

## Voice Commands

1. Click the 🎤 microphone button
2. Speak your command clearly
3. JARVIS will transcribe and respond

## API Testing

### Using cURL or Postman

Get System Status:
```bash
curl http://localhost:5000/api/status
```

Send a Command:
```bash
curl -X POST http://localhost:5000/api/command \
  -H "Content-Type: application/json" \
  -d "{\"input\":\"Suit up\"}"
```

Query Information:
```bash
curl -X POST http://localhost:5000/api/query \
  -H "Content-Type: application/json" \
  -d "{\"input\":\"Tell me about the arc reactor\"}"
```

## Key Features

✨ **Real-time Chat** - Instant responses to commands
🎤 **Voice Control** - Natural speech input
📊 **Live Dashboard** - System health monitoring
⚡ **Quick Actions** - One-click commands
🔌 **REST API** - Programmatic access
🔗 **WebSocket** - Real-time bidirectional communication

## Stopping the Application

- Press `Ctrl+C` in the terminal where it's running
- Or close the VS Code terminal

## Next Steps

- Explore the [README.md](README.md) for full documentation
- Check [Models/](Models/) for data structures
- Review [Services/](Services/) for AI logic
- Customize [wwwroot/index.html](wwwroot/index.html) for UI changes

## Common Issues

**"Cannot connect to localhost:5000"**
- Ensure the application finished starting (look for "Listening on...")
- Check if another app is using port 5000
- Try a different port: modify Program.cs

**Voice recognition not working**
- Check browser compatibility (Chrome, Edge, Safari)
- Grant microphone permissions when prompted
- Refresh the page

**CORS errors**
- Already configured to allow all origins
- Check browser console for details

---

**Enjoy!** 🚀⚡

*"At your service, sir."*

# JARVIS API Testing Examples

Test the JARVIS AI Assistant using cURL, PowerShell, or any HTTP client.

## Starting the Server

```bash
cd "c:\Users\muimelab\VSCode\Jarvis"
dotnet run
```

The server will listen on: `http://localhost:5000`

---

## Basic System Endpoints

### 1. Root/Health Check
```bash
curl http://localhost:5000/
```

Response:
```json
{
  "message": "JARVIS System Online",
  "version": "1.0.0",
  "status": "Ready"
}
```

### 2. System Information
```bash
curl http://localhost:5000/api/info
```

Response includes all JARVIS capabilities and version info.

### 3. Get Current System Status
```bash
curl http://localhost:5000/api/status
```

Response:
```json
{
  "systemName": "Iron Suit Mark LXXX+",
  "powerLevel": 100,
  "arcReactorOutput": 98,
  "isArmored": false,
  "componentHealth": {
    "Repulsor System": 98,
    "Flight Stabilizers": 100,
    "Arc Reactor": 98,
    "Communications": 100,
    "Weapons System": 95
  },
  "activeSystems": ["Core AI", "Surveillance", "Environmental Control", "Communications"]
}
```

---

## Processing Commands

### Basic Command Processing
```bash
curl -X POST http://localhost:5000/api/command \
  -H "Content-Type: application/json" \
  -d "{\"input\":\"Hello Jarvis\"}"
```

### Example Responses

**Greeting:**
```bash
curl -X POST http://localhost:5000/api/command \
  -H "Content-Type: application/json" \
  -d "{\"input\":\"Hello Jarvis\"}"
```

**Armor Engagement:**
```bash
curl -X POST http://localhost:5000/api/command \
  -H "Content-Type: application/json" \
  -d "{\"input\":\"Suit up\"}"
```

Response:
```json
{
  "message": "Commencing Iron Legion deployment. Armor assembly in progress. Engaging all weapons systems.",
  "tone": "urgent",
  "isExecutingCommand": true,
  "commandType": "ActivateSuit",
  "confidenceLevel": 100,
  "timestamp": "2025-02-02T10:30:00Z"
}
```

**Armor Disengagement:**
```bash
curl -X POST http://localhost:5000/api/command \
  -H "Content-Type: application/json" \
  -d "{\"input\":\"Stand down\"}"
```

**System Status Request:**
```bash
curl -X POST http://localhost:5000/api/command \
  -H "Content-Type: application/json" \
  -d "{\"input\":\"What is your status?\"}"
```

---

## Querying Knowledge Base

### Arc Reactor Information
```bash
curl -X POST http://localhost:5000/api/query \
  -H "Content-Type: application/json" \
  -d "{\"input\":\"Tell me about the arc reactor\"}"
```

### Repulsor System
```bash
curl -X POST http://localhost:5000/api/query \
  -H "Content-Type: application/json" \
  -d "{\"input\":\"What are repulsors?\"}"
```

### Flight Capabilities
```bash
curl -X POST http://localhost:5000/api/query \
  -H "Content-Type: application/json" \
  -d "{\"input\":\"Explain flight capabilities\"}"
```

---

## Direct Suit Control

### Engage Armor
```bash
curl -X POST http://localhost:5000/api/engage
```

### Disengage Armor
```bash
curl -X POST http://localhost:5000/api/disengage
```

---

## PowerShell Examples

### Send Command with PowerShell
```powershell
$body = @{
    input = "Suit up"
} | ConvertTo-Json

Invoke-RestMethod -Uri "http://localhost:5000/api/command" `
  -Method Post `
  -ContentType "application/json" `
  -Body $body
```

### Get Status with PowerShell
```powershell
Invoke-RestMethod -Uri "http://localhost:5000/api/status" `
  -Method Get | ConvertTo-Json -Depth 10
```

### Loop Through Test Commands
```powershell
$commands = @("Hello", "System status", "Suit up", "Stand down")

foreach ($cmd in $commands) {
    Write-Host "Sending: $cmd"
    
    $body = @{ input = $cmd } | ConvertTo-Json
    $response = Invoke-RestMethod -Uri "http://localhost:5000/api/command" `
        -Method Post `
        -ContentType "application/json" `
        -Body $body
    
    Write-Host "Response: $($response.message)" -ForegroundColor Cyan
    Write-Host "---"
    Start-Sleep -Seconds 1
}
```

---

## JavaScript/Fetch Examples

### Basic Command via Fetch
```javascript
const response = await fetch('http://localhost:5000/api/command', {
  method: 'POST',
  headers: { 'Content-Type': 'application/json' },
  body: JSON.stringify({ input: 'Hello Jarvis' })
});

const data = await response.json();
console.log(data.message);
```

### WebSocket Connection
```javascript
const ws = new WebSocket('ws://localhost:5000/ws');

ws.onopen = () => {
  console.log('Connected to JARVIS');
  
  ws.send(JSON.stringify({
    input: 'Status report',
    timestamp: new Date().toISOString()
  }));
};

ws.onmessage = (event) => {
  const response = JSON.parse(event.data);
  console.log('JARVIS:', response.message);
};

ws.onerror = (error) => console.error('WebSocket error:', error);
ws.onclose = () => console.log('Disconnected from JARVIS');
```

---

## Test Scenarios

### Scenario 1: Mission Start
```bash
# Check status
curl http://localhost:5000/api/status

# Greet JARVIS
curl -X POST http://localhost:5000/api/command \
  -H "Content-Type: application/json" \
  -d "{\"input\":\"Hello Jarvis\"}"

# Engage armor
curl -X POST http://localhost:5000/api/engage

# Check status again
curl http://localhost:5000/api/status
```

### Scenario 2: Knowledge Inquiry
```bash
curl -X POST http://localhost:5000/api/query \
  -H "Content-Type: application/json" \
  -d "{\"input\":\"Tell me about Stark Industries\"}"
```

### Scenario 3: Power Management
```bash
curl -X POST http://localhost:5000/api/command \
  -H "Content-Type: application/json" \
  -d "{\"input\":\"Power down\"}"

curl http://localhost:5000/api/status
```

---

## Response Tone Types

JARVIS responds with different tones:

- **formal**: Professional, standard responses
- **witty**: Humorous, personality-driven
- **urgent**: High-priority, action-oriented
- **friendly**: Warm, helpful tone

Check the `tone` field in responses to see personality variation.

---

## Confidence Levels

Responses include a `confidenceLevel` (0-100):
- 90-100: JARVIS fully understands the command
- 70-89: Good understanding with minor uncertainty
- 50-69: Partial understanding, may request clarification
- 0-49: Low confidence, likely to ask for rephrase

---

## Common Test Commands

| Command | Expected Type | Response |
|---------|---------------|----------|
| Hello | Greeting | "Good morning/afternoon/evening, sir..." |
| Status | Diagnostic | System health report |
| Suit up | Action | "Commencing deployment..." |
| Stand down | Action | "Standing down..." |
| Arc reactor | Query | Knowledge base response |
| Thank you | Appreciation | Formal appreciation response |
| Shutdown | Command | System shutdown message |

---

## Performance Testing

### Load Testing with PowerShell
```powershell
# Send 100 rapid commands
1..100 | ForEach-Object {
    $body = @{ input = "Status" } | ConvertTo-Json
    Measure-Command {
        Invoke-RestMethod -Uri "http://localhost:5000/api/command" `
            -Method Post `
            -ContentType "application/json" `
            -Body $body | Out-Null
    }
} | Measure-Object -Property TotalMilliseconds -Average
```

---

## Notes

- All endpoints are CORS-enabled for cross-origin requests
- WebSocket endpoint is at `ws://localhost:5000/ws`
- Commands are case-insensitive
- System state persists during the session
- Armor state affects other system behaviors

---

*"Standing by for commands, sir."*

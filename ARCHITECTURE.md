# JARVIS System Architecture

## System Architecture Diagram

```
┌─────────────────────────────────────────────────────────────────┐
│                        CLIENT LAYER                             │
│  ┌──────────────────────────────────────────────────────────┐   │
│  │              Web Browser (index.html)                    │   │
│  │  ┌────────────────┐  ┌─────────────┐  ┌──────────────┐  │   │
│  │  │  Chat Panel    │  │   Status    │  │ Quick Cmds   │  │   │
│  │  │  - Messages    │  │   Panel     │  │ - Suit up    │  │   │
│  │  │  - Input Box   │  │ - Power lvl │  │ - Status     │  │   │
│  │  │  - Send Btn    │  │ - Armor     │  │ - Stand down │  │   │
│  │  │  - Voice Btn   │  │ - Systems   │  └──────────────┘  │   │
│  │  └────────────────┘  └─────────────┘                     │   │
│  │        ↓Speech Recognition API                            │   │
│  └──────────────────────────────────────────────────────────┘   │
│                            ↓                                     │
│              REST API / WebSocket / Fetch                        │
│                            ↓                                     │
└─────────────────────────────────────────────────────────────────┘
                             ↓
        ┌────────────────────────────────────────────┐
        │      ASP.NET CORE 9.0 SERVER LAYER         │
        │                                            │
        │  ┌──────────────────────────────────────┐  │
        │  │      API Endpoints (Program.cs)      │  │
        │  │  - POST /api/command                 │  │
        │  │  - POST /api/query                   │  │
        │  │  - GET  /api/status                  │  │
        │  │  - GET  /api/info                    │  │
        │  │  - POST /api/engage                  │  │
        │  │  - POST /api/disengage               │  │
        │  │  - WS   /ws (WebSocket)              │  │
        │  └──────────────────────────────────────┘  │
        │                    ↓                        │
        │  ┌──────────────────────────────────────┐  │
        │  │      Service Layer                   │  │
        │  │                                      │  │
        │  │  ┌────────────────────────────────┐  │  │
        │  │  │  JarvisAIService               │  │  │
        │  │  │  ├─ ProcessCommand()           │  │  │
        │  │  │  ├─ AnalyzeAndRespond()        │  │  │
        │  │  │  ├─ AnalyzeCommand()           │  │  │
        │  │  │  ├─ GetWittingResponse()       │  │  │
        │  │  │  ├─ GetDefaultResponse()       │  │  │
        │  │  │  ├─ GetSystemStatus()          │  │  │
        │  │  │  ├─ InitializeKnowledgeBase()  │  │  │
        │  │  │  └─ InitializeSystemStatus()   │  │  │
        │  │  └────────────────────────────────┘  │  │
        │  │                                      │  │
        │  │  ┌────────────────────────────────┐  │  │
        │  │  │  JarvisWebSocketService        │  │  │
        │  │  │  ├─ HandleConnection()         │  │  │
        │  │  │  └─ SendResponse()             │  │  │
        │  │  └────────────────────────────────┘  │  │
        │  │                                      │  │
        │  │  ┌────────────────────────────────┐  │  │
        │  │  │  CommandHandlers               │  │  │
        │  │  │  ├─ SystemCommandHandler       │  │  │
        │  │  │  ├─ DefenseCommandHandler      │  │  │
        │  │  │  └─ NavigationCommandHandler   │  │  │
        │  │  └────────────────────────────────┘  │  │
        │  └──────────────────────────────────────┘  │
        │                    ↓                        │
        │  ┌──────────────────────────────────────┐  │
        │  │      Data Model Layer                │  │
        │  │                                      │  │
        │  │  ┌────────────┐  ┌──────────────┐   │  │
        │  │  │UserCommand │  │JarvisResponse│   │  │
        │  │  │- Input     │  │- Message     │   │  │
        │  │  │- Timestamp │  │- Tone        │   │  │
        │  │  │- Context   │  │- Confidence  │   │  │
        │  │  └────────────┘  └──────────────┘   │  │
        │  │                                      │  │
        │  │  ┌────────────────────────────────┐  │  │
        │  │  │  SystemStatus                  │  │  │
        │  │  │  - PowerLevel                  │  │  │
        │  │  │  - ComponentHealth[]           │  │  │
        │  │  │  - ActiveSystems[]             │  │  │
        │  │  │  - IsArmored                   │  │  │
        │  │  │  - ArcReactorOutput            │  │  │
        │  │  └────────────────────────────────┘  │  │
        │  └──────────────────────────────────────┘  │
        │                                            │
        │  Configuration (appsettings.json)          │
        │  Logging & Dependency Injection            │
        │  CORS Support                              │
        └────────────────────────────────────────────┘
                             ↓
        ┌────────────────────────────────────────────┐
        │      In-Memory State Management             │
        │  ┌─────────────────────────────────────┐   │
        │  │  SystemStatus Instance              │   │
        │  │  - Tracks all component states      │   │
        │  │  - Updates on command execution     │   │
        │  │  - Persists during session          │   │
        │  └─────────────────────────────────────┘   │
        │                                            │
        │  ┌─────────────────────────────────────┐   │
        │  │  Knowledge Base (Dictionary)        │   │
        │  │  - Pre-loaded AI facts              │   │
        │  │  - Responds to information queries  │   │
        │  └─────────────────────────────────────┘   │
        └────────────────────────────────────────────┘
```

## Data Flow Diagram

```
User Input (Text or Voice)
        ↓
    [Browser]
        ↓
  REST API / WebSocket
        ↓
  [API Endpoint Handler]
        ↓
  [JarvisAIService.ProcessCommand()]
        ↓
    ┌─────────────────────────────────────────┐
    │  Command Analysis                       │
    │  1. Convert to lowercase                │
    │  2. Check for system commands           │
    │  3. Check for personality triggers      │
    │  4. Check knowledge base                │
    │  5. Generate default response           │
    └─────────────────────────────────────────┘
        ↓
    [SystemStatus Update] (if command execution)
        ↓
  [Generate JarvisResponse]
        ├─ Message: Contextual response
        ├─ Tone: formal/witty/urgent/friendly
        ├─ IsExecutingCommand: true/false
        ├─ CommandType: Specific type
        ├─ Confidence: 0-100%
        └─ Timestamp: UTC time
        ↓
  Return to Client
        ↓
  [Browser Updates UI]
        ├─ Add message to chat
        ├─ Update system status
        ├─ Refresh armor status
        └─ Animate new content
```

## Component Interactions

```
┌─────────────────────────────────────────────────────────────────┐
│                     Web Browser                                 │
│  index.html (450 lines)                                         │
│  - UI Layout                                                    │
│  - Event Listeners                                              │
│  - Chat Management                                              │
│  - Voice Recognition                                            │
│  - Status Updates                                               │
└─────────────────────────────────────────────────────────────────┘
                    ↑↓ HTTP/WebSocket
┌─────────────────────────────────────────────────────────────────┐
│                    ASP.NET Core Application                      │
│  Program.cs (120 lines)                                         │
│  - Routing Configuration                                        │
│  - Middleware Pipeline                                          │
│  - Dependency Injection                                         │
│  - CORS Setup                                                   │
└─────────────────────────────────────────────────────────────────┘
                           ↓
┌─────────────────────────────────────────────────────────────────┐
│                   Service Layer                                 │
│                                                                 │
│  JarvisAIService (250 lines)                                    │
│  - Natural Language Processing                                  │
│  - Command Recognition                                          │
│  - Response Generation                                          │
│  - Knowledge Base Lookup                                        │
│  ↓                                                              │
│  SystemStatus (In-Memory)                                       │
│  - Power Management                                             │
│  - Component Health                                             │
│  - Armor State                                                  │
│  - Active Systems                                               │
│                                                                 │
│  JarvisWebSocketService (60 lines)                              │
│  - WebSocket Connection Management                              │
│  - Bi-directional Communication                                 │
│  - Message Serialization                                        │
│                                                                 │
│  CommandHandlers (Multiple)                                     │
│  - System Commands                                              │
│  - Defense Commands                                             │
│  - Navigation Commands                                          │
└─────────────────────────────────────────────────────────────────┘
                           ↓
┌─────────────────────────────────────────────────────────────────┐
│                    Models (Data Structures)                      │
│  UserCommand.cs - User input representation                     │
│  JarvisResponse.cs - AI response format                         │
│  SystemStatus.cs - System state representation                  │
└─────────────────────────────────────────────────────────────────┘
```

## Request/Response Cycle

```
┌─────────────────────────────────────────────────────────────────┐
│                  CLIENT REQUEST                                 │
│  ┌───────────────────────────────────────────────────────────┐  │
│  │ POST /api/command                                         │  │
│  │ {                                                         │  │
│  │   "input": "Suit up",                                     │  │
│  │   "timestamp": "2025-02-02T10:30:00Z",                    │  │
│  │   "context": null                                         │  │
│  │ }                                                         │  │
│  └───────────────────────────────────────────────────────────┘  │
└─────────────────────────────────────────────────────────────────┘
                           ↓
            [Received by API Endpoint Handler]
                           ↓
            [Pass to IJarvisAI.ProcessCommand()]
                           ↓
         [JarvisAIService analyzes "suit up"]
                           ↓
         [Finds match in AnalyzeCommand logic]
                           ↓
         [Updates SystemStatus.IsArmored = true]
                           ↓
         [Generates JarvisResponse with:]
         - Message: "Commencing Iron Legion..."
         - Tone: "urgent"
         - CommandType: "ActivateSuit"
         - ConfidenceLevel: 100
                           ↓
┌─────────────────────────────────────────────────────────────────┐
│                  SERVER RESPONSE                                │
│  ┌───────────────────────────────────────────────────────────┐  │
│  │ 200 OK                                                    │  │
│  │ {                                                         │  │
│  │   "message": "Commencing Iron Legion deployment...",      │  │
│  │   "tone": "urgent",                                       │  │
│  │   "isExecutingCommand": true,                             │  │
│  │   "commandType": "ActivateSuit",                          │  │
│  │   "timestamp": "2025-02-02T10:30:01Z",                    │  │
│  │   "confidenceLevel": 100                                  │  │
│  │ }                                                         │  │
│  └───────────────────────────────────────────────────────────┘  │
└─────────────────────────────────────────────────────────────────┘
                           ↓
           [Browser receives and parses JSON]
                           ↓
           [Adds message to chat history]
                           ↓
           [Updates status panel:]
           - Armor Status: ENGAGED
           - Armor class: "engaged"
                           ↓
           [User sees response immediately]
```

## Knowledge Base Structure

```
┌─────────────────────────────────────────────────────────────┐
│              KNOWLEDGE BASE (Dictionary)                    │
│                                                             │
│  Key: "arc reactor"                                         │
│  Value: "The Arc Reactor provides unlimited clean energy..." │
│                                                             │
│  Key: "repulsor"                                            │
│  Value: "Repulsor technology allows for directed energy..." │
│                                                             │
│  Key: "flight"                                              │
│  Value: "Flight capabilities enabled through..."           │
│                                                             │
│  Key: "mission"                                             │
│  Value: "I am equipped to provide tactical analysis..."    │
│                                                             │
│  Key: "suit"                                                │
│  Value: "The Iron Suit is a remarkable feat..."            │
│                                                             │
│  Key: "stark"                                               │
│  Value: "Mr. Stark is an exceptional individual..."        │
│                                                             │
│  Key: "avengers"                                            │
│  Value: "The Avengers are a formidable team..."            │
│                                                             │
└─────────────────────────────────────────────────────────────┘
```

## System State Model

```
┌──────────────────────────────────────────────┐
│          SystemStatus Instance               │
├──────────────────────────────────────────────┤
│  SystemName: "Iron Suit Mark LXXX+"          │
│  PowerLevel: 100 (0-100%)                    │
│  ArcReactorOutput: 98 (0-100%)               │
│  IsArmored: false → true (binary)            │
│                                              │
│  ComponentHealth: Dictionary<string, int>    │
│  ├─ "Repulsor System": 98                    │
│  ├─ "Flight Stabilizers": 100                │
│  ├─ "Arc Reactor": 98                        │
│  ├─ "Communications": 100                    │
│  └─ "Weapons System": 95                     │
│                                              │
│  ActiveSystems: List<string>                 │
│  ├─ "Core AI"                                │
│  ├─ "Surveillance"                           │
│  ├─ "Environmental Control"                  │
│  └─ "Communications"                         │
│                                              │
│  LastStatusUpdate: DateTime.UtcNow           │
└──────────────────────────────────────────────┘
```

---

*This architecture enables a scalable, maintainable AI assistant system with clear separation of concerns and easy extensibility.*

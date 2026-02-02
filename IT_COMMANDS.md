# IT Support Assistant - Quick Command Reference

## 🚀 Get Started

```powershell
cd "c:\Users\muimelab\VSCode\Jarvis"
dotnet run
```

Open: `http://localhost:5000`

---

## 📋 Shift Management Commands

| Command | Response | Action |
|---------|----------|--------|
| "Start shift" | Beginning shift... | Starts on-duty status |
| "Begin shift" | Beginning shift... | Alternative start |
| "End shift" | Concluding shift... | Ends on-duty status |
| "Finish work" | Concluding shift... | Alternative end |

---

## 📊 Status & Workload Commands

| Command | Response | Shows |
|---------|----------|-------|
| "Status" | Full report | Workload, response score, tasks |
| "How are you?" | System check | Current status overview |
| "Workload status" | Workload info | Current workload level |
| "Workload down" | Reducing workload | Decreases workload priority |

---

## 🔧 IT Support Knowledge Commands

### Tickets & Incidents
- "Tell me about tickets" → Ticket management info
- "What is an incident?" → Incident definition & handling
- "Explain SLA" → Service Level Agreement details

### User & Access Management
- "Password reset" → Password management procedures
- "Access requests" → Access management info
- "What is onboarding?" → User setup procedures

### Tools & Support
- "Email support" → Email troubleshooting
- "Network issues" → Network connectivity help
- "Remote support" → Remote assistance methods

---

## 💡 Example Interactions

### Morning Start
```
You: "Start shift"
Assistant: "Beginning daily IT support shift. All systems ready. Let's help our users today."
```

### Check Workload
```
You: "Status"
Assistant: "Workload Level: 100%, Response Score: 95%, Tasks: 5 active..."
```

### Get Help Info
```
You: "Tell me about tickets"
Assistant: "A support ticket is a formal request from a user for technical assistance..."
```

### End of Day
```
You: "End shift"
Assistant: "Concluding IT support shift. Great work today. Tickets resolved and systems stable."
```

---

## 🎤 Voice Commands

Click microphone button and speak:
- "Start shift"
- "Workload status"
- "Tell me about password resets"
- "What is SLA?"
- "End shift"

---

## 📈 Monitored Metrics

| Metric | Current Value | What It Means |
|--------|---------------|---------------|
| Workload Level | 100% | Support queue capacity |
| Response Time Score | 95% | Ticket response quality |
| User Onboarding | 92% | Onboarding completion |
| Ticket Resolution | 88% | Resolution success rate |
| Password Resets | 95% | Reset handling rate |
| Email Support | 90% | Email issue resolution |
| Access Requests | 85% | Access approval rate |

---

## ⚙️ Daily Tasks

Your system tracks 5 primary tasks:

1. **Monitor Support Queue**
   - Watch for new tickets
   - Prioritize by urgency/impact
   
2. **Respond to User Tickets**
   - Primary support activity
   - Track in system

3. **Manage Access Requests**
   - Process permission requests
   - Coordinate approvals

4. **Update Documentation**
   - Keep KB current
   - Document solutions

5. **Provide Remote Support**
   - Use remote tools
   - Troubleshoot issues

---

## 🔌 API Endpoints (for developers)

```
GET  /                         Health check
GET  /api/info                 System info
GET  /api/status               Current status
POST /api/command              Send command
POST /api/query                Search knowledge base
POST /api/start-shift          Begin shift
POST /api/end-shift            End shift
WS   /ws                       WebSocket connection
```

Example API call:
```bash
curl -X POST http://localhost:5000/api/command \
  -H "Content-Type: application/json" \
  -d '{"input":"Start shift"}'
```

---

## 🎯 Daily Workflow

```
8:00 AM   → "Start shift"         (Begin support duties)
         → "Status"               (Check metrics)
         ↓
         → Respond to tickets     (Type or voice commands)
         → Monitor queue          (Ask about workload)
         ↓
Throughout Day:
         → Ask IT knowledge questions
         → Track task completion
         ↓
5:00 PM   → "End shift"           (Conclude duties)
         → "Status"               (Final metrics)
```

---

## 🆘 Troubleshooting

**Assistant not responding?**
- Check if server is running
- Look for "Listening on http://localhost:5000" in terminal

**Voice not working?**
- Use Chrome, Edge, or Safari
- Grant microphone permissions
- Try typing instead

**Commands not recognized?**
- Commands are case-insensitive
- Use partial keywords (e.g., "shift" triggers shift commands)
- Try similar phrasing

---

## 📱 UI Dashboard

### Left Panel (Chat)
- Type commands here
- See AI responses
- View conversation history

### Right Panel (Status)
- **Shift Status**: On Duty / Off Duty
- **Workload Level**: 0-100% meter
- **Response Score**: Quality metric
- **Quick Buttons**: Start/Check/End shift

---

## 🎓 Tips & Tricks

1. **Use voice** for hands-free support tickets
2. **Check status** regularly to monitor metrics
3. **Ask questions** about IT procedures
4. **Start/end shifts** to track work hours
5. **Monitor workload** to stay on top of queue

---

## 📞 Common Scenarios

### Scenario 1: Morning Routine
```
"Start shift" → Monitor support queue → Check workload status
```

### Scenario 2: Help User
```
"What is SLA?" (learn SLA) → Respond to ticket → Track in system
```

### Scenario 3: End of Day
```
"End shift" → Check final status → See metrics
```

### Scenario 4: Specific Help
```
"Password reset" → "Access request" → "Network issues"
(Get info on specific topics)
```

---

## 💼 For IT Support Specialists

This system helps you:
- ✅ Track daily tasks
- ✅ Monitor workload
- ✅ Access support knowledge
- ✅ Log shift times
- ✅ Measure response quality
- ✅ Manage priorities
- ✅ Document procedures

---

## 🚀 Ready?

```powershell
dotnet run
# Then visit http://localhost:5000
```

Type your first command:
```
"Start shift"
```

Welcome to your IT Support Assistant! 📋

---

**Quick Links**
- Full Docs: [IT_SUPPORT_UPDATE.md](IT_SUPPORT_UPDATE.md)
- Setup: [FIRST_5_MINUTES.md](FIRST_5_MINUTES.md)
- Extended: [README.md](README.md)

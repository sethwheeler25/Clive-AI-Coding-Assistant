# Quick Start Guide

## Running the Application

You have **two projects** that need to run simultaneously:

### 1. Backend API (Coding Assistant - .NET 8)
**Port:** https://localhost:7200 and http://localhost:5219

**To Start:**
```powershell
cd "Coding Assistant"
dotnet run
```

**Or** in Visual Studio:
- Right-click the "Coding Assistant" project
- Select "Debug" > "Start New Instance"
- Make sure the "https" profile is selected (port 7200)

### 2. Frontend (clive - React + Vite)
**Port:** http://localhost:61287

**To Start:**
```powershell
cd clive
npm run dev
```

## Prerequisites

Before starting, ensure:

1. **Ollama is running** with the model installed:
   ```powershell
   ollama pull gemma3:4b
   ollama serve
   ```

2. **Backend is running** on https://localhost:7200
   - You should see: "Now listening on: https://localhost:7200"

3. **Frontend is running** on http://localhost:61287
   - You should see: "Local: http://localhost:61287"

## Troubleshooting

### Error: ECONNREFUSED
**Problem:** Backend server is not running  
**Solution:** Start the backend first (step 1 above)

### Error: Ollama service not available
**Problem:** Ollama is not running or model not installed  
**Solution:**
```powershell
# Check if Ollama is running
ollama list

# Start Ollama (usually runs automatically)
ollama serve

# Install the model if needed
ollama pull gemma3:4b
```

### Backend won't start
**Problem:** Port 7200 or 5219 already in use  
**Solution:** 
- Stop any other processes using these ports
- Or change ports in `Coding Assistant\Properties\launchSettings.json`

## Testing the Connection

1. Start backend first
2. Start frontend second
3. Open browser to http://localhost:61287
4. Click the "Health" button - should show "healthy"
5. Paste some code and click "Analyze"

## Architecture

```
Browser (http://localhost:61287)
    ↓
Vite Dev Server + React Frontend
    ↓ (proxy /api requests)
.NET Backend API (https://localhost:7200)
    ↓
Ollama Service (http://localhost:11434)
    ↓
Gemma 3.2:4b Model
```

## Current Status

✅ Backend code fixed (JSON serialization, CORS, error handling)  
⚠️ **Backend needs to be started manually**  
⚠️ Frontend expects backend on https://localhost:7200

# Quick Start Guide

## Step 1: Install Ollama

1. Download Ollama from https://ollama.ai
2. Install it on your system
3. Verify installation: `ollama --version`

## Step 2: Pull the Gemma 3.2:4b Model

Open a terminal and run:

```bash
ollama pull gemma3:4b
```

This will download the model (approximately 2.9GB).

## Step 3: Verify Ollama is Running

```bash
# Check if Ollama is running
curl http://localhost:11434

# List installed models
ollama list
```

## Step 4: Run the Application

In Visual Studio:
- Press **F5** to run with debugging
- Or press **Ctrl+F5** to run without debugging

Or from command line:
```bash
cd "Coding Assistant"
dotnet run
```

The API will start at:
- HTTP: http://localhost:5219
- HTTPS: https://localhost:7200
- Swagger UI: http://localhost:5219/swagger

## Step 5: Test the API

### Option 1: Use Swagger UI
1. Navigate to http://localhost:5219/swagger
2. Try the `/api/CodeAssistant/health` endpoint first
3. Expand any endpoint and click "Try it out"

### Option 2: Use the .http File
1. Open `test-requests.http` in Visual Studio
2. Click the "Send Request" button above any request

### Option 3: Use cURL

```bash
# Check health
curl http://localhost:5219/api/CodeAssistant/health

# Analyze code
curl -X POST http://localhost:5219/api/CodeAssistant/analyze ^
  -H "Content-Type: application/json" ^
  -d "{\"code\":\"public void Test() { var x = null; x.ToString(); }\",\"language\":\"csharp\",\"analysisType\":\"bugs\"}"
```

## Example Requests

### Code Analysis
```json
POST /api/CodeAssistant/analyze
{
  "code": "public void MyMethod() { /* your code */ }",
  "language": "csharp",
  "analysisType": "review"
}
```

### Code Generation
```json
POST /api/CodeAssistant/generate
{
  "description": "Create a singleton logger class",
  "language": "csharp"
}
```

### Code Refactoring
```json
POST /api/CodeAssistant/refactor
{
  "code": "public void OldCode() { /* code to refactor */ }",
  "language": "csharp",
  "instructions": "Apply SOLID principles"
}
```

### Code Explanation
```json
POST /api/CodeAssistant/explain
{
  "code": "var result = items.Where(x => x.IsActive);",
  "language": "csharp"
}
```

## Troubleshooting

### "Ollama service is not available"
- Ensure Ollama is installed and running
- Check if you can access http://localhost:11434
- Restart Ollama: `ollama serve`

### "Model not found"
- Pull the model: `ollama pull gemma3:4b`
- Verify with: `ollama list`

### Slow responses
- First request loads the model into memory (takes longer)
- Subsequent requests are faster
- Ensure you have sufficient RAM (at least 8GB recommended)

## Next Steps

1. Try different analysis types: `review`, `bugs`, `performance`, `security`
2. Experiment with different programming languages
3. Generate code for common patterns
4. Use the refactoring endpoint to improve existing code
5. Check the README.md for advanced usage and customization

## Tips

- The model responds better with clear, specific prompts
- Include context in generation requests for better results
- Use lower temperatures (0.3) for analysis, higher (0.7) for generation
- The first request may take 10-30 seconds as the model loads
- Keep code snippets focused for better analysis results

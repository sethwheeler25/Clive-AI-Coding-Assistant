# Code Assistant - Ollama Integration

A .NET 8 Web API application that integrates with Ollama's Gemma 3.2:4b model for AI-powered code analysis and generation.

## Prerequisites

1. **.NET 8 SDK** - Already installed
2. **Ollama** - Install from [https://ollama.ai](https://ollama.ai)
3. **Gemma 3.2:4b Model** - Pull the model using Ollama

## Setup Instructions

### 1. Install Ollama

Download and install Ollama for your operating system from https://ollama.ai

### 2. Pull the Gemma 3.2:4b Model

Open a terminal and run:

```bash
ollama pull gemma3:4b
```

### 3. Verify Ollama is Running

```bash
ollama list
```

You should see `gemma3:4b` in the list of models.

### 4. Configure the Application

The application is configured in `appsettings.json`:

```json
{
  "Ollama": {
    "BaseUrl": "http://localhost:11434",
    "DefaultModel": "gemma3:4b"
  }
}
```

You can change the `BaseUrl` if Ollama is running on a different port or host.

### 5. Run the Application

```bash
dotnet run
```

Or press F5 in Visual Studio.

## API Endpoints

### 1. Code Analysis
**POST** `/api/CodeAssistant/analyze`

Analyzes code for bugs, performance issues, security vulnerabilities, or general review.

**Request Body:**
```json
{
  "code": "public void MyMethod() { var x = null; x.ToString(); }",
  "language": "csharp",
  "analysisType": "bugs"
}
```

**Analysis Types:** `review`, `bugs`, `performance`, `security`

### 2. Code Generation
**POST** `/api/CodeAssistant/generate`

Generates code based on a description.

**Request Body:**
```json
{
  "description": "Create a service that reads and writes JSON files",
  "language": "csharp",
  "context": "Use async/await and proper error handling"
}
```

### 3. Code Refactoring
**POST** `/api/CodeAssistant/refactor`

Refactors existing code based on instructions.

**Request Body:**
```json
{
  "code": "public void DoSomething() { /* code */ }",
  "language": "csharp",
  "instructions": "Apply SOLID principles and add dependency injection"
}
```

### 4. Code Explanation
**POST** `/api/CodeAssistant/explain`

Explains what code does in detail.

**Request Body:**
```json
{
  "code": "var result = items.Where(x => x.IsActive).Select(x => x.Name);",
  "language": "csharp"
}
```

### 5. Health Check
**GET** `/api/CodeAssistant/health`

Checks if Ollama service is running.

**Response:**
```json
{
  "status": "healthy",
  "message": "Ollama service is running"
}
```

### 6. Available Models
**GET** `/api/CodeAssistant/models`

Lists all available Ollama models.

**Response:**
```json
[
  "gemma3:4b",
  "llama2:7b",
  "codellama:latest"
]
```

## Example Usage with cURL

### Analyze Code
```bash
curl -X POST http://localhost:5000/api/CodeAssistant/analyze \
  -H "Content-Type: application/json" \
  -d "{\"code\":\"public void Test() { var x = null; x.ToString(); }\",\"language\":\"csharp\",\"analysisType\":\"bugs\"}"
```

### Generate Code
```bash
curl -X POST http://localhost:5000/api/CodeAssistant/generate \
  -H "Content-Type: application/json" \
  -d "{\"description\":\"Create a simple calculator class with add, subtract, multiply, divide methods\",\"language\":\"csharp\"}"
```

### Check Health
```bash
curl http://localhost:5000/api/CodeAssistant/health
```

## Example Usage with C# HttpClient

```csharp
using System.Net.Http.Json;

var client = new HttpClient { BaseAddress = new Uri("http://localhost:5000") };

var request = new CodeAnalysisRequest
{
    Code = "public void MyMethod() { Console.WriteLine(\"Hello\"); }",
    Language = "csharp",
    AnalysisType = "review"
};

var response = await client.PostAsJsonAsync("/api/CodeAssistant/analyze", request);
var result = await response.Content.ReadFromJsonAsync<CodeAnalysisResponse>();

Console.WriteLine(result.Analysis);
```

## Supported Languages

The application can work with any programming language, but is optimized for:
- C#
- JavaScript/TypeScript
- Python
- Java
- C++
- Go

## Configuration Options

### Ollama Options

You can customize the LLM behavior in the service layer:

- **Temperature**: Controls randomness (0.0 - 1.0)
  - Lower (0.3): More focused, deterministic (good for analysis)
  - Higher (0.7): More creative (good for generation)

- **NumPredict**: Maximum tokens to generate (default: 2048-3000)

- **TopK**: Limits vocabulary consideration (default: 40)

- **TopP**: Nucleus sampling parameter (default: 0.9)

## Troubleshooting

### Ollama Not Available
- Ensure Ollama is installed and running
- Check if `http://localhost:11434` is accessible
- Verify the model is pulled: `ollama list`

### Slow Response Times
- The first request may be slower as the model loads into memory
- Consider using a smaller model if needed
- Check your system resources (RAM, CPU)

### Model Not Found
- Pull the model: `ollama pull gemma3:4b`
- Check available models: `ollama list`
- Update `appsettings.json` if using a different model

## Architecture

```
├── Controllers/
│   └── CodeAssistantController.cs    # API endpoints
├── Services/
│   ├── IOllamaService.cs             # Ollama API interface
│   ├── OllamaService.cs              # Ollama API implementation
│   ├── ICodeAnalysisService.cs       # Code analysis interface
│   └── CodeAnalysisService.cs        # Code analysis implementation
├── Models/
│   ├── OllamaRequest.cs              # Ollama API models
│   ├── OllamaResponse.cs
│   ├── CodeAnalysisRequest.cs        # Application models
│   └── CodeAnalysisResponse.cs
└── Program.cs                         # Application entry point
```

## Future Enhancements

- Add streaming support for real-time responses
- Implement code completion and suggestions
- Add support for multi-file analysis
- Create a simple web UI for easier interaction
- Add caching for repeated requests
- Support for custom prompt templates
- Integration with code repositories (GitHub, Azure DevOps)

## License

This project is for educational and development purposes.

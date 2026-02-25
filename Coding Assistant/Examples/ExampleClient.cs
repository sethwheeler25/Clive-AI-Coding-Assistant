using System.Net.Http.Json;
using System.Text.Json;

namespace Coding_Assistant.Examples;

public class ExampleClient
{
    private readonly HttpClient _httpClient;

    public ExampleClient(string baseUrl = "http://localhost:5219")
    {
        _httpClient = new HttpClient { BaseAddress = new Uri(baseUrl) };
    }

    public async Task RunExamplesAsync()
    {
        Console.WriteLine("=== Code Assistant Examples ===\n");

        await CheckHealthAsync();
        await ListModelsAsync();
        await AnalyzeCodeExample();
        await GenerateCodeExample();
        await RefactorCodeExample();
        await ExplainCodeExample();
    }

    private async Task CheckHealthAsync()
    {
        Console.WriteLine("1. Checking Ollama health...");
        try
        {
            var response = await _httpClient.GetFromJsonAsync<JsonElement>("/api/CodeAssistant/health");
            Console.WriteLine($"   Status: {response.GetProperty("status").GetString()}");
            Console.WriteLine($"   Message: {response.GetProperty("message").GetString()}\n");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"   Error: {ex.Message}\n");
        }
    }

    private async Task ListModelsAsync()
    {
        Console.WriteLine("2. Fetching available models...");
        try
        {
            var models = await _httpClient.GetFromJsonAsync<List<string>>("/api/CodeAssistant/models");
            Console.WriteLine($"   Available models: {string.Join(", ", models ?? new List<string>())}\n");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"   Error: {ex.Message}\n");
        }
    }

    private async Task AnalyzeCodeExample()
    {
        Console.WriteLine("3. Analyzing code for bugs...");
        var request = new
        {
            code = @"public void ProcessUser(User user) {
    var name = user.Name.ToUpper();
    Console.WriteLine(name);
}",
            language = "csharp",
            analysisType = "bugs"
        };

        try
        {
            var response = await _httpClient.PostAsJsonAsync("/api/CodeAssistant/analyze", request);
            var result = await response.Content.ReadFromJsonAsync<JsonElement>();
            Console.WriteLine($"   Analysis: {result.GetProperty("analysis").GetString()?[..200]}...");
            Console.WriteLine($"   Processing Time: {result.GetProperty("processingTimeMs").GetInt64()}ms\n");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"   Error: {ex.Message}\n");
        }
    }

    private async Task GenerateCodeExample()
    {
        Console.WriteLine("4. Generating code...");
        var request = new
        {
            description = "Create a method that validates email addresses using regex",
            language = "csharp"
        };

        try
        {
            var response = await _httpClient.PostAsJsonAsync("/api/CodeAssistant/generate", request);
            var result = await response.Content.ReadFromJsonAsync<JsonElement>();
            Console.WriteLine($"   Generated Code Preview: {result.GetProperty("analysis").GetString()?[..200]}...");
            Console.WriteLine($"   Processing Time: {result.GetProperty("processingTimeMs").GetInt64()}ms\n");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"   Error: {ex.Message}\n");
        }
    }

    private async Task RefactorCodeExample()
    {
        Console.WriteLine("5. Refactoring code...");
        var request = new
        {
            code = "public void SaveData(string data) { File.WriteAllText(\"data.txt\", data); }",
            language = "csharp",
            instructions = "Add async/await and proper error handling"
        };

        try
        {
            var response = await _httpClient.PostAsJsonAsync("/api/CodeAssistant/refactor", request);
            var result = await response.Content.ReadFromJsonAsync<JsonElement>();
            Console.WriteLine($"   Refactored Code Preview: {result.GetProperty("analysis").GetString()?[..200]}...");
            Console.WriteLine($"   Processing Time: {result.GetProperty("processingTimeMs").GetInt64()}ms\n");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"   Error: {ex.Message}\n");
        }
    }

    private async Task ExplainCodeExample()
    {
        Console.WriteLine("6. Explaining code...");
        var request = new
        {
            code = "var result = items.Where(x => x.IsActive).Select(x => x.Name).ToList();",
            language = "csharp"
        };

        try
        {
            var response = await _httpClient.PostAsJsonAsync("/api/CodeAssistant/explain", request);
            var result = await response.Content.ReadFromJsonAsync<JsonElement>();
            Console.WriteLine($"   Explanation Preview: {result.GetProperty("analysis").GetString()?[..200]}...");
            Console.WriteLine($"   Processing Time: {result.GetProperty("processingTimeMs").GetInt64()}ms\n");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"   Error: {ex.Message}\n");
        }
    }
}

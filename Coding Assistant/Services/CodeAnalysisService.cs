using System.Diagnostics;
using Coding_Assistant.Models;

namespace Coding_Assistant.Services;

public class CodeAnalysisService : ICodeAnalysisService
{
    private readonly IOllamaService _ollamaService;
    private readonly ILogger<CodeAnalysisService> _logger;
    private readonly string _defaultModel;

    public CodeAnalysisService(IOllamaService ollamaService, IConfiguration configuration, ILogger<CodeAnalysisService> logger)
    {
        _ollamaService = ollamaService;
        _logger = logger;
        _defaultModel = configuration["Ollama:DefaultModel"] ?? "gemma3:4b";
    }

    public async Task<CodeAnalysisResponse> AnalyzeCodeAsync(CodeAnalysisRequest request, CancellationToken cancellationToken = default)
    {
        var stopwatch = Stopwatch.StartNew();

        try
        {
            var prompt = BuildAnalysisPrompt(request);

            var ollamaRequest = new OllamaRequest
            {
                Model = _defaultModel,
                Prompt = prompt,
                Stream = false,
                Options = new OllamaOptions
                {
                    Temperature = 0.3,
                    NumPredict = 2048
                }
            };

            var response = await _ollamaService.GenerateAsync(ollamaRequest, cancellationToken);

            stopwatch.Stop();

            return new CodeAnalysisResponse
            {
                Analysis = response.Response,
                Model = response.Model,
                ProcessingTimeMs = stopwatch.ElapsedMilliseconds,
                Success = true
            };
        }
        catch (Exception ex)
        {
            stopwatch.Stop();
            _logger.LogError(ex, "Error analyzing code");

            return new CodeAnalysisResponse
            {
                Analysis = string.Empty,
                Model = _defaultModel,
                ProcessingTimeMs = stopwatch.ElapsedMilliseconds,
                Success = false,
                ErrorMessage = ex.Message
            };
        }
    }

    public async Task<CodeAnalysisResponse> GenerateCodeAsync(CodeGenerationRequest request, CancellationToken cancellationToken = default)
    {
        var stopwatch = Stopwatch.StartNew();

        try
        {
            var prompt = BuildGenerationPrompt(request);

            var ollamaRequest = new OllamaRequest
            {
                Model = _defaultModel,
                Prompt = prompt,
                Stream = false,
                Options = new OllamaOptions
                {
                    Temperature = 0.7,
                    NumPredict = 3000
                }
            };

            var response = await _ollamaService.GenerateAsync(ollamaRequest, cancellationToken);

            stopwatch.Stop();

            return new CodeAnalysisResponse
            {
                Analysis = response.Response,
                Model = response.Model,
                ProcessingTimeMs = stopwatch.ElapsedMilliseconds,
                Success = true
            };
        }
        catch (Exception ex)
        {
            stopwatch.Stop();
            _logger.LogError(ex, "Error generating code");

            return new CodeAnalysisResponse
            {
                Analysis = string.Empty,
                Model = _defaultModel,
                ProcessingTimeMs = stopwatch.ElapsedMilliseconds,
                Success = false,
                ErrorMessage = ex.Message
            };
        }
    }

    public async Task<CodeAnalysisResponse> RefactorCodeAsync(CodeRefactorRequest request, CancellationToken cancellationToken = default)
    {
        var stopwatch = Stopwatch.StartNew();

        try
        {
            var prompt = BuildRefactorPrompt(request);

            var ollamaRequest = new OllamaRequest
            {
                Model = _defaultModel,
                Prompt = prompt,
                Stream = false,
                Options = new OllamaOptions
                {
                    Temperature = 0.4,
                    NumPredict = 3000
                }
            };

            var response = await _ollamaService.GenerateAsync(ollamaRequest, cancellationToken);

            stopwatch.Stop();

            return new CodeAnalysisResponse
            {
                Analysis = response.Response,
                Model = response.Model,
                ProcessingTimeMs = stopwatch.ElapsedMilliseconds,
                Success = true
            };
        }
        catch (Exception ex)
        {
            stopwatch.Stop();
            _logger.LogError(ex, "Error refactoring code");

            return new CodeAnalysisResponse
            {
                Analysis = string.Empty,
                Model = _defaultModel,
                ProcessingTimeMs = stopwatch.ElapsedMilliseconds,
                Success = false,
                ErrorMessage = ex.Message
            };
        }
    }

    public async Task<CodeAnalysisResponse> ExplainCodeAsync(CodeExplanationRequest request, CancellationToken cancellationToken = default)
    {
        var stopwatch = Stopwatch.StartNew();

        try
        {
            var prompt = BuildExplanationPrompt(request);

            var ollamaRequest = new OllamaRequest
            {
                Model = _defaultModel,
                Prompt = prompt,
                Stream = false,
                Options = new OllamaOptions
                {
                    Temperature = 0.5,
                    NumPredict = 2048
                }
            };

            var response = await _ollamaService.GenerateAsync(ollamaRequest, cancellationToken);

            stopwatch.Stop();

            return new CodeAnalysisResponse
            {
                Analysis = response.Response,
                Model = response.Model,
                ProcessingTimeMs = stopwatch.ElapsedMilliseconds,
                Success = true
            };
        }
        catch (Exception ex)
        {
            stopwatch.Stop();
            _logger.LogError(ex, "Error explaining code");

            return new CodeAnalysisResponse
            {
                Analysis = string.Empty,
                Model = _defaultModel,
                ProcessingTimeMs = stopwatch.ElapsedMilliseconds,
                Success = false,
                ErrorMessage = ex.Message
            };
        }
    }

    private string BuildAnalysisPrompt(CodeAnalysisRequest request)
    {
        var analysisTypePrompt = request.AnalysisType.ToLower() switch
        {
            "bugs" => "Analyze the following code for potential bugs, errors, and issues:",
            "performance" => "Analyze the following code for performance issues and optimization opportunities:",
            "security" => "Analyze the following code for security vulnerabilities and potential risks:",
            _ => "Perform a comprehensive code review of the following code:"
        };

        // Instruct the model to produce a plain-English, human-readable report.
        return $@"{analysisTypePrompt}

Language: {request.Language}

Code:
```{request.Language}
{request.Code}
```

Please provide a concise, human-readable report in plain English. Start with a 2-3 sentence summary (one-paragraph) that a non-expert can understand, then present clear numbered sections for:
1. Overall assessment
2. Specific issues found (if any), each with a short explanation
3. Practical recommendations for improvement (actionable steps)
4. Best practices to apply

Use simple language, avoid unnecessary technical jargon, and keep each recommendation short and actionable. Format the response for easy reading (headings, numbered lists).";
    }

    private string BuildGenerationPrompt(CodeGenerationRequest request)
    {
        var contextPart = !string.IsNullOrEmpty(request.Context)
            ? $"\n\nContext/Requirements:\n{request.Context}"
            : "";

        return $@"Generate {request.Language} code based on the following description:

Description: {request.Description}{contextPart}

Requirements:
1. Write clean, well-structured, and idiomatic {request.Language} code
2. Include appropriate error handling
3. Follow best practices and design patterns
4. Add brief comments for complex logic
5. Ensure the code is production-ready

Provide the code as the primary output. If any short clarifying note is necessary, include a one-paragraph plain-English summary at the top (2-3 sentences). Otherwise, return only the code.";
    }

    private string BuildRefactorPrompt(CodeRefactorRequest request)
    {
        return $@"Refactor the following {request.Language} code according to these instructions:

Instructions: {request.Instructions}

Original Code:
```{request.Language}
{request.Code}
```

Please provide:
1. The refactored code
2. A brief, plain-English explanation of the changes (2-4 short sentences)
3. The benefits of the refactoring in simple terms

Keep explanations concise and human-readable; use numbered lists and avoid heavy technical jargon.";
    }

    private string BuildExplanationPrompt(CodeExplanationRequest request)
    {
        return $@"Explain the following {request.Language} code in plain English. Begin with a short 2-3 sentence summary suitable for a non-expert, then provide clear numbered sections:

```{request.Language}
{request.Code}
```

Please provide:
1. High-level overview of what the code does (plain English)
2. Explanation of key components and logic (short, clear bullets)
3. Any design patterns or notable techniques used
4. Potential use cases or applications

Keep the language simple, avoid unnecessary jargon, and format the answer for easy reading (summary + numbered lists).";
    }
}

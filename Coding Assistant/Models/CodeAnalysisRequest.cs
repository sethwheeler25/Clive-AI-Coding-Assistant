namespace Coding_Assistant.Models;

public class CodeAnalysisRequest
{
    public string Code { get; set; } = string.Empty;
    public string Language { get; set; } = "csharp";
    public string AnalysisType { get; set; } = "review"; // review, bugs, performance, security
}

public class CodeGenerationRequest
{
    public string Description { get; set; } = string.Empty;
    public string Language { get; set; } = "csharp";
    public string? Context { get; set; }
}

public class CodeRefactorRequest
{
    public string Code { get; set; } = string.Empty;
    public string Language { get; set; } = "csharp";
    public string Instructions { get; set; } = string.Empty;
}

public class CodeExplanationRequest
{
    public string Code { get; set; } = string.Empty;
    public string Language { get; set; } = "csharp";
}

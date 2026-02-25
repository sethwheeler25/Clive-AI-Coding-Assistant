namespace Coding_Assistant.Models;

public class CodeAnalysisResponse
{
    public string Analysis { get; set; } = string.Empty;
    public string Model { get; set; } = string.Empty;
    public long ProcessingTimeMs { get; set; }
    public bool Success { get; set; }
    public string? ErrorMessage { get; set; }
}

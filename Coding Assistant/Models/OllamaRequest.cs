namespace Coding_Assistant.Models;

public class OllamaRequest
{
    public string Model { get; set; } = "gemma3:4b";
    public string Prompt { get; set; } = string.Empty;
    public bool Stream { get; set; } = false;
    public OllamaOptions? Options { get; set; }
}

public class OllamaOptions
{
    public double Temperature { get; set; } = 0.7;
    public int NumPredict { get; set; } = 2048;
    public int TopK { get; set; } = 40;
    public double TopP { get; set; } = 0.9;
}

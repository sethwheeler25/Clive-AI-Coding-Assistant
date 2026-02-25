using Coding_Assistant.Models;

namespace Coding_Assistant.Services;

public interface IOllamaService
{
    Task<OllamaResponse> GenerateAsync(OllamaRequest request, CancellationToken cancellationToken = default);
    Task<bool> IsHealthyAsync(CancellationToken cancellationToken = default);
    Task<List<string>> GetModelsAsync(CancellationToken cancellationToken = default);
}

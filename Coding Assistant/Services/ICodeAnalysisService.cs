using Coding_Assistant.Models;

namespace Coding_Assistant.Services;

public interface ICodeAnalysisService
{
    Task<CodeAnalysisResponse> AnalyzeCodeAsync(CodeAnalysisRequest request, CancellationToken cancellationToken = default);
    Task<CodeAnalysisResponse> GenerateCodeAsync(CodeGenerationRequest request, CancellationToken cancellationToken = default);
    Task<CodeAnalysisResponse> RefactorCodeAsync(CodeRefactorRequest request, CancellationToken cancellationToken = default);
    Task<CodeAnalysisResponse> ExplainCodeAsync(CodeExplanationRequest request, CancellationToken cancellationToken = default);
}

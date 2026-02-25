using System.Linq;
using Coding_Assistant.Models;
using Coding_Assistant.Services;
using Microsoft.AspNetCore.Mvc;

namespace Coding_Assistant.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CodeAssistantController : ControllerBase
{
    private readonly ICodeAnalysisService _codeAnalysisService;
    private readonly IOllamaService _ollamaService;
    private readonly ILogger<CodeAssistantController> _logger;

    public CodeAssistantController(
        ICodeAnalysisService codeAnalysisService,
        IOllamaService ollamaService,
        ILogger<CodeAssistantController> logger)
    {
        _codeAnalysisService = codeAnalysisService;
        _ollamaService = ollamaService;
        _logger = logger;
    }

    [HttpPost("analyze")]
    public async Task<ActionResult<CodeAnalysisResponse>> AnalyzeCode(
        [FromBody] CodeAnalysisRequest request,
        CancellationToken cancellationToken)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(request.Code))
            {
                _logger.LogWarning("Analyze request received with empty code");
                return BadRequest(new { error = "Code cannot be empty" });
            }

            _logger.LogInformation("Analyzing {Language} code - Type: {AnalysisType}", request.Language, request.AnalysisType);

            var response = await _codeAnalysisService.AnalyzeCodeAsync(request, cancellationToken);

            if (!response.Success)
            {
                _logger.LogError("Code analysis failed: {Error}", response.ErrorMessage);
                return StatusCode(500, response);
            }

            return Ok(response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error in AnalyzeCode endpoint");
            return StatusCode(500, new { error = ex.Message });
        }
    }

    [HttpPost("generate")]
    public async Task<ActionResult<CodeAnalysisResponse>> GenerateCode(
        [FromBody] CodeGenerationRequest request,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.Description))
        {
            return BadRequest("Description cannot be empty");
        }

        _logger.LogInformation("Generating {Language} code", request.Language);

        var response = await _codeAnalysisService.GenerateCodeAsync(request, cancellationToken);

        if (!response.Success)
        {
            return StatusCode(500, response);
        }

        return Ok(response);
    }

    [HttpPost("refactor")]
    public async Task<ActionResult<CodeAnalysisResponse>> RefactorCode(
        [FromBody] CodeRefactorRequest request,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.Code))
        {
            return BadRequest("Code cannot be empty");
        }

        if (string.IsNullOrWhiteSpace(request.Instructions))
        {
            return BadRequest("Instructions cannot be empty");
        }

        _logger.LogInformation("Refactoring {Language} code", request.Language);

        var response = await _codeAnalysisService.RefactorCodeAsync(request, cancellationToken);

        if (!response.Success)
        {
            return StatusCode(500, response);
        }

        return Ok(response);
    }

    [HttpPost("explain")]
    public async Task<ActionResult<CodeAnalysisResponse>> ExplainCode(
        [FromBody] CodeExplanationRequest request,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.Code))
        {
            return BadRequest("Code cannot be empty");
        }

        _logger.LogInformation("Explaining {Language} code", request.Language);

        var response = await _codeAnalysisService.ExplainCodeAsync(request, cancellationToken);

        if (!response.Success)
        {
            return StatusCode(500, response);
        }

        return Ok(response);
    }

    [HttpGet("health")]
    public async Task<ActionResult<object>> CheckHealth(CancellationToken cancellationToken)
    {
        var isHealthy = await _ollamaService.IsHealthyAsync(cancellationToken);

        if (isHealthy)
        {
            return Ok(new { status = "healthy", message = "Ollama service is running" });
        }

        return StatusCode(503, new { status = "unhealthy", message = "Ollama service is not available" });
    }

    [HttpGet("models")]
    public async Task<ActionResult<List<string>>> GetModels(CancellationToken cancellationToken)
    {
        var models = await _ollamaService.GetModelsAsync(cancellationToken);
        return Ok(models);
    }
}

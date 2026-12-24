using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Travel.Application.Dtos;
using Travel.Application.Interfaces;
using Travel.Infrastructure.Providers;

namespace Travel.Api.Controllers;

/// <summary>
/// HTTP façade for the Python Travel Orchestrator (MCP Host).
/// This controller does NOT orchestrate; it validates, forwards, and maps errors.
/// </summary>
[ApiController]
[Route("api/orchestrator")]
[Produces("application/json")]
public sealed class OrchestratorController : ControllerBase
{
    private readonly IOrchestratorClient _client;
    private readonly ILogger<OrchestratorController> _logger;

    public OrchestratorController(IOrchestratorClient client, ILogger<OrchestratorController> logger)
    {
        _client = client;
        _logger = logger;
    }

    // ---------------------------------------------------------------
    // POST /api/orchestrator/chat
    // ---------------------------------------------------------------
    [HttpPost("chat")]
    [ProducesResponseType(typeof(ChatResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status429TooManyRequests)]
    [ProducesResponseType(StatusCodes.Status502BadGateway)]
    [ProducesResponseType(StatusCodes.Status504GatewayTimeout)]
    public async Task<ActionResult<ChatResponseDto>> Chat(
        [FromBody] ChatBody body,
        [FromHeader(Name = "X-Correlation-Id")] string? correlationId,
        CancellationToken ct)
    {
        if (!ModelState.IsValid)
            return ValidationProblem(ModelState);

        if (string.IsNullOrWhiteSpace(body.SessionId))
            return BadRequest(new { error = "session_id_required" });

        if (string.IsNullOrWhiteSpace(body.Message))
            return BadRequest(new { error = "message_required" });

        if (body.Message.Length > 4000)
            return BadRequest(new { error = "message_too_long", max = 4000 });

        var cid = correlationId ?? HttpContext.TraceIdentifier;
        Response.Headers["X-Correlation-Id"] = cid;

        var request = new ChatRequestDto(
            SessionId: body.SessionId,
            Message: body.Message,
            UserId: body.UserId,
            IdempotencyKey: body.IdempotencyKey ?? $"{body.SessionId}-{Guid.NewGuid():N}");

        try
        {
            var response = await _client.ChatAsync(request, cid, ct);
            return Ok(response);
        }
        catch (OperationCanceledException) when (!ct.IsCancellationRequested)
        {
            _logger.LogWarning("Orchestrator chat timed out for session {Session}", body.SessionId);
            return StatusCode(StatusCodes.Status504GatewayTimeout,
                new { error = "orchestrator_timeout", correlation_id = cid });
        }
        catch (OrchestratorException ex)
        {
            return MapOrchestratorException(ex, cid);
        }
        catch (HttpRequestException ex)
        {
            _logger.LogError(ex, "Orchestrator unreachable for session {Session}", body.SessionId);
            return StatusCode(StatusCodes.Status502BadGateway,
                new { error = "orchestrator_unreachable", correlation_id = cid });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected orchestrator error for session {Session}", body.SessionId);
            return StatusCode(StatusCodes.Status500InternalServerError,
                new { error = "internal_error", correlation_id = cid });
        }
    }

    // ---------------------------------------------------------------
    // GET /api/orchestrator/health
    // ---------------------------------------------------------------
    [HttpGet("health")]
    [ProducesResponseType(typeof(OrchestratorHealthDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status503ServiceUnavailable)]
    public async Task<ActionResult<OrchestratorHealthDto>> Health(CancellationToken ct)
    {
        var result = await _client.HealthAsync(ct);
        if (result.Status != "ok")
            return StatusCode(StatusCodes.Status503ServiceUnavailable, result);
        return Ok(result);
    }

    // ---------------------------------------------------------------
    // GET /api/orchestrator/traces/{sessionId}
    // ---------------------------------------------------------------
    [HttpGet("traces/{sessionId}")]
    [ProducesResponseType(typeof(TraceDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<TraceDto>> GetTrace(
        [FromRoute, Required, StringLength(128, MinimumLength = 1)] string sessionId,
        CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(sessionId))
            return BadRequest(new { error = "session_id_required" });

        try
        {
            var trace = await _client.GetTraceAsync(sessionId, ct);
            if (trace is null)
                return NotFound(new { error = "trace_not_found", session_id = sessionId });
            return Ok(trace);
        }
        catch (OrchestratorException ex)
        {
            return MapOrchestratorException(ex, HttpContext.TraceIdentifier);
        }
    }

    // ---------------------------------------------------------------
    // DELETE /api/orchestrator/sessions/{sessionId}
    // ---------------------------------------------------------------
    [HttpDelete("sessions/{sessionId}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteSession(
        [FromRoute, Required, StringLength(128, MinimumLength = 1)] string sessionId,
        CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(sessionId))
            return BadRequest(new { error = "session_id_required" });

        try
        {
            var deleted = await _client.DeleteSessionAsync(sessionId, ct);
            return deleted ? NoContent() : NotFound(new { error = "session_not_found", session_id = sessionId });
        }
        catch (OrchestratorException ex)
        {
            return MapOrchestratorException(ex, HttpContext.TraceIdentifier);
        }
    }

    // ---------------------------------------------------------------
    // Helpers
    // ---------------------------------------------------------------
    private ActionResult MapOrchestratorException(OrchestratorException ex, string correlationId)
    {
        // Map orchestrator HTTP status to gateway-appropriate status.
        return ex.StatusCode switch
        {
            400 => BadRequest(new { error = "orchestrator_bad_request", detail = ex.ResponseBody, correlation_id = correlationId }),
            404 => NotFound(new { error = "orchestrator_not_found", correlation_id = correlationId }),
            409 => Conflict(new { error = "orchestrator_conflict", detail = ex.ResponseBody, correlation_id = correlationId }),
            422 => UnprocessableEntity(new { error = "orchestrator_validation_failed", detail = ex.ResponseBody, correlation_id = correlationId }),
            429 => StatusCode(StatusCodes.Status429TooManyRequests, new { error = "orchestrator_rate_limited", correlation_id = correlationId }),
            503 => StatusCode(StatusCodes.Status503ServiceUnavailable, new { error = "orchestrator_unavailable", correlation_id = correlationId }),
            >= 500 => StatusCode(StatusCodes.Status502BadGateway, new { error = "orchestrator_upstream_error", status = ex.StatusCode, correlation_id = correlationId }),
            _ => StatusCode(StatusCodes.Status502BadGateway, new { error = "orchestrator_error", status = ex.StatusCode, correlation_id = correlationId })
        };
    }

    // ---------------------------------------------------------------
    // Request body model (kept separate so query/header stay clean)
    // ---------------------------------------------------------------
    public sealed class ChatBody
    {
        [Required]
        [StringLength(128, MinimumLength = 1)]
        public string SessionId { get; set; } = string.Empty;

        [Required]
        [StringLength(4000, MinimumLength = 1)]
        public string Message { get; set; } = string.Empty;

        [StringLength(128)]
        public string? UserId { get; set; }

        [StringLength(128)]
        public string? IdempotencyKey { get; set; }
    }
}
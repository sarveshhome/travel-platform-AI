using Travel.Application.Dtos;

namespace Travel.Application.Interfaces;

public interface IOrchestratorClient
{
    Task<ChatResponseDto> ChatAsync(ChatRequestDto request, string? correlationId, CancellationToken ct);
    Task<OrchestratorHealthDto> HealthAsync(CancellationToken ct);
    Task<TraceDto?> GetTraceAsync(string sessionId, CancellationToken ct);
    Task<bool> DeleteSessionAsync(string sessionId, CancellationToken ct);
}
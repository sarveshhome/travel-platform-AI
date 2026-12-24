namespace Travel.Application.Dtos;

public sealed record ChatRequestDto(
    string SessionId,
    string Message,
    string? UserId = null,
    string? IdempotencyKey = null);

public sealed record CitationDto(
    string SourceId,
    string? SupplierId,
    string? ValidFrom,
    string? ValidTo);

public sealed record EscalationDto(
    string Reason,
    string? Details,
    string? RecommendedNextStep);

public sealed record ToolInvocationProposalDto(
    string Server,
    string Tool,
    string? Version,
    string? IdempotencyKey,
    bool RequiresConfirmation,
    decimal? EstimatedCostAmount,
    string? EstimatedCostCurrency);

public sealed record ChatResponseDto(
    string Action,
    string? Message,
    object? Result,
    IReadOnlyList<CitationDto>? Citations,
    EscalationDto? Escalation,
    ToolInvocationProposalDto? Proposal,
    string? TraceId);

public sealed record OrchestratorHealthDto(
    string Status,
    IReadOnlyList<string> Servers,
    DateTime CheckedAtUtc,
    long LatencyMs);

public sealed record SagaStepDto(
    string TransactionId,
    string Agent,
    string Action,
    string Status,
    string? CompensationAction,
    DateTime TimestampUtc);

public sealed record TraceDto(
    string SessionId,
    IReadOnlyList<SagaStepDto> Steps,
    DateTime RetrievedAtUtc);
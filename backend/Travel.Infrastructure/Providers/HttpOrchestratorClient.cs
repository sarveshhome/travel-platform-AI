using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Travel.Application.Dtos;
using Travel.Application.Interfaces;

namespace Travel.Infrastructure.Providers;

public sealed class HttpOrchestratorClient : IOrchestratorClient
{
    private static readonly JsonSerializerOptions JsonOpts = new(JsonSerializerDefaults.Web)
    {
        PropertyNameCaseInsensitive = true
    };

    private readonly HttpClient _http;
    private readonly ILogger<HttpOrchestratorClient> _logger;

    public HttpOrchestratorClient(HttpClient http, IConfiguration cfg, ILogger<HttpOrchestratorClient> logger)
    {
        _http = http;
        _logger = logger;
        _http.BaseAddress = new Uri(cfg["Orchestrator:BaseUrl"] ?? "http://localhost:7000");
        _http.Timeout = TimeSpan.FromSeconds(cfg.GetValue("Orchestrator:TimeoutSeconds", 90));
    }

    public async Task<ChatResponseDto> ChatAsync(ChatRequestDto request, string? correlationId, CancellationToken ct)
    {
        using var msg = new HttpRequestMessage(HttpMethod.Post, "/chat")
        {
            Content = JsonContent.Create(new
            {
                session_id = request.SessionId,
                message = request.Message,
                user_id = request.UserId,
                idempotency_key = request.IdempotencyKey
            })
        };
        if (!string.IsNullOrWhiteSpace(correlationId))
            msg.Headers.Add("X-Correlation-Id", correlationId);

        using var res = await _http.SendAsync(msg, ct);
        await EnsureOkOrThrow(res, ct);

        var payload = await res.Content.ReadFromJsonAsync<ChatResponseDto>(JsonOpts, ct);
        return payload ?? new ChatResponseDto("escalate", "Empty orchestrator response", null, null,
            new EscalationDto("empty_response", null, "Retry the request"), null, null);
    }

    public async Task<OrchestratorHealthDto> HealthAsync(CancellationToken ct)
    {
        var sw = System.Diagnostics.Stopwatch.StartNew();
        try
        {
            using var res = await _http.GetAsync("/health", ct);
            res.EnsureSuccessStatusCode();
            var raw = await res.Content.ReadFromJsonAsync<JsonElement>(JsonOpts, ct);

            var servers = raw.TryGetProperty("servers", out var s) && s.ValueKind == JsonValueKind.Array
                ? s.EnumerateArray().Select(x => x.GetString() ?? "").Where(x => x.Length > 0).ToList()
                : new List<string>();

            return new OrchestratorHealthDto("ok", servers, DateTime.UtcNow, sw.ElapsedMilliseconds);
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Orchestrator health check failed");
            return new OrchestratorHealthDto("unreachable", Array.Empty<string>(), DateTime.UtcNow, sw.ElapsedMilliseconds);
        }
    }

    public async Task<TraceDto?> GetTraceAsync(string sessionId, CancellationToken ct)
    {
        using var res = await _http.GetAsync($"/traces/{Uri.EscapeDataString(sessionId)}", ct);
        if (res.StatusCode == System.Net.HttpStatusCode.NotFound) return null;
        await EnsureOkOrThrow(res, ct);
        return await res.Content.ReadFromJsonAsync<TraceDto>(JsonOpts, ct);
    }

    public async Task<bool> DeleteSessionAsync(string sessionId, CancellationToken ct)
    {
        using var res = await _http.DeleteAsync($"/sessions/{Uri.EscapeDataString(sessionId)}", ct);
        if (res.StatusCode == System.Net.HttpStatusCode.NotFound) return false;
        await EnsureOkOrThrow(res, ct);
        return true;
    }

    private async Task EnsureOkOrThrow(HttpResponseMessage res, CancellationToken ct)
    {
        if (res.IsSuccessStatusCode) return;
        var body = await res.Content.ReadAsStringAsync(ct);
        _logger.LogError("Orchestrator returned {Status}: {Body}", (int)res.StatusCode, body);
        throw new OrchestratorException((int)res.StatusCode, body);
    }
}

public sealed class OrchestratorException : Exception
{
    public int StatusCode { get; }
    public string ResponseBody { get; }
    public OrchestratorException(int statusCode, string body)
        : base($"Orchestrator error {statusCode}: {body}")
    {
        StatusCode = statusCode;
        ResponseBody = body;
    }
}
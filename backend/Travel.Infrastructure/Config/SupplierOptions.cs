namespace Travel.Infrastructure.Config;

public sealed class SupplierOptions
{
    public string Mode { get; set; } = "Mock";
    public string BaseUrl { get; set; } = string.Empty;
    public string ApiKey { get; set; } = string.Empty;
}

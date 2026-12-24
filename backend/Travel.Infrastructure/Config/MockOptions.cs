namespace Travel.Infrastructure.Config;

public sealed class MockOptions
{
    public bool Enabled { get; set; } = true;
    public int DelayMs { get; set; } = 0;
}

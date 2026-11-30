namespace AchievementPortfolio.Core;

internal sealed class AchievementRecord
{
    public string Kind { get; set; } = string.Empty;
    public Guid Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public DateTime DateAwarded { get; set; }
    public string Organization { get; set; } = string.Empty;
    public Dictionary<string, string> Data { get; set; } = new(StringComparer.OrdinalIgnoreCase);
}
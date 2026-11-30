namespace AchievementPortfolio.Core;

internal sealed class AchievementRecord
{
    public string Kind { get; set; } = string.Empty;
    public Guid Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public DateTime DateAwarded { get; set; }
    public string Organization { get; set; } = string.Empty;
    public string? Subject { get; set; }
    public int? Place { get; set; }
    public string? Level { get; set; }
    public int? Hours { get; set; }
    public double? GradePercentage { get; set; }
    public string? CertificateId { get; set; }
    public string? RepositoryUrl { get; set; }
    public int? ComplexityLevel { get; set; }
    public bool? IsTeamProject { get; set; }
}
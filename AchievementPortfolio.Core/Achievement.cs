using System.Text.Json.Serialization;

namespace AchievementPortfolio.Core;

[JsonPolymorphic(TypeDiscriminatorPropertyName = "$type")]
[JsonDerivedType(typeof(OlympiadAchievement), typeDiscriminator: "olympiad")]
[JsonDerivedType(typeof(CourseCertificate), typeDiscriminator: "certificate")]
[JsonDerivedType(typeof(CompletedProject), typeDiscriminator: "project")]
public abstract class Achievement
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Title { get; set; }
    public DateTime DateAwarded { get; set; }
    public string Organization { get; set; }

    protected Achievement(string title, DateTime dateAwarded, string organization)
    {
        if (string.IsNullOrWhiteSpace(title))
            throw new ArgumentException("Назва досягнення не може бути порожньою.", nameof(title));

        if (string.IsNullOrWhiteSpace(organization))
            throw new ArgumentException("Організація не може бути порожньою.", nameof(organization));

        Title = title;
        DateAwarded = dateAwarded;
        Organization = organization;
    }

    public abstract double CalculatePoints();

    public virtual string GetSummary()
    {
        return $"[{DateAwarded:dd.MM.yyyy}] {Title} ({Organization}) — {CalculatePoints():F1} балів";
    }
}
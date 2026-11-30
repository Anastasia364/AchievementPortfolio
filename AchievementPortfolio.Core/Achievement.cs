namespace AchievementPortfolio.Core;

public abstract class Achievement
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Title { get; set; } = string.Empty;
    public DateTime DateAwarded { get; set; } = DateTime.Today;
    public string Organization { get; set; } = string.Empty;

    public virtual string Kind => AchievementKinds.Of(GetType());

    protected Achievement() { }

    protected Achievement(string title, DateTime dateAwarded, string organization)
    {
        if (string.IsNullOrWhiteSpace(title))
            throw new ArgumentException("Назва досягнення не може бути порожньою.", nameof(title));

        Title = title.Trim();
        DateAwarded = dateAwarded;
        Organization = string.IsNullOrWhiteSpace(organization) ? "Не вказано" : organization.Trim();
    }

    public abstract double CalculatePoints();

    public virtual string GetSummary() =>
        $"[{DateAwarded:dd.MM.yyyy}] {Title} ({Organization}) — {CalculatePoints():F1} балів";

    public abstract void WriteData(IDictionary<string, string> data);
    public abstract void ReadData(IReadOnlyDictionary<string, string> data);
}
using AchievementPortfolio.Core;

namespace AchievementPortfolio.Desktop.ViewModels;

public abstract class AchievementInput : ObservableBase
{
    private string title = "";
    private string organization = "";

    public string Title
    {
        get => title;
        set { if (Set(ref title, value ?? "")) Raise(nameof(IsReady)); }
    }

    public string Organization
    {
        get => organization;
        set { if (Set(ref organization, value ?? "")) Raise(nameof(IsReady)); }
    }

    public abstract bool IsReady { get; }
    public abstract Achievement Build();

    public static AchievementInput For(AchievementKindEntry entry) => entry.Kind.ToLowerInvariant() switch
    {
        "olympiad" => new OlympiadInput(),
        "certificate" => new CertificateInput(),
        "project" => new ProjectInput(),
        _ => new GenericPluginInput(entry.Kind, entry.Title)
    };
}

public class OlympiadInput : AchievementInput
{
    private string subject = "Інформатика";
    private int placeIndex;
    private int levelIndex = 1;

    public IReadOnlyList<string> Places { get; } = new[] { "1 місце", "2 місце", "3 місце" };
    public IReadOnlyList<string> Levels { get; } = new[] { "Університетський", "Обласний", "Всеукраїнський" };

    public string Subject
    {
        get => subject;
        set { if (Set(ref subject, value ?? "")) Raise(nameof(IsReady)); }
    }

    public int PlaceIndex
    {
        get => placeIndex;
        set => Set(ref placeIndex, value);
    }

    public int LevelIndex
    {
        get => levelIndex;
        set => Set(ref levelIndex, value);
    }

    public override bool IsReady =>
        !string.IsNullOrWhiteSpace(Title) && !string.IsNullOrWhiteSpace(Subject);

    public override Achievement Build() => new OlympiadAchievement(
        Title,
        DateTime.Today,
        string.IsNullOrWhiteSpace(Organization) ? "ЖДУ імені Івана Франка" : Organization,
        Subject,
        PlaceIndex + 1,
        Levels[Math.Clamp(LevelIndex, 0, Levels.Count - 1)]);
}

public class CertificateInput : AchievementInput
{
    private string hoursText = "30";
    private string gradeText = "95";
    private string certificateId = "CERT-2026";

    public string HoursText
    {
        get => hoursText;
        set { if (Set(ref hoursText, value ?? "")) Raise(nameof(IsReady)); }
    }

    public string GradeText
    {
        get => gradeText;
        set { if (Set(ref gradeText, value ?? "")) Raise(nameof(IsReady)); }
    }

    public string CertificateId
    {
        get => certificateId;
        set => Set(ref certificateId, value ?? "");
    }

    public override bool IsReady =>
        !string.IsNullOrWhiteSpace(Title)
        && int.TryParse(HoursText, out var h) && h > 0
        && double.TryParse(GradeText, out var g) && g >= 0 && g <= 100;

    public override Achievement Build() => new CourseCertificate(
        Title,
        DateTime.Today,
        string.IsNullOrWhiteSpace(Organization) ? "Prometheus" : Organization,
        int.Parse(HoursText),
        double.Parse(GradeText),
        string.IsNullOrWhiteSpace(CertificateId) ? "N/A" : CertificateId);
}

public class ProjectInput : AchievementInput
{
    private string repositoryUrl = "https://github.com/Anastasia364";
    private int complexityIndex = 2;
    private bool isTeamProject;

    public IReadOnlyList<string> Complexities { get; } = new[]
    {
        "1 — Базовий",
        "2 — Навчальний",
        "3 — Середній",
        "4 — Складний",
        "5 — Дослідницький"
    };

    public string RepositoryUrl
    {
        get => repositoryUrl;
        set => Set(ref repositoryUrl, value ?? "");
    }

    public int ComplexityIndex
    {
        get => complexityIndex;
        set => Set(ref complexityIndex, value);
    }

    public bool IsTeamProject
    {
        get => isTeamProject;
        set => Set(ref isTeamProject, value);
    }

    public override bool IsReady => !string.IsNullOrWhiteSpace(Title);

    public override Achievement Build() => new CompletedProject(
        Title,
        DateTime.Today,
        string.IsNullOrWhiteSpace(Organization) ? "Кафедра інформатики" : Organization,
        RepositoryUrl,
        ComplexityIndex + 1,
        IsTeamProject);
}

public class GenericPluginInput : AchievementInput
{
    private string extraKey = "nomination";
    private string extraValue = "Переможець";

    public GenericPluginInput(string kind, string kindTitle)
    {
        Kind = kind;
        KindTitle = kindTitle;
    }

    public string Kind { get; }
    public string KindTitle { get; }

    public string ExtraKey
    {
        get => extraKey;
        set => Set(ref extraKey, value ?? "");
    }

    public string ExtraValue
    {
        get => extraValue;
        set => Set(ref extraValue, value ?? "");
    }

    public override bool IsReady => !string.IsNullOrWhiteSpace(Title);

    public override Achievement Build()
    {
        var item = AchievementCatalog.Default.Create(Kind)
            ?? throw new InvalidOperationException($"Невідомий різновид {Kind}.");
        item.Title = Title.Trim();
        item.DateAwarded = DateTime.Today;
        item.Organization = string.IsNullOrWhiteSpace(Organization) ? "Не вказано" : Organization.Trim();

        var data = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        if (!string.IsNullOrWhiteSpace(ExtraKey))
            data[ExtraKey.Trim()] = ExtraValue.Trim();
        item.ReadData(data);
        return item;
    }
}
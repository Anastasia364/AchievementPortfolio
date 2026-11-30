using System.Globalization;

namespace AchievementPortfolio.Core;

[AchievementKind("olympiad", "Олімпіада")]
public class OlympiadAchievement : Achievement
{
    public string Subject { get; set; } = string.Empty;
    public int Place { get; set; } = 3;
    public string Level { get; set; } = "Університетський";

    public OlympiadAchievement() { }

    public OlympiadAchievement(
        string title,
        DateTime dateAwarded,
        string organization,
        string subject,
        int place,
        string level)
        : base(title, dateAwarded, organization)
    {
        if (place < 1)
            throw new ArgumentOutOfRangeException(nameof(place), "Призове місце має бути >= 1.");

        Subject = subject.Trim();
        Place = place;
        Level = level.Trim();
    }

    public override double CalculatePoints()
    {
        double baseScore = Place switch
        {
            1 => 50,
            2 => 35,
            3 => 25,
            _ => 10
        };

        double multiplier = Level.ToLowerInvariant() switch
        {
            "всеукраїнський" or "міжнародний" => 2.0,
            "обласний" => 1.5,
            _ => 1.0
        };

        return baseScore * multiplier;
    }

    public override string GetSummary() =>
        $"{base.GetSummary()} | Олімпіада ({Subject}, {Place} місце, рівень: {Level})";

    public override void WriteData(IDictionary<string, string> data)
    {
        data["subject"] = Subject;
        data["place"] = Place.ToString(CultureInfo.InvariantCulture);
        data["level"] = Level;
    }

    public override void ReadData(IReadOnlyDictionary<string, string> data)
    {
        Subject = data.TryGetValue("subject", out var s) ? s : string.Empty;
        Place = data.TryGetValue("place", out var p) && int.TryParse(p, NumberStyles.Integer, CultureInfo.InvariantCulture, out var parsed)
            ? parsed : 3;
        Level = data.TryGetValue("level", out var l) ? l : "Університетський";
    }
}

[AchievementKind("certificate", "Сертифікат курсу")]
public class CourseCertificate : Achievement
{
    public int Hours { get; set; }
    public double GradePercentage { get; set; }
    public string CertificateId { get; set; } = string.Empty;

    public CourseCertificate() { }

    public CourseCertificate(
        string title,
        DateTime dateAwarded,
        string organization,
        int hours,
        double gradePercentage,
        string certificateId)
        : base(title, dateAwarded, organization)
    {
        if (hours <= 0)
            throw new ArgumentOutOfRangeException(nameof(hours), "Тривалість курсу має бути додатною.");
        if (gradePercentage < 0 || gradePercentage > 100)
            throw new ArgumentOutOfRangeException(nameof(gradePercentage), "Оцінка має бути в межах 0–100%.");

        Hours = hours;
        GradePercentage = gradePercentage;
        CertificateId = certificateId.Trim();
    }

    public override double CalculatePoints() =>
        Math.Round((Hours / 10.0) * (GradePercentage / 20.0), 1);

    public override string GetSummary() =>
        $"{base.GetSummary()} | Курс: {Hours} год, результат: {GradePercentage:F0}% (ID: {CertificateId})";

    public override void WriteData(IDictionary<string, string> data)
    {
        data["hours"] = Hours.ToString(CultureInfo.InvariantCulture);
        data["grade"] = GradePercentage.ToString(CultureInfo.InvariantCulture);
        data["certificateId"] = CertificateId;
    }

    public override void ReadData(IReadOnlyDictionary<string, string> data)
    {
        Hours = data.TryGetValue("hours", out var h) && int.TryParse(h, NumberStyles.Integer, CultureInfo.InvariantCulture, out var parsedH)
            ? parsedH : 0;
        GradePercentage = data.TryGetValue("grade", out var g) && double.TryParse(g, NumberStyles.Float, CultureInfo.InvariantCulture, out var parsedG)
            ? parsedG : 0;
        CertificateId = data.TryGetValue("certificateId", out var id) ? id : string.Empty;
    }
}

[AchievementKind("project", "Виконаний проєкт")]
public class CompletedProject : Achievement
{
    public string RepositoryUrl { get; set; } = string.Empty;
    public int ComplexityLevel { get; set; } = 1;
    public bool IsTeamProject { get; set; }

    public CompletedProject() { }

    public CompletedProject(
        string title,
        DateTime dateAwarded,
        string organization,
        string repositoryUrl,
        int complexityLevel,
        bool isTeamProject)
        : base(title, dateAwarded, organization)
    {
        RepositoryUrl = repositoryUrl.Trim();
        ComplexityLevel = Math.Clamp(complexityLevel, 1, 5);
        IsTeamProject = isTeamProject;
    }

    public override double CalculatePoints()
    {
        double points = ComplexityLevel * 12.0;
        if (IsTeamProject) points += 10.0;
        return points;
    }

    public override string GetSummary() =>
        $"{base.GetSummary()} | Проєкт (складність: {ComplexityLevel}/5, {(IsTeamProject ? "командний" : "індивідуальний")})";

    public override void WriteData(IDictionary<string, string> data)
    {
        data["repositoryUrl"] = RepositoryUrl;
        data["complexityLevel"] = ComplexityLevel.ToString(CultureInfo.InvariantCulture);
        data["isTeamProject"] = IsTeamProject ? "true" : "false";
    }

    public override void ReadData(IReadOnlyDictionary<string, string> data)
    {
        RepositoryUrl = data.TryGetValue("repositoryUrl", out var url) ? url : string.Empty;
        ComplexityLevel = data.TryGetValue("complexityLevel", out var c) && int.TryParse(c, NumberStyles.Integer, CultureInfo.InvariantCulture, out var parsedC)
            ? Math.Clamp(parsedC, 1, 5) : 1;
        IsTeamProject = data.TryGetValue("isTeamProject", out var t)
            && t.Equals("true", StringComparison.OrdinalIgnoreCase);
    }
}
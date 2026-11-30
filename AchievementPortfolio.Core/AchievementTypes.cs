namespace AchievementPortfolio.Core;

public class OlympiadAchievement : Achievement
{
    public string Subject { get; set; }
    public int Place { get; set; }
    public string Level { get; set; }

    public OlympiadAchievement(string title, DateTime dateAwarded, string organization, string subject, int place, string level)
        : base(title, dateAwarded, organization)
    {
        if (place < 1 || place > 3)
            throw new ArgumentOutOfRangeException(nameof(place), "Призове місце має бути від 1 до 3.");

        Subject = subject;
        Place = place;
        Level = level;
    }

    public override double CalculatePoints()
    {
        double baseScore = Place switch
        {
            1 => 50.0,
            2 => 35.0,
            3 => 20.0,
            _ => 0.0
        };

        double multiplier = Level.ToLower() switch
        {
            "всеукраїнський" => 2.0,
            "обласний" => 1.5,
            _ => 1.0
        };

        return baseScore * multiplier;
    }

    public override string GetSummary()
    {
        return $"[Олімпіада | {Level}, {Place} місце] {base.GetSummary()}";
    }
}

public class CourseCertificate : Achievement
{
    public int Hours { get; set; }
    public double GradePercentage { get; set; }
    public string CertificateId { get; set; }

    public CourseCertificate(string title, DateTime dateAwarded, string organization, int hours, double gradePercentage, string certificateId)
        : base(title, dateAwarded, organization)
    {
        if (hours <= 0)
            throw new ArgumentOutOfRangeException(nameof(hours), "Кількість годин має бути більшою за 0.");
        if (gradePercentage < 0 || gradePercentage > 100)
            throw new ArgumentOutOfRangeException(nameof(gradePercentage), "Оцінка має бути в межах 0–100%.");

        Hours = hours;
        GradePercentage = gradePercentage;
        CertificateId = certificateId;
    }

    public override double CalculatePoints()
    {
        return (Hours * 0.5) * (GradePercentage / 100.0);
    }

    public override string GetSummary()
    {
        return $"[Сертифікат #{CertificateId} | {Hours} год.] {base.GetSummary()}";
    }
}

public class CompletedProject : Achievement
{
    public string RepositoryUrl { get; set; }
    public int ComplexityLevel { get; set; }
    public bool IsTeamProject { get; set; }

    public CompletedProject(string title, DateTime dateAwarded, string organization, string repositoryUrl, int complexityLevel, bool isTeamProject)
        : base(title, dateAwarded, organization)
    {
        if (complexityLevel < 1 || complexityLevel > 5)
            throw new ArgumentOutOfRangeException(nameof(complexityLevel), "Рівень складності має бути від 1 до 5.");

        RepositoryUrl = repositoryUrl;
        ComplexityLevel = complexityLevel;
        IsTeamProject = isTeamProject;
    }

    public override double CalculatePoints()
    {
        double points = ComplexityLevel * 12.0;
        if (IsTeamProject)
            points += 10.0;
        return points;
    }

    public override string GetSummary()
    {
        string type = IsTeamProject ? "Командний" : "Індивідуальний";
        return $"[Проєкт | {type}, складність {ComplexityLevel}/5] {base.GetSummary()}";
    }
}
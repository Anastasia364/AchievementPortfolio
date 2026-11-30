namespace AchievementPortfolio.Core;

internal static class AchievementRecordMapper
{
    public static AchievementRecord ToRecord(Achievement achievement)
    {
        return achievement switch
        {
            OlympiadAchievement o => new AchievementRecord
            {
                Kind = "olympiad",
                Id = o.Id,
                Title = o.Title,
                DateAwarded = o.DateAwarded,
                Organization = o.Organization,
                Subject = o.Subject,
                Place = o.Place,
                Level = o.Level
            },
            CourseCertificate c => new AchievementRecord
            {
                Kind = "certificate",
                Id = c.Id,
                Title = c.Title,
                DateAwarded = c.DateAwarded,
                Organization = c.Organization,
                Hours = c.Hours,
                GradePercentage = c.GradePercentage,
                CertificateId = c.CertificateId
            },
            CompletedProject p => new AchievementRecord
            {
                Kind = "project",
                Id = p.Id,
                Title = p.Title,
                DateAwarded = p.DateAwarded,
                Organization = p.Organization,
                RepositoryUrl = p.RepositoryUrl,
                ComplexityLevel = p.ComplexityLevel,
                IsTeamProject = p.IsTeamProject
            },
            _ => throw new NotSupportedException($"Невідомий тип досягнення: {achievement.GetType().Name}")
        };
    }

    public static Achievement FromRecord(AchievementRecord r)
    {
        Achievement item = r.Kind switch
        {
            "olympiad" => new OlympiadAchievement(
                r.Title,
                r.DateAwarded,
                r.Organization,
                r.Subject ?? string.Empty,
                r.Place ?? 1,
                r.Level ?? "Обласний"),
            "certificate" => new CourseCertificate(
                r.Title,
                r.DateAwarded,
                r.Organization,
                r.Hours ?? 1,
                r.GradePercentage ?? 0,
                r.CertificateId ?? string.Empty),
            "project" => new CompletedProject(
                r.Title,
                r.DateAwarded,
                r.Organization,
                r.RepositoryUrl ?? string.Empty,
                r.ComplexityLevel ?? 1,
                r.IsTeamProject ?? false),
            _ => throw new InvalidDataException($"Невідомий вид запису в JSON: {r.Kind}")
        };

        if (r.Id != Guid.Empty)
            item.Id = r.Id;

        return item;
    }
}
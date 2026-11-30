namespace AchievementPortfolio.Core;

internal sealed class AchievementRecordMapper
{
    private readonly AchievementCatalog catalog;

    public AchievementRecordMapper(AchievementCatalog catalog) => this.catalog = catalog;

    public static AchievementRecord ToRecord(Achievement achievement)
    {
        var data = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        achievement.WriteData(data);

        return new AchievementRecord
        {
            Kind = achievement.Kind,
            Id = achievement.Id,
            Title = achievement.Title,
            DateAwarded = achievement.DateAwarded,
            Organization = achievement.Organization,
            Data = data
        };
    }

    public Achievement? FromRecord(AchievementRecord record)
    {
        if (string.IsNullOrWhiteSpace(record.Kind))
            return null;

        var achievement = catalog.Create(record.Kind);
        if (achievement is null)
            return null;

        achievement.Id = record.Id == Guid.Empty ? Guid.NewGuid() : record.Id;
        achievement.Title = record.Title;
        achievement.DateAwarded = record.DateAwarded;
        achievement.Organization = record.Organization;
        achievement.ReadData(record.Data);
        return achievement;
    }
}
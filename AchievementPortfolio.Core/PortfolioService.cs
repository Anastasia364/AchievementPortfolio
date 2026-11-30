namespace AchievementPortfolio.Core;

public class PortfolioService : IRepository<Achievement>
{
    private readonly List<Achievement> _achievements = new();

    public void Add(Achievement item)
    {
        ArgumentNullException.ThrowIfNull(item);

        if (_achievements.Any(a => a.Id == item.Id))
            throw new InvalidOperationException("Досягнення з таким ідентифікатором уже існує.");

        _achievements.Add(item);
    }

    public bool Remove(Guid id)
    {
        var existing = GetById(id);
        if (existing is null)
            return false;

        return _achievements.Remove(existing);
    }

    public Achievement? GetById(Guid id)
    {
        return _achievements.FirstOrDefault(a => a.Id == id);
    }

    public IReadOnlyList<Achievement> GetAll()
    {
        return _achievements.AsReadOnly();
    }

    public IReadOnlyList<Achievement> GetSortedByPointsDescending()
    {
        return _achievements
            .OrderByDescending(a => a.CalculatePoints())
            .ToList()
            .AsReadOnly();
    }

    public IReadOnlyList<T> GetByType<T>() where T : Achievement
    {
        return _achievements
            .OfType<T>()
            .ToList()
            .AsReadOnly();
    }

    public IReadOnlyList<Achievement> SearchByTitle(string keyword)
    {
        if (string.IsNullOrWhiteSpace(keyword))
            return Array.Empty<Achievement>();

        return _achievements
            .Where(a => a.Title.Contains(keyword, StringComparison.OrdinalIgnoreCase))
            .ToList()
            .AsReadOnly();
    }

    public double GetTotalPoints()
    {
        return _achievements.Sum(a => a.CalculatePoints());
    }

    public Achievement? GetTopAchievement()
    {
        return _achievements
            .OrderByDescending(a => a.CalculatePoints())
            .FirstOrDefault();
    }
}
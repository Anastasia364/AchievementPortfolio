using System.Text.Encodings.Web;
using System.Text.Json;

namespace AchievementPortfolio.Core;

public class JsonPortfolioStorage
{
    private readonly JsonSerializerOptions _options = new()
    {
        WriteIndented = true,
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
    };

    public void SaveToFile(string filePath, IEnumerable<Achievement> achievements)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(filePath);
        ArgumentNullException.ThrowIfNull(achievements);

        string json = JsonSerializer.Serialize(achievements.ToList(), _options);
        File.WriteAllText(filePath, json);
    }

    public List<Achievement> LoadFromFile(string filePath)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(filePath);

        if (!File.Exists(filePath))
            return new List<Achievement>();

        string json = File.ReadAllText(filePath);
        if (string.IsNullOrWhiteSpace(json))
            return new List<Achievement>();

        return JsonSerializer.Deserialize<List<Achievement>>(json, _options) ?? new List<Achievement>();
    }
}
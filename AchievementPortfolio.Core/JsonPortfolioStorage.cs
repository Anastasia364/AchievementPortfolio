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

    public string FilePath { get; }

    public JsonPortfolioStorage(string filePath)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(filePath);
        FilePath = filePath;
    }

    public async Task SaveAsync(IEnumerable<Achievement> achievements)
    {
        ArgumentNullException.ThrowIfNull(achievements);

        string? directory = Path.GetDirectoryName(FilePath);
        if (!string.IsNullOrWhiteSpace(directory))
            Directory.CreateDirectory(directory);

        var records = achievements.Select(AchievementRecordMapper.ToRecord).ToList();
        string json = JsonSerializer.Serialize(records, _options);
        await File.WriteAllTextAsync(FilePath, json);
    }

    public async Task<List<Achievement>> LoadAsync()
    {
        if (!File.Exists(FilePath))
            return new List<Achievement>();

        try
        {
            string json = await File.ReadAllTextAsync(FilePath);
            if (string.IsNullOrWhiteSpace(json))
                return new List<Achievement>();

            var records = JsonSerializer.Deserialize<List<AchievementRecord>>(json, _options);
            if (records is null)
                return new List<Achievement>();

            return records.Select(AchievementRecordMapper.FromRecord).ToList();
        }
        catch (Exception ex) when (ex is JsonException or InvalidDataException or ArgumentException)
        {
            throw new InvalidDataException($"Пошкоджений файл портфоліо: {ex.Message}", ex);
        }
    }
}
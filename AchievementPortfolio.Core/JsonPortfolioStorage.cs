using System.Text.Encodings.Web;
using System.Text.Json;

namespace AchievementPortfolio.Core;

public class JsonPortfolioStorage
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true,
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
    };

    private readonly string filePath;
    private readonly AchievementRecordMapper mapper;

    public JsonPortfolioStorage(string filePath) : this(filePath, AchievementCatalog.Default) { }

    public JsonPortfolioStorage(string filePath, AchievementCatalog catalog)
    {
        if (string.IsNullOrWhiteSpace(filePath))
            throw new ArgumentException("Шлях до файлу сховища не може бути порожнім.", nameof(filePath));

        this.filePath = filePath;
        mapper = new AchievementRecordMapper(catalog);
    }

    public string FilePath => filePath;

    public async Task SaveAsync(IEnumerable<Achievement> items)
    {
        string? directory = Path.GetDirectoryName(filePath);
        if (!string.IsNullOrEmpty(directory))
            Directory.CreateDirectory(directory);

        var records = items.Select(AchievementRecordMapper.ToRecord).ToList();
        string tempPath = filePath + ".tmp";

        await using (var stream = new FileStream(tempPath, FileMode.Create, FileAccess.Write, FileShare.None))
        {
            await JsonSerializer.SerializeAsync(stream, records, JsonOptions);
        }

        File.Move(tempPath, filePath, overwrite: true);
    }

    public async Task<IReadOnlyList<Achievement>> LoadAsync()
    {
        if (!File.Exists(filePath))
            return Array.Empty<Achievement>();

        try
        {
            await using var stream = new FileStream(filePath, FileMode.Open, FileAccess.Read, FileShare.Read);
            var records = await JsonSerializer.DeserializeAsync<List<AchievementRecord>>(stream, JsonOptions);

            if (records is null)
                return Array.Empty<Achievement>();

            var result = new List<Achievement>();
            foreach (var record in records)
            {
                var item = mapper.FromRecord(record);
                if (item is not null)
                    result.Add(item);
            }

            return result;
        }
        catch (JsonException ex)
        {
            throw new InvalidDataException($"Файл даних пошкоджено або має невірний формат JSON: {ex.Message}", ex);
        }
    }
}
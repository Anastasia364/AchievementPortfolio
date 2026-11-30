using System.Reflection;

namespace AchievementPortfolio.Core.Plugins;

public static class PluginLoader
{
    public static string DefaultFolder =>
        Path.Combine(AppContext.BaseDirectory, "plugins");

    public static IReadOnlyList<string> LoadInto(AchievementCatalog catalog, string? folder = null)
    {
        folder ??= DefaultFolder;
        var report = new List<string>();
        if (!Directory.Exists(folder))
            return report;

        var files = Directory.GetFiles(folder, "*.dll").OrderBy(f => f);
        foreach (var file in files)
        {
            var name = Path.GetFileName(file);
            try
            {
                var assembly = Assembly.LoadFrom(file);
                var added = catalog.Add(assembly);
                if (added > 0)
                    report.Add($"{name}: різновидів {added}");
            }
            catch (BadImageFormatException)
            {
                report.Add($"{name}: це не збірка .NET");
            }
            catch (Exception ex) when (ex is FileLoadException
                or FileNotFoundException
                or TypeLoadException
                or InvalidOperationException)
            {
                report.Add($"{name}: не завантажено ({ex.Message})");
            }
        }
        return report;
    }
}
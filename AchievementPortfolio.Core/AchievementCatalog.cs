using System.Reflection;

namespace AchievementPortfolio.Core;

public record AchievementKindEntry(string Kind, string Title, Type Type);

public class AchievementCatalog
{
    private readonly Dictionary<string, AchievementKindEntry> byKind =
        new(StringComparer.OrdinalIgnoreCase);

    public static AchievementCatalog Default { get; } = CreateDefault();

    private static AchievementCatalog CreateDefault()
    {
        var catalog = new AchievementCatalog();
        catalog.Add(typeof(Achievement).Assembly);
        return catalog;
    }

    public IReadOnlyCollection<AchievementKindEntry> Kinds => byKind.Values;

    public int Add(Assembly assembly)
    {
        var added = 0;
        foreach (var type in TypesOf(assembly))
        {
            if (type.IsAbstract || !typeof(Achievement).IsAssignableFrom(type))
                continue;

            var attribute = type.GetCustomAttribute<AchievementKindAttribute>(inherit: false);
            if (attribute is null)
                continue;

            if (type.GetConstructor(Type.EmptyTypes) is null)
                throw new InvalidOperationException(
                    $"Класу {type.FullName} потрібен відкритий конструктор без параметрів.");

            byKind[attribute.Kind] =
                new AchievementKindEntry(attribute.Kind, attribute.Title, type);
            added++;
        }
        return added;
    }

    public Achievement? Create(string kind) =>
        byKind.TryGetValue(kind, out var entry)
            ? (Achievement)Activator.CreateInstance(entry.Type)!
            : null;

    private static IEnumerable<Type> TypesOf(Assembly assembly)
    {
        try
        {
            return assembly.GetTypes();
        }
        catch (ReflectionTypeLoadException ex)
        {
            return ex.Types.Where(t => t is not null)!;
        }
    }
}
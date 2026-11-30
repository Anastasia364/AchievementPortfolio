using System.Collections.Concurrent;
using System.Reflection;

namespace AchievementPortfolio.Core;

public static class AchievementKinds
{
    private static readonly ConcurrentDictionary<Type, AchievementKindAttribute> Known = new();

    public static AchievementKindAttribute Describe(Type type) =>
        Known.GetOrAdd(type, Read);

    private static AchievementKindAttribute Read(Type type)
    {
        var attribute = type.GetCustomAttribute<AchievementKindAttribute>(inherit: false);
        if (attribute is null)
            throw new InvalidOperationException(
                $"До класу {type.Name} не додано атрибут [AchievementKind].");
        return attribute;
    }

    public static string Of(Type type) => Describe(type).Kind;
}
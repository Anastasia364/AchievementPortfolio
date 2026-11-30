namespace AchievementPortfolio.Core;

[AttributeUsage(AttributeTargets.Class, AllowMultiple = false, Inherited = false)]
public sealed class AchievementKindAttribute : Attribute
{
    public AchievementKindAttribute(string kind, string title)
    {
        Kind = kind;
        Title = title;
    }

    public string Kind { get; }
    public string Title { get; }
}
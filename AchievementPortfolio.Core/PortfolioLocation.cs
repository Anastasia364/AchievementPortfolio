namespace AchievementPortfolio.Core;

public static class PortfolioLocation
{
    public static string Folder => Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
        "AchievementPortfolio");

    public static string PortfolioFile => Path.Combine(Folder, "portfolio.json");
}
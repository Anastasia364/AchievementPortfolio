using System.Globalization;
using AchievementPortfolio.Core;

namespace AchievementPortfolio.Plugins.Hackathon;

[AchievementKind("hackathon", "Хакатон")]
public class HackathonAchievement : Achievement
{
    public string Nomination { get; set; } = string.Empty;
    public int DurationHours { get; set; } = 48;
    public bool IsWinner { get; set; }

    public HackathonAchievement() { }

    public HackathonAchievement(
        string title,
        DateTime dateAwarded,
        string organization,
        string nomination,
        int durationHours,
        bool isWinner)
        : base(title, dateAwarded, organization)
    {
        Nomination = nomination.Trim();
        DurationHours = durationHours > 0 ? durationHours : 24;
        IsWinner = isWinner;
    }

    public override double CalculatePoints()
    {
        double points = 30.0 + (DurationHours / 12.0) * 5.0;
        if (IsWinner) points += 25.0;
        return Math.Round(points, 1);
    }

    public override string GetSummary() =>
        $"{base.GetSummary()} | Хакатон ({Nomination}, {DurationHours} год, {(IsWinner ? "призер" : "учасник")})";

    public override void WriteData(IDictionary<string, string> data)
    {
        data["nomination"] = Nomination;
        data["durationHours"] = DurationHours.ToString(CultureInfo.InvariantCulture);
        data["isWinner"] = IsWinner ? "true" : "false";
    }

    public override void ReadData(IReadOnlyDictionary<string, string> data)
    {
        Nomination = data.TryGetValue("nomination", out var n) ? n : string.Empty;
        DurationHours = data.TryGetValue("durationHours", out var h) && int.TryParse(h, NumberStyles.Integer, CultureInfo.InvariantCulture, out var parsed)
            ? parsed : 48;
        IsWinner = data.TryGetValue("isWinner", out var w)
            && w.Equals("true", StringComparison.OrdinalIgnoreCase);
    }
}
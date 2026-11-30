using System.Text;
using AchievementPortfolio.Core;

Console.OutputEncoding = Encoding.UTF8;
Console.InputEncoding = Encoding.UTF8;

Console.WriteLine("==========================================================");
Console.WriteLine("   ПОРТФОЛІО ДОСЯГНЕНЬ — ЛАБОРАТОРНА РОБОТА № 2 (ООП)     ");
Console.WriteLine("==========================================================\n");

List<Achievement> portfolio = new()
{
    new OlympiadAchievement(
        title: "Олімпіада з інформатики та програмування",
        dateAwarded: new DateTime(2026, 4, 15),
        organization: "ЖДУ імені Івана Франка",
        subject: "Інформатика",
        place: 1,
        level: "Обласний"
    ),
    new CourseCertificate(
        title: "Інформаційна гігієна під час війни",
        dateAwarded: new DateTime(2025, 12, 1),
        organization: "Prometheus",
        hours: 30,
        gradePercentage: 96.0,
        certificateId: "PROM-2025-8841"
    ),
    new CompletedProject(
        title: "Вебплатформа для обліку навчальних досягнень",
        dateAwarded: new DateTime(2026, 10, 20),
        organization: "Кафедра інформатики та цифрових технологій",
        repositoryUrl: "https://github.com/Anastasia364/AchievementPortfolio",
        complexityLevel: 4,
        isTeamProject: true
    )
};

double totalPoints = 0;

foreach (var item in portfolio)
{
    Console.WriteLine(item.GetSummary());
    totalPoints += item.CalculatePoints();
}

Console.WriteLine("\n----------------------------------------------------------");
Console.WriteLine($"Загальний рейтинг портфоліо: {totalPoints:F1} балів");
Console.WriteLine("----------------------------------------------------------");
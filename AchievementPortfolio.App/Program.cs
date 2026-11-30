using System.Text;
using AchievementPortfolio.Core;

Console.OutputEncoding = Encoding.UTF8;
Console.InputEncoding = Encoding.UTF8;

Console.WriteLine("=================================================================");
Console.WriteLine("   ПОРТФОЛІО ДОСЯГНЕНЬ — ЛАБОРАТОРНА РОБОТА № 4 (ФАЙЛИ JSON)     ");
Console.WriteLine("=================================================================\n");

var service = new PortfolioService();

service.Add(new OlympiadAchievement(
    title: "Олімпіада з інформатики та програмування",
    dateAwarded: new DateTime(2026, 4, 15),
    organization: "ЖДУ імені Івана Франка",
    subject: "Інформатика",
    place: 1,
    level: "Обласний"
));

service.Add(new CourseCertificate(
    title: "Інформаційна гігієна під час війни",
    dateAwarded: new DateTime(2025, 12, 1),
    organization: "Prometheus",
    hours: 30,
    gradePercentage: 96.0,
    certificateId: "PROM-2025-8841"
));

service.Add(new CompletedProject(
    title: "Вебплатформа для обліку навчальних досягнень",
    dateAwarded: new DateTime(2026, 10, 20),
    organization: "Кафедра інформатики та цифрових технологій",
    repositoryUrl: "https://github.com/Anastasia364/AchievementPortfolio",
    complexityLevel: 4,
    isTeamProject: true
));

string filePath = "portfolio.json";
var storage = new JsonPortfolioStorage();

storage.SaveToFile(filePath, service.GetAll());
Console.WriteLine($"1. Портфоліо успішно збережено у файл: {Path.GetFullPath(filePath)}");

var loadedItems = storage.LoadFromFile(filePath);
var restoredService = new PortfolioService();
foreach (var item in loadedItems)
{
    restoredService.Add(item);
}

Console.WriteLine($"\n2. Завантажено записів із файлу: {restoredService.GetAll().Count}");
foreach (var item in restoredService.GetSortedByPointsDescending())
{
    Console.WriteLine($"   • {item.GetSummary()}");
}

Console.WriteLine("\n3. Фрагмент згенерованого JSON-файлу:");
string jsonPreview = File.ReadAllText(filePath);
Console.WriteLine(jsonPreview);

Console.WriteLine("-----------------------------------------------------------------");
Console.WriteLine($"Загальний рейтинг відновленого портфоліо: {restoredService.GetTotalPoints():F1} балів");
Console.WriteLine("-----------------------------------------------------------------");
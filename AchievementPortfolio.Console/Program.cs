using System.Text;
using AchievementPortfolio.Core;

Console.OutputEncoding = Encoding.UTF8;
Console.InputEncoding = Encoding.UTF8;

Console.WriteLine("=================================================================");
Console.WriteLine("   ПОРТФОЛІО ДОСЯГНЕНЬ — ЛАБОРАТОРНА РОБОТА № 3 (ІНТЕРФЕЙСИ)     ");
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

service.Add(new CourseCertificate(
    title: "Основи програмування та Git",
    dateAwarded: new DateTime(2025, 11, 20),
    organization: "Prometheus",
    hours: 40,
    gradePercentage: 92.5,
    certificateId: "PROM-2025-7310"
));

service.Add(new CompletedProject(
    title: "Вебплатформа для обліку навчальних досягнень",
    dateAwarded: new DateTime(2026, 10, 20),
    organization: "Кафедра інформатики та цифрових технологій",
    repositoryUrl: "https://github.com/Anastasia364/AchievementPortfolio",
    complexityLevel: 4,
    isTeamProject: true
));

Console.WriteLine("1. Усі досягнення (відсортовані за спаданням балів):");
foreach (var item in service.GetSortedByPointsDescending())
{
    Console.WriteLine($"   • {item.GetSummary()}");
}

Console.WriteLine($"\n2. Кількість сертифікатів курсів: {service.GetByType<CourseCertificate>().Count}");

Console.WriteLine("\n3. Пошук за словом «Prometheus» / «гігієна»:");
foreach (var found in service.SearchByTitle("гігієна"))
{
    Console.WriteLine($"   -> Знайдено: {found.GetSummary()}");
}

var top = service.GetTopAchievement();
Console.WriteLine("\n-----------------------------------------------------------------");
Console.WriteLine($"Найвагоміше досягнення: {top?.Title} ({top?.CalculatePoints():F1} балів)");
Console.WriteLine($"Загальна кількість записів: {service.GetAll().Count}");
Console.WriteLine($"Загальний рейтинг портфоліо: {service.GetTotalPoints():F1} балів");
Console.WriteLine("-----------------------------------------------------------------");
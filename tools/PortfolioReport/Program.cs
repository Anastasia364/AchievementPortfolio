using System.Text;
using AchievementPortfolio.Core;

Console.OutputEncoding = Encoding.UTF8;

string file = args.Length > 0 ? args[0] : "portfolio.json";
if (!File.Exists(file))
{
    Console.WriteLine($"Файл портфоліо не знайдено: {file}");
    return 1;
}

var storage = new JsonPortfolioStorage(file);
var items = await storage.LoadAsync();

var service = new PortfolioService();
foreach (var item in items)
{
    service.Add(item);
}

Console.WriteLine($"Зведення за файлом: {file}");
Console.WriteLine($"Усього досягнень: {items.Count}");
Console.WriteLine($"Олімпіади: {service.GetByType<OlympiadAchievement>().Count}");
Console.WriteLine($"Сертифікати курсів: {service.GetByType<CourseCertificate>().Count}");
Console.WriteLine($"Виконані проєкти: {service.GetByType<CompletedProject>().Count}");
Console.WriteLine($"Загальний рейтинг: {service.GetTotalPoints():F1} балів");

return 0;
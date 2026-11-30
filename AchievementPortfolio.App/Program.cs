using System.Text;
using AchievementPortfolio.Core;
using AchievementPortfolio.Core.Platform;
using AchievementPortfolio.Core.Plugins;
using Spectre.Console;

Console.OutputEncoding = Encoding.UTF8;
Console.InputEncoding = Encoding.UTF8;

if (args.Contains("--info"))
{
    AnsiConsole.Write(new Panel(new Text(PlatformInfo.Describe()))
    {
        Header = new PanelHeader("Відомості про систему"),
        Border = BoxBorder.Rounded
    });
    return 0;
}

var catalog = AchievementCatalog.Default;
var plugins = PluginLoader.LoadInto(catalog);
foreach (var line in plugins)
    AnsiConsole.MarkupLineInterpolated($"[grey]Складник {line}[/]");

if (args.Contains("--kinds"))
{
    var kinds = new Table { Border = TableBorder.Rounded };
    kinds.AddColumn("Позначка");
    kinds.AddColumn("Назва");
    kinds.AddColumn("Збірка");

    foreach (var kind in catalog.Kinds.OrderBy(k => k.Kind))
        kinds.AddRow(
            new Text(kind.Kind),
            new Text(kind.Title),
            new Text(kind.Type.Assembly.GetName().Name ?? "?"));

    AnsiConsole.Write(kinds);
    AnsiConsole.MarkupLineInterpolated(
        $"[grey]Каталог складників: {PluginLoader.DefaultFolder}[/]");
    return 0;
}

AnsiConsole.Write(new Rule(
    $"[bold cyan]Портфоліо досягнень[/] · {Markup.Escape(PlatformInfo.OsName)}")
{
    Justification = Justify.Left
});

var storage = new JsonPortfolioStorage(PortfolioLocation.PortfolioFile, catalog);

try
{
    if (!File.Exists(storage.FilePath))
    {
        var initialItems = new List<Achievement>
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

        await storage.SaveAsync(initialItems);
        AnsiConsole.MarkupLineInterpolated($"[grey]Створено файл портфоліо: {storage.FilePath}[/]");
    }

    var loaded = await storage.LoadAsync();
    var service = new PortfolioService();
    foreach (var item in loaded)
    {
        service.Add(item);
    }

    while (true)
    {
        AnsiConsole.WriteLine();
        string action = AskMenuAction();

        if (action == "1")
        {
            ShowPortfolioTable(service);
        }
        else if (action == "2")
        {
            var top = service.GetTopAchievement();
            if (top is null)
            {
                AnsiConsole.MarkupLine("[yellow]Портфоліо порожнє.[/]");
            }
            else
            {
                var panel = new Panel(new Text(top.GetSummary()))
                {
                    Header = new PanelHeader($"Найвагоміше досягнення · {Markup.Escape(top.Organization)}"),
                    Border = BoxBorder.Rounded,
                    Expand = true
                };
                AnsiConsole.Write(panel);
                AnsiConsole.MarkupLineInterpolated($"Результат оцінювання: [green]{top.CalculatePoints():F1} балів[/]");
            }
        }
        else if (action == "3")
        {
            string keyword = AskLine("Введіть слово для пошуку в назві");
            var found = service.SearchByTitle(keyword);
            if (found.Count == 0)
            {
                AnsiConsole.MarkupLineInterpolated($"[red]За запитом «{keyword}» нічого не знайдено.[/]");
            }
            else
            {
                AnsiConsole.MarkupLineInterpolated($"[green]Знайдено записів: {found.Count}[/]");
                foreach (var item in found)
                {
                    AnsiConsole.Write(new Text($"  • {item.GetSummary()}\n"));
                }
            }
        }
        else
        {
            AnsiConsole.MarkupLine("[grey]Роботу завершено.[/]");
            break;
        }
    }

    return 0;
}
catch (InvalidDataException ex)
{
    AnsiConsole.MarkupLineInterpolated($"[red]{ex.Message}[/]");
    AnsiConsole.MarkupLine("Виправте або видаліть файл даних.");
    return 1;
}

string AskMenuAction()
{
    var capabilities = AnsiConsole.Profile.Capabilities;
    bool interactive = capabilities.Interactive && !Console.IsInputRedirected;
    bool canSelect = interactive && capabilities.Ansi;

    var options = new[]
    {
        "1. Показати таблицю досягнень та рейтинг",
        "2. Показати найвагоміше досягнення у рамці",
        "3. Пошук досягнення за назвою",
        "4. Вихід"
    };

    if (canSelect)
    {
        string chosen = AnsiConsole.Prompt(
            new SelectionPrompt<string>()
                .Title("Оберіть дію:")
                .AddChoices(options)
                .UseConverter(Markup.Escape));

        AnsiConsole.MarkupLineInterpolated($"Обрано: [blue]{chosen}[/]");
        return chosen[..1];
    }

    foreach (var opt in options)
        AnsiConsole.MarkupLineInterpolated($"  {opt}");

    if (!interactive)
    {
        AnsiConsole.Markup("Номер дії: ");
        return (Console.ReadLine() ?? "4").Trim();
    }

    return AnsiConsole.Prompt(new TextPrompt<string>("Номер дії:").AllowEmpty()).Trim();
}

string AskLine(string promptText)
{
    var capabilities = AnsiConsole.Profile.Capabilities;
    bool interactive = capabilities.Interactive && !Console.IsInputRedirected;

    if (!interactive)
    {
        AnsiConsole.Markup($"{Markup.Escape(promptText)}: ");
        return Console.ReadLine() ?? string.Empty;
    }

    return AnsiConsole.Prompt(new TextPrompt<string>($"{Markup.Escape(promptText)}:").AllowEmpty());
}

void ShowPortfolioTable(PortfolioService portfolioService)
{
    var table = new Table { Border = TableBorder.Rounded };
    table.AddColumn("№");
    table.AddColumn("Тип");
    table.AddColumn("Назва досягнення");
    table.AddColumn("Організація");
    table.AddColumn("Дата");
    table.AddColumn("Бали");

    var sorted = portfolioService.GetSortedByPointsDescending();
    for (int i = 0; i < sorted.Count; i++)
    {
        var item = sorted[i];
        string typeName = AchievementKinds.Describe(item.GetType()).Title;

        table.AddRow(
            new Text((i + 1).ToString()),
            new Text(typeName),
            new Text(item.Title),
            new Text(item.Organization),
            new Text(item.DateAwarded.ToString("dd.MM.yyyy")),
            new Markup($"[green]{item.CalculatePoints():F1}[/]")
        );
    }

    AnsiConsole.Write(table);
    AnsiConsole.MarkupLineInterpolated(
        $"Усього записів: [bold]{sorted.Count}[/] · Загальний рейтинг: [green bold]{portfolioService.GetTotalPoints():F1} балів[/]");
}
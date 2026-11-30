using System.Collections.ObjectModel;
using System.ComponentModel;
using AchievementPortfolio.Core;
using AchievementPortfolio.Core.Platform;
using AchievementPortfolio.Core.Plugins;

namespace AchievementPortfolio.Desktop.ViewModels;

public record AchievementRowViewModel(
    Guid Id,
    string KindTitle,
    string Title,
    string Organization,
    string DateText,
    double Points,
    string Summary);

public class MainViewModel : ObservableBase
{
    private readonly string portfolioFile;
    private PortfolioService service = new();
    private JsonPortfolioStorage? storage;

    private string status = "Завантаження портфоліо…";
    private string searchQuery = "";
    private string feedback = "Оберіть дію або додайте нове досягнення.";
    private bool? lastSuccess;
    private double totalPoints;
    private AchievementRowViewModel? selectedItem;
    private AchievementKindEntry? selectedKind;
    private AchievementInput? currentInput;

    public MainViewModel(string portfolioFile)
    {
        this.portfolioFile = portfolioFile;
        AddCommand = new RelayCommand(AddAchievement, () => CurrentInput is { IsReady: true });
        ShowTopCommand = new RelayCommand(ShowTopAchievement, () => Items.Count > 0);
        RemoveCommand = new RelayCommand(RemoveSelected, () => SelectedItem is not null);
    }

    public ObservableCollection<AchievementRowViewModel> Items { get; } = new();
    public ObservableCollection<AchievementKindEntry> AvailableKinds { get; } = new();

    public string Status
    {
        get => status;
        private set => Set(ref status, value);
    }

    public string SearchQuery
    {
        get => searchQuery;
        set
        {
            if (Set(ref searchQuery, value ?? ""))
                RefreshItems();
        }
    }

    public string Feedback
    {
        get => feedback;
        private set => Set(ref feedback, value);
    }

    public bool IsSuccess => lastSuccess == true;
    public bool IsError => lastSuccess == false;

    public double GoalPoints => 200.0;

    public double TotalPoints
    {
        get => totalPoints;
        private set
        {
            if (Set(ref totalPoints, value))
                Raise(nameof(ProgressSummary));
        }
    }

    public string ProgressSummary =>
        $"Рейтинг: {TotalPoints:F1} / {GoalPoints:F0} балів ({Math.Min(100, TotalPoints / GoalPoints * 100):F0}%)";

    public AchievementRowViewModel? SelectedItem
    {
        get => selectedItem;
        set
        {
            if (Set(ref selectedItem, value))
                RemoveCommand.RaiseCanExecuteChanged();
        }
    }

    public AchievementKindEntry? SelectedKind
    {
        get => selectedKind;
        set
        {
            if (Set(ref selectedKind, value) && value is not null)
                CurrentInput = AchievementInput.For(value);
        }
    }

    public AchievementInput? CurrentInput
    {
        get => currentInput;
        private set
        {
            var old = currentInput;
            if (!Set(ref currentInput, value))
                return;
            if (old is not null)
                old.PropertyChanged -= OnInputChanged;
            if (value is not null)
                value.PropertyChanged += OnInputChanged;
            AddCommand.RaiseCanExecuteChanged();
        }
    }

    public RelayCommand AddCommand { get; }
    public RelayCommand ShowTopCommand { get; }
    public RelayCommand RemoveCommand { get; }

    private void OnInputChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(AchievementInput.IsReady))
            AddCommand.RaiseCanExecuteChanged();
    }

    private void SetFeedback(string message, bool? success)
    {
        Feedback = message;
        lastSuccess = success;
        Raise(nameof(IsSuccess));
        Raise(nameof(IsError));
    }

    public async Task LoadAsync()
    {
        try
        {
            var catalog = AchievementCatalog.Default;
            PluginLoader.LoadInto(catalog);

            AvailableKinds.Clear();
            foreach (var k in catalog.Kinds.OrderBy(x => x.Kind))
                AvailableKinds.Add(k);

            SelectedKind = AvailableKinds.FirstOrDefault();

            storage = new JsonPortfolioStorage(portfolioFile, catalog);
            if (!File.Exists(portfolioFile))
            {
                var initial = new List<Achievement>
                {
                    new OlympiadAchievement("Олімпіада з інформатики та програмування", new DateTime(2026, 4, 15), "ЖДУ імені Івана Франка", "Інформатика", 1, "Обласний"),
                    new CourseCertificate("Інформаційна гігієна під час війни", new DateTime(2025, 12, 1), "Prometheus", 30, 96.0, "PROM-2025-8841"),
                    new CompletedProject("Вебплатформа для обліку навчальних досягнень", new DateTime(2026, 10, 20), "Кафедра інформатики та цифрових технологій", "https://github.com/Anastasia364/AchievementPortfolio", 4, true)
                };
                await storage.SaveAsync(initial);
            }

            var loaded = await storage.LoadAsync();
            foreach (var item in loaded)
                service.Add(item);

            RefreshItems();
            Status = $"ОС: {PlatformInfo.OsName} · Сховище: {portfolioFile}";
            SetFeedback($"Завантажено записів: {service.GetAll().Count}.", true);
        }
        catch (Exception ex)
        {
            Status = "Помилка завантаження портфоліо";
            SetFeedback(ex.Message, false);
        }
    }

    private async void AddAchievement()
    {
        if (CurrentInput is null || storage is null)
            return;

        try
        {
            var created = CurrentInput.Build();
            service.Add(created);
            await storage.SaveAsync(service.GetAll());
            RefreshItems();

            if (SelectedKind is not null)
                CurrentInput = AchievementInput.For(SelectedKind);

            SetFeedback($"Додано: {created.GetSummary()}", true);
        }
        catch (Exception ex)
        {
            SetFeedback($"Не вдалося додати: {ex.Message}", false);
        }
    }

    private void ShowTopAchievement()
    {
        var top = service.GetTopAchievement();
        if (top is null)
        {
            SetFeedback("Портфоліо порожнє.", false);
            return;
        }

        SetFeedback($"Найвагоміше: {top.GetSummary()}", true);
    }

   private async void RemoveSelected()
{
    if (SelectedItem is null || storage is null)
        return;

    string removedTitle = SelectedItem.Title;
    var remaining = service.GetAll()
        .Where(a => a.Id != SelectedItem.Id)
        .ToList();

    await storage.SaveAsync(remaining);
    service = new PortfolioService();
    foreach (var item in remaining)
        service.Add(item);

    RefreshItems();
    SetFeedback($"Видалено запис «{removedTitle}».", false);
}

    private void RefreshItems()
    {
        var source = string.IsNullOrWhiteSpace(SearchQuery)
            ? service.GetSortedByPointsDescending()
            : service.SearchByTitle(SearchQuery)
                     .OrderByDescending(a => a.CalculatePoints())
                     .ToList();

        Items.Clear();
        foreach (var item in source)
        {
            string kindTitle = AchievementKinds.Describe(item.GetType()).Title;
            Items.Add(new AchievementRowViewModel(
                item.Id,
                kindTitle,
                item.Title,
                item.Organization,
                item.DateAwarded.ToString("dd.MM.yyyy"),
                item.CalculatePoints(),
                item.GetSummary()));
        }

        TotalPoints = service.GetTotalPoints();
        ShowTopCommand.RaiseCanExecuteChanged();
        RemoveCommand.RaiseCanExecuteChanged();
    }
}
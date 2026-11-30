# AchievementPortfolio — Портфоліо досягнень

Кросплатформний консольний застосунок на C# (.NET 10) для обліку навчальних досягнень (олімпіади, сертифікати курсів, виконані проєкти) з інтерактивним інтерфейсом на базі `Spectre.Console` та локальним JSON-сховищем.

## Публікація та запуск на різних операційних системах

Для створення самодостатніх збірок під усі три цільові платформи однією командою використовуйте сценарії у корені репозиторію:
* у Windows: `powershell -ExecutionPolicy Bypass -File publish.ps1`
* у Linux / macOS: `./publish.sh`

| RID | Цільова операційна система | Виконуваний файл для запуску |
| --- | --- | --- |
| `win-x64` | Windows (64-розрядні процесори x64) | `publish\win-x64\portfolio.exe` |
| `osx-arm64` | macOS (процесори Apple Silicon M1–M4) | `./publish/osx-arm64/portfolio` |
| `linux-x64` | Linux (64-розрядні дистрибутиви x64) | `./publish/linux-x64/portfolio` |

### Вимоги та особливості запуску на цільовій машині

* **Право на виконання (Linux / macOS):** після перенесення архіву або копіювання файлів необхідно надати дозвіл на запуск виконуваного файлу командою `chmod +x portfolio`.
* **Бібліотека ICU (Linux):** у мінімальних середовищах (WSL або Docker-контейнери) може бути відсутня системна бібліотека інтернаціоналізації ICU, без якої .NET завершує роботу на старті. Для Ubuntu/Debian необхідно встановити пакет `libicu` (наприклад, `sudo apt install -y libicu78`).
* **Карантин завантажених файлів (macOS):** якщо архів завантажено з інтернету, система може заблокувати запуск до зняття атрибута карантину командою `xattr -d com.apple.quarantine portfolio`.
* **Перегляд відомостей про систему:** ключ `--info` (наприклад, `./portfolio --info`) виводить поточну ОС, архітектуру, RID, версію .NET, роздільник шляхів і фактичний шлях до каталогу даних користувача (`%APPDATA%\AchievementPortfolio` у Windows або `~/.config/AchievementPortfolio` у Linux та macOS).
# AchievementPortfolio — Портфоліо досягнень

Крос-платформний застосунок на .NET 10 для обліку навчальних, наукових та проєктних досягнень.

## Архітектура та межа між ядром і оболонками

Рішення побудоване за принципом суворого розділення предметної логіки та інтерфейсу користувача:

- **`AchievementPortfolio.Core`** — бібліотека ядра: моделі досягнень (`OlympiadAchievement`, `CourseCertificate`, `CompletedProject`), підрахунок балів, власний атрибут `[AchievementKind]`, каталог різновидів на базі рефлексії (`AchievementCatalog`), завантажувач зовнішніх складників (`PluginLoader`), сервіс портфоліо (`PortfolioService`) та JSON-сховище (`JsonPortfolioStorage`). Ядро не містить жодного звернення до `Console`, `Spectre.Console` або `Avalonia`.
- **`AchievementPortfolio.App`** — консольна оболонка на базі `Spectre.Console` для роботи з терміналу та перегляду зареєстрованих різновидів (`--kinds`).
- **`AchievementPortfolio.Desktop`** — настільна крос-платформна графічна оболонка на базі **Avalonia UI 11.3** (патерн MVVM: `ObservableBase`, `RelayCommand`, `MainViewModel`, поліморфні способи введення `AchievementInput` із вибором вигляду через `DataTemplate`, смуга поступу та кольоровий відгук стилями).
- **`plugins/AchievementPortfolio.Plugins.Hackathon`** — зовнішній складник (плагін), що додає четвертий різновид досягнення («Хакатон») без перекомпіляції ядра.

## Запуск із вихідного коду

```bash
# Консольна оболонка
dotnet run --project AchievementPortfolio.App

# Перелік різновидів (включно з плагінами)
dotnet run --project AchievementPortfolio.App -- --kinds

# Графічна оболонка (Avalonia UI)
dotnet run --project AchievementPortfolio.Desktop
```

## Публікація під Windows, macOS та Linux

```powershell
# Windows (PowerShell)
./publish.ps1
```

```bash
# Linux / macOS
./publish.sh
```
## Лабораторна робота № 6

- **Приховані типи (`internal`)**: класи `AchievementRecord` та `AchievementRecordMapper` у `AchievementPortfolio.Core` переведено з `public` на `internal`, оскільки вони обслуговують лише проміжний формат JSON-серіалізації всередині сховища `JsonPortfolioStorage` і не входять до відкритого контракту бібліотеки.
- **Межа оболонки**: пакет `Spectre.Console` підключено виключно до `AchievementPortfolio.App`, завдяки чому бібліотека `AchievementPortfolio.Core` не залежить від консольного інтерфейсу й під час переходу на графічну оболонку не зміниться жодним рядком.
## ЛР 7: Публікація під три операційні системи

### Порівняння відомостей про систему (`--info`)

| Параметр | Windows (`win-x64`) | Linux (`linux-x64`, WSL Ubuntu) |
| --- | --- | --- |
| Операційна система | Microsoft Windows 10.0.19045 | Ubuntu 26.04.1 LTS |
| Архітектура процесора | X64 | X64 |
| Ідентифікатор середовища (RID) | `win-x64` | `linux-x64` |
| Версія .NET | .NET 10.0.15 | .NET 10.0.15 |
| Роздільник шляхів | `\` | `/` |
| Каталог застосунку | `C:\Users\Anastasia\AchievementPortfolio\AchievementPortfolio.App\bin\Debug\net10.0\` | `/home/anastasia/portfolio-app/` |
| Каталог даних | `C:\Users\Anastasia\AppData\Roaming\AchievementPortfolio` | `/home/anastasia/.config/AchievementPortfolio` |

### Порівняння розмірів опублікованих збірок

* `win-x64` (самодостатня, `--self-contained true`): **77,95 МБ**
* `linux-x64` (самодостатня, `--self-contained true`): **79,93 МБ**
* `osx-arm64` (самодостатня, `--self-contained true`): **83,85 МБ**
* `linux-x64-dep` (залежна, `--self-contained false`): **1,18 МБ**

Різниця у розмірі (~78 МБ) становить вбудоване середовище виконання .NET Runtime та базові бібліотеки класів. Залежна збірка доречна на серверах або робочих станціях, де вже встановлено .NET 10, тоді як самодостатня потрібна для передавання кінцевим користувачам без попереднього встановлення .NET.

### Досвід запуску на іншій ОС (Ubuntu 26.04.1 LTS у WSL)

1. Після копіювання збірки до рідної файлової системи Linux (`~/portfolio-app`) знадобилося надати файлу право на виконання командою `chmod +x ~/portfolio-app/portfolio`.
2. Під час першого запуску система аварійно завершила роботу (`Aborted`) з повідомленням `Couldn't find a valid ICU package installed on the system`, оскільки мінімальний образ Ubuntu у WSL не містив бібліотеки інтернаціоналізації ICU.
3. Проблему вирішено встановленням пакета `libicu78` (`sudo apt update && sudo apt install -y libicu78`), без увімкнення `InvariantGlobalization`, щоб зберегти коректне сортування та порівняння рядків українською мовою.
4. Після встановлення `libicu78` інтерактивне меню `Spectre.Console`, кольорове форматування та навігація стрілками працювали коректно, а файл `portfolio.json` автоматично створився у каталозі `/home/anastasia/.config/AchievementPortfolio/portfolio.json`.
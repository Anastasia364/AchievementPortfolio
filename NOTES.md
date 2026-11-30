## Лабораторна робота № 6

- **Приховані типи (`internal`)**: класи `AchievementRecord` та `AchievementRecordMapper` у `AchievementPortfolio.Core` переведено з `public` на `internal`, оскільки вони обслуговують лише проміжний формат JSON-серіалізації всередині сховища `JsonPortfolioStorage` і не входять до відкритого контракту бібліотеки.
- **Межа оболонки**: пакет `Spectre.Console` підключено виключно до `AchievementPortfolio.App`, завдяки чому бібліотека `AchievementPortfolio.Core` не залежить від консольного інтерфейсу й під час переходу на графічну оболонку не зміниться жодним рядком.
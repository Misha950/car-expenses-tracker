Структура рішення

car-expenses-tracker/
├── car-expenses-tracker.sln        — файл рішення .NET
├── README.md                       — опис проєкту та інструкція запуску
├── .github/workflows/build.yml     — CI: збірка й тести на GitHub Actions
├── docs/                           — вся документація проєкту
├── interface/                      — макети інтерфейсу (PDF)
├── CarExpensesTracker/             — сам застосунок
│   ├── Program.cs                  — точка входу
│   ├── App.axaml(.cs)              — налаштування застосунку, створення бази
│   ├── ViewLocator.cs              — підбирає екран за назвою ViewModel
│   ├── Models/                     — класи даних: FuelRecord, ServiceRecord, OtherExpense
│   ├── Data/                       — AppDbContext, робота з SQLite через EF Core
│   ├── Services/                   — LogService (журнал у log.txt), ReportService (підсумки за період)
│   ├── ViewModels/                 — логіка екранів: Main, Fuel, Repairs, OtherExpenses, Reports
│   ├── Views/                      — екрани (.axaml)
│   ├── Assets/                     — ресурси (іконки)
│   └── CarExpensesTracker.csproj   — залежності проєкту
└── CarExpensesTracker.Tests/       — автоматичні тести xUnit (24 тести)

Залежності (NuGet)

| Пакет | Навіщо |
|---|---|
| Avalonia 12.1.2 | кросплатформний інтерфейс |
| CommunityToolkit.Mvvm | спрощує написання MVVM |
| Microsoft.EntityFrameworkCore.Sqlite | робота з базою SQLite |
| LiveChartsCore.SkiaSharpView.Avalonia | графіки на екрані звітів |
| xUnit | автоматичні тести (проєкт CarExpensesTracker.Tests) |

Як усе працює разом

View (екран) показує дані й передає дії користувача у ViewModel. ViewModel перевіряє введене, звертається до бази через AppDbContext, а підсумки для звітів бере з ReportService. Помилки показуються користувачу й записуються через LogService у журнал.
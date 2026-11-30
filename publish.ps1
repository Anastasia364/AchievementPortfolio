$ErrorActionPreference = "Stop"

foreach ($rid in @("win-x64", "osx-arm64", "linux-x64")) {
    foreach ($project in @("AchievementPortfolio.App", "AchievementPortfolio.Desktop")) {
        dotnet publish $project -c Release -r $rid --self-contained true -o "publish/$rid/$project"
    }
}
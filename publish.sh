#!/usr/bin/env bash
set -e

for rid in win-x64 osx-arm64 linux-x64; do
  for project in AchievementPortfolio.App AchievementPortfolio.Desktop; do
    dotnet publish "$project" -c Release -r "$rid" --self-contained true -o "publish/$rid/$project"
  done
done

chmod +x publish/*/AchievementPortfolio.App/portfolio publish/*/AchievementPortfolio.Desktop/portfolio-ui 2>/dev/null || true
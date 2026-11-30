#!/usr/bin/env bash
set -euo pipefail

cd "$(dirname "$0")"

for rid in win-x64 osx-arm64 linux-x64; do
    echo "== $rid"
    dotnet publish AchievementPortfolio.App -c Release -r "$rid" \
        --self-contained true -o "publish/$rid"
done

chmod +x publish/linux-x64/portfolio \
    publish/osx-arm64/portfolio 2>/dev/null || true
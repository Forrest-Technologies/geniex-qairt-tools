#!/usr/bin/env bash
# Launcher for the gqt console (macOS / Linux).
set -e
cd "$(dirname "$0")"
exec dotnet run -c Release --project src/QairtTui.App/QairtTui.App.csproj "$@"

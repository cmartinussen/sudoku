# Sudoku MAUI

A cross-platform Sudoku app built with .NET MAUI.

It now also includes a browser-playable web version deployed with GitHub Pages.

## Project Status

This repository contains the initial working app setup and a runnable Windows target.

## Tech Stack

- .NET MAUI
- C#
- .NET 10 target frameworks
- Vanilla HTML, CSS, and JavaScript for the web client
- Vitest for web unit tests
- GitHub Actions for CI and GitHub Pages deployment

## Play Online

GitHub Pages URL:

- https://cmartinussen.github.io/sudoku/

## Prerequisites

- .NET SDK with MAUI workloads installed
- Windows 10/11 for the Windows target

## Build And Run (Windows)

From the repository root:

```powershell
dotnet restore SudokuMaui/SudokuMaui.csproj -p:TargetFramework=net10.0-windows10.0.19041.0
dotnet build SudokuMaui/SudokuMaui.csproj -f net10.0-windows10.0.19041.0 --no-restore
```

Run the app executable:

```powershell
SudokuMaui/bin/Debug/net10.0-windows10.0.19041.0/win-x64/SudokuMaui.exe
```

## Web Version (Local)

The web app files are in the `web/` folder and can be opened directly in a browser.

To run tests:

```powershell
npm.cmd install
npm.cmd test
```

Then open:

- `web/index.html`

## CI And Deployment

- Workflow file: `.github/workflows/ci-pages.yml`
- Tests run on every push and every pull request.
- Deployment runs automatically on pushes to `main`, after tests pass.
- Pages content is published from the `web/` folder via GitHub Actions artifacts.

## Solution Layout

- `soduko.sln` - solution file
- `SudokuMaui/` - MAUI app project
- `SudokuMaui/Game/SudokuEngine.cs` - Sudoku game logic
- `web/` - browser-playable Sudoku app
- `tests/` - web Sudoku engine tests
- `.github/workflows/ci-pages.yml` - CI + Pages workflow

## Notes

- The solution folder uses the name `soduko`.
- The GitHub repository name is `sudoku`.

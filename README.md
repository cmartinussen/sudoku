# Sudoku MAUI

A cross-platform Sudoku app built with .NET MAUI.

## Project Status

This repository contains the initial working app setup and a runnable Windows target.

## Tech Stack

- .NET MAUI
- C#
- .NET 10 target frameworks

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

## Solution Layout

- `soduko.sln` - solution file
- `SudokuMaui/` - MAUI app project
- `SudokuMaui/Game/SudokuEngine.cs` - Sudoku game logic

## Notes

- The solution folder uses the name `soduko`.
- The GitHub repository name is `sudoku`.

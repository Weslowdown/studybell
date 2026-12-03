# Contributing to StudyBell

Thank you for helping make focused study easier.

## Development

StudyBell targets Windows and .NET 9.

```powershell
dotnet build -c Release
dotnet run --project tests/StudyBell.Tests/StudyBell.Tests.csproj -c Release
```

Run the desktop app:

```powershell
dotnet run --project StudyBell.csproj
```

## Product boundaries

StudyBell must never:

- force sound on a muted iPhone;
- bypass iOS Focus or Do Not Disturb;
- claim that offline devices will receive an immediate notification;
- collect keyboard contents, screen contents, or conversation text.

Changes that violate these boundaries will not be accepted.

## Pull requests

Keep pull requests focused. Explain the user problem, the behavior change, and
how it was tested. Include a screenshot for visual changes when practical.


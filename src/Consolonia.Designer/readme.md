# Consolonia.Designer

> ⚠️ **EXPERIMENTAL.** This package is part of [Consolonia Labs](https://github.com/Consolonia/Consolonia.Labs), a set of experimental tools that are not part of the core Consolonia project. Its behavior may change or break between releases.

This package adds Consolonia support for design-time previews.

## Usage
```csharp
[STAThread]
private static void Main(string[] args)
{
    BuildAvaloniaApp()
        .StartWithConsoleLifetime(args);
}

public static AppBuilder BuildAvaloniaApp()
    => AppBuilder.Configure<App>()
        .UseConsoloniaDesigner()
        .UseAutoDetectedConsole()
        .LogToException();
```


# Consolonia.Labs.Templates

> ⚠️ **EXPERIMENTAL.** These templates are part of [Consolonia Labs](https://github.com/Consolonia/Consolonia.Labs): experimental tools that are not part of the core Consolonia project and are not officially supported. For the supported templates, see [Consolonia.Templates](https://www.nuget.org/packages/Consolonia.Templates).

## Installation
```
dotnet new install Consolonia.Labs.Templates
```

## Templates

### `consolonia.browserapp` and `consolonia.browserapp.images`
A browser head for a Consolonia app. It runs the app in a web browser on WebAssembly, drawn by [xterm.js](https://xtermjs.org/), using [Consolonia.Browser](https://www.nuget.org/packages/Consolonia.Browser). Run it in the folder that holds your app's project (`MyApp`) and your other heads (`MyApp.Console`, `MyApp.Desktop`, ...):

```
dotnet new consolonia.browserapp --app MyApp
```

If your app uses Skia or Consolonia.Imaging (`UseSkia()`, `UseConsoloniaImaging()`), use `consolonia.browserapp.images` instead. It takes the same options and also links Skia into the .NET runtime, which needs the `wasm-tools` workload for the SDK doing the build. `consolonia.browserapp` needs no workload.

| Option | Description |
|--------|-------------|
| `--app` | **Required.** Name of your app's project, in a folder of the same name: `MyApp` for `MyApp/MyApp.csproj`. Creates `MyApp.Browser/MyApp.Browser.csproj`, which references it and starts it with `MyApp.Program.BuildAvaloniaApp()`. |
| `--namespace` | Namespace of your app's `Program` class, if it isn't the project name: `--app Edit.NET --namespace EditNET`. Defaults to `--app`. |
| `-f`, `--framework` | Target framework: `sdk` (default) targets the framework of the SDK that builds it, so the `wasm-tools` workload for `.images` always matches; or `net8.0` to `net11.0`. It can be newer than your app's. |

#### Your app's `Program.cs`
The browser head starts your app with its `BuildAvaloniaApp()`, so that method holds the setup every head shares, and each head picks its own console. `BuildAvaloniaApp()` must be `public` and must not call `UseAutoDetectedConsole()`; call that in `Main`, along with other desktop-only extras such as `WithDeveloperTools()`:

```csharp
public static class Program
{
    private static void Main(string[] args)
    {
        BuildAvaloniaApp()
            .UseAutoDetectedConsole()
            .StartWithConsoleLifetime(args);
    }

    public static AppBuilder BuildAvaloniaApp()
    {
        return AppBuilder.Configure<App>()
            .UseConsolonia()
            .LogToException();
    }
}
```

The browser head's `Program.cs` is then just:

```csharp
await global::MyApp.Program.BuildAvaloniaApp()
    .StartBrowserConsoleAsync(args);
```

If `UseAutoDetectedConsole()` stays in `BuildAvaloniaApp()`, the browser app fails at startup with a `PlatformNotSupportedException`.

#### Running it
The new project is added to the solution in that folder or above it, if there is one. Run it with `dotnet run --project MyApp.Browser`, or set it as the startup project and press F5 to debug it in the browser.

The page shows your app in a terminal window with a title bar and a footer. Edit `wwwroot/index.html` to change it, and point the footer's Source link at your repository.

The generated project references the Consolonia.Browser version from the same Labs release as this template. Consolonia.Browser needs at least the Consolonia version it was built against, so an app on an older Consolonia is lifted to that version.

To deploy it, publish: `dotnet publish -c Release -o <folder>`. The site is `<folder>/wwwroot`. Host it on any static web server.

#### Limitations
The app runs on the browser's single main thread: `async`/`await` works, but blocking waits and new threads don't, and heavy work in `Task.Run` freezes the app. The generated project's readme has the details and the other limitations.

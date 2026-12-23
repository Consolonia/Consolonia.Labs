# Consolonia.Labs.Templates

> ⚠️ **EXPERIMENTAL.** These templates are part of [Consolonia Labs](https://github.com/Consolonia/Consolonia.Labs): experimental tools that are not part of the core Consolonia project and are not officially supported. They ship as prerelease versions only. For the supported templates, see [Consolonia.Templates](https://www.nuget.org/packages/Consolonia.Templates).

## Installation
The package only has prerelease versions, so give the version you want:
```
dotnet new install Consolonia.Labs.Templates::<version>
```

## Templates

### `consolonia.browserapp`
A browser head for a Consolonia app. It runs the app in a web browser on WebAssembly, drawn by [xterm.js](https://xtermjs.org/), using [Consolonia.Browser](https://www.nuget.org/packages/Consolonia.Browser). Add it next to your other heads (`MyApp.Console`, `MyApp.Desktop`, ...):

```
dotnet new consolonia.browserapp -n MyApp.Browser --app ../MyApp/MyApp.csproj --appType MyApp.App
```

| Option | Description |
|--------|-------------|
| `--app` | Path to the project that contains your `App`, relative to the new project. Without it, the project has a commented-out reference to fill in. |
| `--appType` | Full name of your `Application` class. Defaults to `App`. |

The generated project references the Consolonia.Browser version from the same Labs release as this template. Your app must use the Consolonia version that Consolonia.Browser was built for.

Then:
1. Copy the builder calls from your console head's `Program.cs` into the new `Program.cs`, leaving out desktop-only ones such as `UseAutoDetectedConsole()` and `WithDeveloperTools()`.
2. Publish: `dotnet publish -c Release -o <folder>`. The site is `<folder>/wwwroot`. Host it on any static web server.

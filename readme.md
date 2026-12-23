![logo](https://raw.githubusercontent.com/tomlm/ConsoloniaContent/main/Logo.png)

# Consolonia Labs

Consolonia Labs is where experimental tools and libraries for [Consolonia](https://github.com/Consolonia/Consolonia) live. Nothing here is part of the core Consolonia project.

> [!WARNING]
> **Everything in this repository is experimental.** These packages are not supported the way core Consolonia is. Their APIs and behavior may change or break between releases, and a package may be dropped without notice. Don't depend on them for production work.

If an experiment proves itself, it may graduate into the core Consolonia project.

## What's here

| Project | Package | Description |
|---------|---------|-------------|
| [Consolonia.PreviewHost](src/Consolonia.PreviewHost/readme.md) | [`Consolonia.PreviewHost`](https://www.nuget.org/packages/Consolonia.PreviewHost) (dotnet tool) | Shows a live preview of Consolonia `.axaml` files in the terminal and updates it as you edit. |
| [Consolonia.Browser](src/Consolonia.Browser/readme.md) | [`Consolonia.Browser`](https://www.nuget.org/packages/Consolonia.Browser) | Runs Consolonia apps in a web browser: compiled to WebAssembly and drawn by xterm.js. |
| [Consolonia.Labs.Templates](src/Consolonia.Labs.Templates/readme.md) | [`Consolonia.Labs.Templates`](https://www.nuget.org/packages/Consolonia.Labs.Templates) (prerelease only) | `dotnet new` templates. `consolonia.browserapp` adds a browser head to your app, using Consolonia.Browser. |
| [Consolonia.Designer](src/Consolonia.Designer/readme.md) | not published | Design-time preview support for IDE XAML previewers. It renders Consolonia views through Consolonia.PreviewHost. |

## Versions

Labs builds against a specific Consolonia release, set in [`Directory.Build.props`](Directory.Build.props):

- `ConsoloniaPackageVersion`: the Consolonia package version the projects reference.
- `AvaloniaVersion`: the Avalonia version that Consolonia release requires.
- `ConsoloniaVersion`: the version prefix for the Labs packages. Labs packages are versioned to match the Consolonia release they target.

## Building

```
dotnet build src/Consolonia.Labs.sln
```

## Contributing

Ideas and experiments are welcome. See [contributing.md](contributing.md). For anything about core Consolonia, use the [Consolonia repository](https://github.com/Consolonia/Consolonia).

## License

[MIT](LICENSE)

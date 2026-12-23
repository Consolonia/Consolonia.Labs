# Consolonia.Browser

> ⚠️ **EXPERIMENTAL.** This package is part of [Consolonia Labs](https://github.com/Consolonia/Consolonia.Labs), a set of experimental tools that are not part of the core Consolonia project. Its behavior may change or break between releases.

Runs Consolonia applications in a web browser: the app is compiled to WebAssembly and drawn by [xterm.js](https://xtermjs.org/). No server-side process is needed.

## Usage
In a `Microsoft.NET.Sdk.WebAssembly` project (runtime identifier `browser-wasm`):

```csharp
await AppBuilder.Configure<App>()
    .UseConsolonia()
    .StartBrowserConsoleAsync(args);
```

Before starting .NET, the page creates the terminal, loads the fit addon (and optionally the unicode11 and clipboard addons), and registers it:

```js
globalThis.consolonia = { terminal, fitAddon };
```

See the `Consolonia.Gallery.Browser` project in the [Consolonia repository](https://github.com/Consolonia/Consolonia) for a complete page.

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

The easiest way to start is the `consolonia.browserapp` template from [Consolonia.Labs.Templates](../Consolonia.Labs.Templates/readme.md), which creates a browser head with a complete page:

```
dotnet new consolonia.browserapp --app MyApp
```

The head starts your app with `MyApp.Program.BuildAvaloniaApp()`, so keep `UseAutoDetectedConsole()` out of that method and call it in `Main`; the template's readme shows the layout.

xterm.js's webgl addon is optional too, and draws faster than its default renderer.

### Images
To draw images as real pixels, use Consolonia.Imaging in your app (`UseConsoloniaImaging()`), and load and register `@xterm/addon-image` in the page:

```js
const imageAddon = new ImageAddon({ sixelSupport: true, iipSupport: false });
terminal.loadAddon(imageAddon);
globalThis.consolonia = { terminal, fitAddon, imageAddon };
```

- **Use version 0.9.0.** Consolonia.Browser scales images to the terminal's cells through private members of the addon. With a version it doesn't recognize, it logs a warning and images may leave gaps.
- **If the first image hides all the text,** the GPU is drawing the addon's desynchronized canvas as opaque ([xtermjs/xterm.js#5766](https://github.com/xtermjs/xterm.js/pull/5766) fixes it, but isn't in a stable release yet). Copy the `getContext` workaround from the template's [`main.js`](../Consolonia.Labs.Templates/ConsoloniaBrowserAppTemplate/AppName.Browser/wwwroot/main.js).

The `consolonia.browserapp.images` template sets all of this up.

## Limitations
- **One thread:** the app, its rendering and the page share the browser's main thread. Consolonia.Browser doesn't support multithreaded WebAssembly (`WasmEnableThreads`).
  - `async`/`await` and `Task.Delay` work as usual.
  - `Task.Run` works, but its code runs on the same thread: heavy work in it freezes the app. Split long work up with `await Task.Delay(1)`, which lets input and drawing through.
  - Blocking on unfinished work (`Task.Wait()`, `.Result`, `GetAwaiter().GetResult()`) and starting a `Thread` don't work. Use `await` instead.
- **No AOT:** leave `RunAOTCompilation` off. It makes Consolonia apps crash at startup, with a Mono assertion in the browser console.
- **Files and processes:** the app sees only an in-memory file system, and can't start other processes.
- **Clipboard:** the app can copy to the system clipboard but can't read it. Pasting works through the browser's own paste.
- **Keys:** xterm.js reports no key releases and no Alt on its own.

## Versions
Consolonia.Browser needs at least the Consolonia version it was built against. An app on an older Consolonia is lifted to that version.

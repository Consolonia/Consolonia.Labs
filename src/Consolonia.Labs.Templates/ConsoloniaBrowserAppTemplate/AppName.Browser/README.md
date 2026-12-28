# APP_NAME.Browser

> ⚠️ **EXPERIMENTAL.** Created from the `TEMPLATE_NAME` template in [Consolonia Labs](https://github.com/Consolonia/Consolonia.Labs). Consolonia.Browser is not officially supported.

This project runs your Consolonia app in a web browser: compiled to WebAssembly and drawn by [xterm.js](https://xtermjs.org/), with no server-side process.

## Finish the setup
1. **Check the app reference.** `--app Foo` references `../Foo/Foo.csproj` and starts it with `Foo.Program.BuildAvaloniaApp()`. If your app lives elsewhere, fix the `ProjectReference` in `APP_NAME.Browser.csproj` and the call in `Program.cs`. By default the project targets the framework of the SDK that builds it (net10.0 on SDK 10, net11.0 on SDK 11), which can be newer than your app's; `--framework` picks another.
2. **Keep the console out of `BuildAvaloniaApp()`.** The browser head shares your app's `BuildAvaloniaApp()`, so it must be `public` and must not pick a console. Call `UseAutoDetectedConsole()` (and desktop-only extras such as `WithDeveloperTools()`) in your console head's `Main` instead:
   ```csharp
   private static void Main(string[] args) =>
       BuildAvaloniaApp()
           .UseAutoDetectedConsole()
           .StartWithConsoleLifetime(args);
   ```
3. **Browser-only differences:** guard code that can't work in a browser tab (exiting the process, blocking waits, threads, real file access) with `OperatingSystem.IsBrowser()`. See [Limitations](#limitations).

## Run it
`dotnet run` starts the WebAssembly dev server and prints the URL to open.

**Debugging:** set this project as the startup project and press F5 in Visual Studio. `Properties/launchSettings.json` opens the browser and attaches the debugger to the app's C# code.

## Sample files
Put files in `wwwroot/samples/` to ship them with the app. They appear in the app's in-memory file system at `/samples`, so `File.OpenRead("samples/cat.png")` and the open-file dialog find them. This needs net11 or later. The file system lives in memory: changes are lost on reload, and the user's own disk isn't reachable.

## Publish
```
dotnet publish -c Release -o <folder>
```
Publishing trims the .NET libraries (`TrimMode` `partial`). If something works with `dotnet run` but not when published, suspect trimming first. Publishing with `-p:PublishTrimmed=false` is a quick way to check.

`<folder>/wwwroot` is the site. Host it on any static web server. For GitHub Pages, drop the `*.br`/`*.gz` files (Pages compresses on its own) and add an empty `.nojekyll` file, without which Pages drops `_framework`.

## The page
`wwwroot/index.html` and `wwwroot/main.js` load xterm.js and its addons from jsDelivr, register the terminal as `globalThis.consolonia`, and start .NET. Change them as you like.

- **Around the terminal:** `index.html` draws a window with a title bar and a footer. Edit them as you like, and point the footer's Source link at your repository. The terminal fills the space they leave and refits when its size changes. Give `#terminal` a height (flex or fixed) and no padding.
<!--#if (images) -->
- **Images:** with `UseConsoloniaImaging()` in your app's `BuildAvaloniaApp()`, images are drawn as real pixels (sixel) by `@xterm/addon-image`. `main.js` and Consolonia.Browser work around problems in version 0.9.0 of that addon, so check that images still look right if you change its version.
- **Skia:** this project links Skia into the .NET runtime (`WasmBuildNative`). That needs the `wasm-tools` workload for the SDK doing the build (the build error names the one to install) and makes Debug builds slower. On net11 it also references SkiaSharp 4, because Avalonia 12's SkiaSharp 3 has no WebAssembly build for net11's Emscripten.
<!--#else -->
- **Images and Skia:** this project has neither. If your app uses `UseSkia()` or `UseConsoloniaImaging()`, create its browser head with `consolonia.browserapp.images` instead.
<!--#endif -->

## Limitations
- **One thread:** the app, its rendering and the page share the browser's main thread. Consolonia.Browser doesn't support multithreaded WebAssembly (`WasmEnableThreads`).
  - `async`/`await` and `Task.Delay` work as usual.
  - `Task.Run` works, but its code runs on the same thread: heavy work in it freezes the app. Split long work up with `await Task.Delay(1)`, which lets input and drawing through.
  - Blocking on unfinished work (`Task.Wait()`, `.Result`, `GetAwaiter().GetResult()`) and starting a `Thread` don't work. Use `await` instead.
- **No AOT:** leave `RunAOTCompilation` off. It makes Consolonia apps crash at startup, with a Mono assertion in the browser console.
- **Clipboard:** copying works through OSC 52 and xterm's clipboard addon. Pasting works through the browser's own paste. The app can't read the system clipboard.
- **Keys:** xterm.js reports no key releases and no Alt on its own.
- **Files and processes:** the app sees only an in-memory file system, and can't start other processes.

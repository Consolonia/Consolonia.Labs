# ConsoloniaBrowserAppTemplate

> ⚠️ **EXPERIMENTAL.** Created from the `consolonia.browserapp` template in [Consolonia Labs](https://github.com/Consolonia/Consolonia.Labs). Consolonia.Browser is not officially supported.

This project runs your Consolonia app in a web browser: compiled to WebAssembly and drawn by [xterm.js](https://xtermjs.org/), with no server-side process.

## Finish the setup
1. **Reference your app.** If you didn't pass `--app`, add a `ProjectReference` to the project that contains your `App` in `ConsoloniaBrowserAppTemplate.csproj`.
2. **Start it the way your console head does.** Copy the builder calls from your console head's `Program.cs` into `Program.cs`, leaving out desktop-only ones such as `UseAutoDetectedConsole()` and `WithDeveloperTools()`.
3. **Internal `App`?** If your `App` class is `internal`, add `<InternalsVisibleTo Include="ConsoloniaBrowserAppTemplate" />` to its project.
4. **Browser-only differences:** guard code that can't work in a browser tab (exiting the process, blocking waits, threads, real file access) with `OperatingSystem.IsBrowser()`.

## Publish
```
dotnet publish -c Release -o <folder>
```
`<folder>/wwwroot` is the site. Host it on any static web server. For GitHub Pages, drop the `*.br`/`*.gz` files (Pages compresses on its own) and add an empty `.nojekyll` file, without which Pages drops `_framework`.

## The page
`wwwroot/index.html` and `wwwroot/main.js` load xterm.js and its fit, unicode11, clipboard, image and webgl addons from jsDelivr, register the terminal as `globalThis.consolonia`, and start .NET. Change them as you like.

- **Images:** when the page registers `@xterm/addon-image`, Consolonia draws decoded images as real pixels (sixel).
- **Skia (opt-in):** for apps that call `UseSkia()`, for example to decode images, add `.UseSkia()` before `.UseConsolonia()` and publish with `-p:BrowserSkia=true`. This needs the `wasm-tools` workload and adds about 1 MB (brotli).

## Known gaps
- **Clipboard:** copying works through OSC 52 and xterm's clipboard addon. Pasting works through the browser's own paste. The app can't read the system clipboard.
- **Keys:** xterm.js reports no key releases and no Alt on its own.
- **Files:** the app sees the browser's empty in-memory filesystem.

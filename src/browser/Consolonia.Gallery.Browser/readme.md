# Consolonia.Gallery.Browser

> ⚠️ **EXPERIMENTAL.** Part of [Consolonia Labs](https://github.com/Consolonia/Consolonia.Labs). This is a sample, not a package.

The [Consolonia Gallery](https://www.nuget.org/packages/Consolonia.Gallery) running in a web browser through [Consolonia.Browser](../../Consolonia.Browser/readme.md): compiled to WebAssembly and drawn by [xterm.js](https://xtermjs.org/).

**Live demo:** https://consolonia.github.io/Consolonia/

## How the gallery is referenced

The gallery comes from the published `Consolonia.Gallery` NuGet package, at `ConsoloniaPackageVersion`. That package is a dotnet tool, and NuGet doesn't let a project reference a tool package (`NU1212`). So the project downloads it with `PackageDownload` and references the `Consolonia.Gallery.dll` inside it directly. The gallery's own dependencies are ordinary package references at the same versions.

The gallery's `App` is internal, so `Program.cs` creates it by name.

## Page

`wwwroot/index.html` and `main.js` load xterm.js and its fit, unicode11, clipboard, image and webgl addons from jsDelivr.

- **Images:** when the page registers `@xterm/addon-image`, the console reports sixel support and the measured cell size, so decoded images are drawn as real pixels.
- **Skia is opt-in:** `dotnet publish -c Release -p:GallerySkia=true` links Skia so the Image page can decode pictures. That build needs the `wasm-tools-net8` workload and adds about 1 MB (brotli). The default build needs no workload.

## Publishing the demo

GitHub Pages serves the `gh-pages` branch of the Consolonia repo, which holds only the published site. To update it:

1. `dotnet publish src/browser/Consolonia.Gallery.Browser -c Release -p:GallerySkia=true -o <folder>`. This needs the `wasm-tools-net8` workload for the SDK that runs it.
2. Copy `<folder>/wwwroot` into a checkout of `gh-pages`, without the `*.br`/`*.gz` files (Pages gzips on its own), and keep `.nojekyll` (without it, Pages drops `_framework`).
3. Commit and push `gh-pages`.

## Size

About 4.9 MB brotli (6.3 MB gzip, 15.8 MB raw) for `_framework`, or 5.9 MB brotli with `GallerySkia`. These figures were measured before the move, when the sample referenced the gallery as a project and so also pulled in AvaloniaUI.DiagnosticsSupport and Avalonia.DesignerSupport, about 0.4 MB.

## Known gaps

- **Image page** shows pictures only in a `GallerySkia` build.
- **Animations → Pause IO** does nothing: there is no other program to hand the terminal to, and honouring it would block on a task, which single-threaded WASM can't do.
- **Storage** browses the empty in-memory WASM filesystem.
- **Clipboard:** copying works through OSC 52 and xterm's clipboard addon. Pasting works through the browser's own paste (bracketed). The app can't read the system clipboard.
- **Keys:** xterm.js reports no key releases and no Alt on its own.

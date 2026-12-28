using System.Runtime.Versioning;
using Avalonia;
using Consolonia;

[assembly: SupportedOSPlatform("browser")]

namespace ROOT_NAMESPACE.Browser
{
    internal static class Program
    {
        /// <summary>
        ///     Starts your app in the browser, drawn by xterm.js (see wwwroot/main.js).
        /// </summary>
        /// <remarks>
        ///     Uses your app's BuildAvaloniaApp(), which must be public and leave the console to each head:
        ///     call UseAutoDetectedConsole() (and WithDeveloperTools()) in your console head's Main, not there.
        /// </remarks>
        private static async Task Main(string[] args)
        {
            await global::ROOT_NAMESPACE.Program.BuildAvaloniaApp()
                .StartBrowserConsoleAsync(args);
        }
    }
}

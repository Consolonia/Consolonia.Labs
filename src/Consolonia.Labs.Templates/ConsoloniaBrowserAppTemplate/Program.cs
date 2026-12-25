using System.Runtime.Versioning;
using Avalonia;
using Consolonia;

[assembly: SupportedOSPlatform("browser")]

namespace ConsoloniaBrowserAppTemplate
{
    internal static class Program
    {
        /// <summary>
        ///     Starts your app in the browser, drawn by xterm.js (see wwwroot/main.js).
        /// </summary>
        /// <remarks>
        ///     Copy the builder calls from your console head's Program.cs (UseConsoloniaImaging(), WithConsoleFonts(), ...),
        ///     leaving out desktop-only ones such as UseAutoDetectedConsole() and WithDeveloperTools().
        ///     If your App class is internal, add &lt;InternalsVisibleTo Include="ConsoloniaBrowserAppTemplate" /&gt; to its project.
        /// </remarks>
        private static async Task Main(string[] args)
        {
            await AppBuilder.Configure<global::APP_TYPE>()
                .LogToException()
                .UseConsolonia()
                .StartBrowserConsoleAsync(args);
        }
    }
}

#!/usr/bin/env dotnet-script
#r "nuget: CShell, 3.3.0"
global using static CShellNet.Globals;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using System.Xml.Linq;
using CShellNet;

// Packs the Labs packages into a local feed, installs Consolonia.Labs.Templates from it, and adds the feed to your
// user NuGet config so Consolonia.Browser restores from it in every project.
//
//   dotnet script install-local.csx
//   dotnet script install-local.csx -- --uninstall
//   dotnet script install-local.csx -- --test-dir:S:\temp\browsertest
//   dotnet script install-local.csx -- --test-dir:S:\temp\browsertest --serve

Cli.For(Args)
    .Description("Packs the Labs packages into a local feed, installs Consolonia.Labs.Templates from it, and adds the " +
                 "feed to your user NuGet config for Consolonia.Browser. Each run uses the next build number, so NuGet " +
                 "never reuses a stale cached Consolonia.Browser.")
    .Option(out string feed, "the local feed folder; defaults to %TEMP%\\consolonia-labs-feed")
    .Option(out string testDir, "also create a solution with a consolonia.app and a consolonia.browserapp head here, and publish it")
    .Switch(out bool serve, "with --test-dir, run the head with dotnet run instead of publishing it")
    .Switch(out bool uninstall, "remove the template and take the feed out of your NuGet config")
    .Parse();

feed ??= Path.Combine(Path.GetTempPath(), "consolonia-labs-feed");
Echo = false;

var src = Path.GetFullPath(Path.Combine(ScriptFolder(), ".."));
var nugetConfig = OperatingSystem.IsWindows()
    ? Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "NuGet", "NuGet.Config")
    : Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), ".nuget", "NuGet", "NuGet.Config");

if (uninstall)
{
    Exec("dotnet", "new", "uninstall", "Consolonia.Labs.Templates");
    SetFeed(nugetConfig, feed, add: false);
    Done($"Removed the template and the consolonia-labs-local source from {nugetConfig}.");
    return;
}

// Next build number after the newest package in the feed.
Directory.CreateDirectory(feed);
var build = Directory.GetFiles(feed, "Consolonia.Labs.Templates.*.nupkg")
    .Select(f => Regex.Match(Path.GetFileName(f), @"\.(\d+)\.nupkg$"))
    .Where(m => m.Success)
    .Select(m => int.Parse(m.Groups[1].Value))
    .DefaultIfEmpty(899)
    .Max() + 1;

Step($"Packing build {build} into {feed}");
Dotnet("pack", Path.Combine(src, "Consolonia.Labs.sln"), "-c", "Release", $"-p:BUILD_VERSION={build}", "-o", feed, "-nologo", "-v", "q");

var templates = Directory.GetFiles(feed, $"Consolonia.Labs.Templates.*.{build}.nupkg").FirstOrDefault()
    ?? throw new Exception($"No Consolonia.Labs.Templates package for build {build} in {feed}");
var version = Path.GetFileNameWithoutExtension(templates)["Consolonia.Labs.Templates.".Length..];

Step($"Installing Consolonia.Labs.Templates {version}");
Exec("dotnet", "new", "uninstall", "Consolonia.Labs.Templates");
Dotnet("new", "install", templates);

SetFeed(nugetConfig, feed, add: true);
Done($"Installed. Consolonia.Browser {version} now restores from {feed} (source consolonia-labs-local in {nugetConfig}).");
if (testDir == null)
    return;

// consolonia.app comes from Consolonia.Templates.
if (!(await Run("dotnet", "new", "list", "consolonia.app").AsString()).Contains("consolonia.app"))
    Dotnet("new", "install", "Consolonia.Templates");

testDir = Path.GetFullPath(testDir);
if (Directory.Exists(testDir)) throw new Exception($"{testDir} already exists; pass a new folder.");
Directory.CreateDirectory(testDir);
cd(testDir);

Step("Creating MyApp, MyApp.Browser and their solution");
Dotnet("new", "sln", "-n", "MyApp");
Dotnet("new", "consolonia.app", "-n", "MyApp", "-o", "MyApp");
Dotnet("sln", "add", "MyApp/MyApp.csproj");
// The template adds MyApp.Browser to the solution itself.
Dotnet("new", "consolonia.browserapp", "--app", "MyApp");

// Put the app on the Consolonia version Labs builds against, so packages aren't mixed.
var consolonia = (await Run("dotnet", "msbuild", Path.Combine(src, "Consolonia.Browser", "Consolonia.Browser.csproj"),
    "-getProperty:ConsoloniaPackageVersion", "-nologo").AsString()).Trim();
// The browser head shares BuildAvaloniaApp(), so the console moves to Main (consolonia.app on NuGet doesn't do this yet).
var program = Path.Combine(testDir, "MyApp", "Program.cs");
File.WriteAllText(program, File.ReadAllText(program)
    .Replace("                .UseAutoDetectedConsole()\n", "").Replace("                .UseAutoDetectedConsole()\r\n", "")
    .Replace("BuildAvaloniaApp()\n                .StartWithConsoleLifetime", "BuildAvaloniaApp()\n                .UseAutoDetectedConsole()\n                .StartWithConsoleLifetime")
    .Replace("BuildAvaloniaApp()\r\n                .StartWithConsoleLifetime", "BuildAvaloniaApp()\r\n                .UseAutoDetectedConsole()\r\n                .StartWithConsoleLifetime"));
var csproj = Path.Combine(testDir, "MyApp", "MyApp.csproj");
File.WriteAllText(csproj, Regex.Replace(File.ReadAllText(csproj),
    "(<PackageReference Include=\"Consolonia\" Version=\")[^\"]*(\")", $"${{1}}{consolonia}${{2}}"));

if (serve)
{
    Done("Running MyApp.Browser (Ctrl+C to stop)");
    Exec("dotnet", "run", "--project", Path.Combine(testDir, "MyApp.Browser"));
}
else
{
    Step("Publishing MyApp.Browser");
    Dotnet("publish", "MyApp.Browser", "-c", "Release", "-o", "MyApp.Browser/bin/site", "-nologo", "-v", "q");
    Done($"Published. Run it with: dotnet run --project {Path.Combine(testDir, "MyApp.Browser")}");
}

// Adds the feed to the user NuGet config, or takes it out. With package source mapping on, only Consolonia.Browser
// comes from it; everything else still comes from where the config already sends it.
static void SetFeed(string configPath, string feed, bool add)
{
    const string source = "consolonia-labs-local";
    var doc = File.Exists(configPath)
        ? XDocument.Load(configPath, LoadOptions.PreserveWhitespace)
        : new XDocument(new XElement("configuration"));
    var root = doc.Root!;
    var sources = root.Element("packageSources");
    if (sources == null) root.Add(sources = new XElement("packageSources"));
    var mapping = root.Element("packageSourceMapping");

    RemoveKeyed(sources, "add", source);
    if (mapping != null) RemoveKeyed(mapping, "packageSource", source);

    if (add)
    {
        AddIndented(sources, new XElement("add", new XAttribute("key", source), new XAttribute("value", feed)));
        if (mapping != null)
            AddIndented(mapping, new XElement("packageSource", new XAttribute("key", source),
                new XElement("package", new XAttribute("pattern", "Consolonia.Browser"))));
    }

    Directory.CreateDirectory(Path.GetDirectoryName(configPath)!);
    doc.Save(configPath);
}

// Removes the element with that key, and the line break in front of it.
static void RemoveKeyed(XElement parent, string name, string key)
{
    foreach (var e in parent.Elements(name).Where(e => (string)e.Attribute("key") == key).ToList())
    {
        if (e.PreviousNode is XText text && string.IsNullOrWhiteSpace(text.Value)) text.Remove();
        e.Remove();
    }
}

// Adds the element on its own line, indented one level deeper than its parent.
static void AddIndented(XElement parent, XElement child)
{
    var indent = new string(' ', 2 * (parent.Ancestors().Count() + 1));
    if (parent.LastNode is XText closing && string.IsNullOrWhiteSpace(closing.Value))
        closing.AddBeforeSelf(new XText("\n" + indent), child);
    else
        parent.Add(new XText("\n" + indent), child, new XText("\n" + indent[2..]));
}

static string ScriptFolder([CallerFilePath] string path = "") => Path.GetDirectoryName(path);

static void Dotnet(params object[] args)
{
    var exitCode = Exec("dotnet", args);
    if (exitCode != 0) throw new Exception($"dotnet {string.Join(" ", args)} failed with exit code {exitCode}");
}

static void Step(string text) => WriteColor(text, ConsoleColor.Cyan);

static void Done(string text) => WriteColor(text, ConsoleColor.Green);

static void WriteColor(string text, ConsoleColor color)
{
    Console.ForegroundColor = color;
    Console.WriteLine(text);
    Console.ResetColor();
}

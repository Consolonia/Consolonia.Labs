using System.Reflection;
using System.Runtime.Loader;

namespace Consolonia.PreviewHost
{
    /// <summary>
    ///     Loads a previewed project's assembly together with its dependencies from that project's output folder.
    /// </summary>
    /// <remarks>
    ///     Assemblies the host already ships (Avalonia, Consolonia, ...) are shared with the host so that the
    ///     previewed controls use the same types as the host. Everything else (for example Consolonia.ManagedWindows
    ///     or Avalonia.Controls.DataGrid) is resolved through the project's .deps.json. Assemblies are loaded from
    ///     memory so the project's build output is not locked while the previewer runs.
    /// </remarks>
    public class CustomAssemblyLoadContext : AssemblyLoadContext
    {
        private static readonly HashSet<string> HostAssemblies = GetHostAssemblyNames();

        private readonly AssemblyDependencyResolver _resolver;

        public CustomAssemblyLoadContext(string mainAssemblyPath)
            : base(Path.GetFileNameWithoutExtension(mainAssemblyPath), true)
        {
            _resolver = new AssemblyDependencyResolver(mainAssemblyPath);
        }

        public Assembly LoadMainAssembly(string mainAssemblyPath)
        {
            Assembly main = LoadFromStream(new MemoryStream(File.ReadAllBytes(mainAssemblyPath)));
            LoadDependencyClosure(main);
            return main;
        }

        /// <summary>
        ///     Avalonia's runtime XAML compiler snapshots AppDomain.GetAssemblies() the first time it runs and only
        ///     finds assemblies by name inside that snapshot, so dependencies that the CLR would otherwise load lazily
        ///     (Consolonia.ManagedWindows, Avalonia.Controls.DataGrid, ...) have to be loaded up front.
        /// </summary>
        private void LoadDependencyClosure(Assembly root)
        {
            var visited = new HashSet<string>(StringComparer.OrdinalIgnoreCase) { root.GetName().Name! };
            var pending = new Queue<Assembly>();
            pending.Enqueue(root);
            while (pending.Count > 0)
                foreach (AssemblyName reference in pending.Dequeue().GetReferencedAssemblies())
                {
                    if (reference.Name == null || !visited.Add(reference.Name))
                        continue;
#pragma warning disable CA1031 // a dependency that can't be loaded only matters if the XAML uses it
                    try
                    {
                        pending.Enqueue(LoadFromAssemblyName(reference));
                    }
                    catch (Exception)
                    {
                        // ignore
                    }
#pragma warning restore CA1031
                }
        }

        protected override Assembly? Load(AssemblyName assemblyName)
        {
            // share what the host already has, so types unify with the host
            if (assemblyName.Name == null || HostAssemblies.Contains(assemblyName.Name))
                return null;

            string? path = _resolver.ResolveAssemblyToPath(assemblyName);
            return path == null ? null : LoadFromStream(new MemoryStream(File.ReadAllBytes(path)));
        }

        protected override IntPtr LoadUnmanagedDll(string unmanagedDllName)
        {
            string? path = _resolver.ResolveUnmanagedDllToPath(unmanagedDllName);
            return path == null ? IntPtr.Zero : LoadUnmanagedDllFromPath(path);
        }

        private static HashSet<string> GetHostAssemblyNames()
        {
            string tpa = (string?)AppContext.GetData("TRUSTED_PLATFORM_ASSEMBLIES") ?? string.Empty;
            return tpa.Split(Path.PathSeparator, StringSplitOptions.RemoveEmptyEntries)
                .Select(Path.GetFileNameWithoutExtension)
                .ToHashSet(StringComparer.OrdinalIgnoreCase)!;
        }
    }
}
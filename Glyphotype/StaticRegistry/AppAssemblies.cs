namespace Glyphotype.StaticRegistry;

/// <summary>
/// The assemblies shipped alongside the running one - how an app finds what its consumer assemblies supply (their Glyph
/// types, a <see cref="ICorpusDefinition"/>, a lowering engine) without referring to any of them by name.
/// </summary>
public static class AppAssemblies
{
    static readonly Lazy<List<Type>> _types = new(LoadTypes);

    /// <summary>Every loadable type across the AppDomain, once every managed assembly beside the running one is loaded into it.</summary>
    public static IReadOnlyList<Type> Types => _types.Value;

    /// <summary>
    /// A new instance of the one concrete implementation of <typeparamref name="T"/> among <see cref="Types"/> that has a
    /// public constructor needing no arguments (none, or only optional ones, left at their defaults), or null if there is none.
    /// Throws if there's more than one, since nothing says which is meant.
    /// </summary>
    public static T CreateSingle<T>() where T : class
    {
        var candidates = Types
            .Where(x => typeof(T).IsAssignableFrom(x) && x.IsClass && !x.IsAbstract && !x.IsGenericTypeDefinition)
            .Select(x => x.GetConstructors().FirstOrDefault(c => c.GetParameters().All(p => p.IsOptional)))
            .Where(x => x is not null)
            .ToList();

        return candidates.Count switch
        {
            0 => null,
            1 => (T)candidates[0].Invoke(candidates[0].GetParameters().Select(x => x.DefaultValue).ToArray()),
            _ => throw new InvalidOperationException(
                $"More than one {typeof(T).Name} ships with the app ({string.Join(", ", candidates.Select(x => x.DeclaringType.FullName))}): there should be one."),
        };
    }

    /// <summary>The loadable types of <paramref name="assembly"/>: all of them, or those that did load where some didn't.</summary>
    public static IEnumerable<Type> GetLoadableTypes(Assembly assembly)
    {
        try
        {
            return assembly.GetTypes();
        }
        catch (ReflectionTypeLoadException e)
        {
            return e.Types.Where(t => t != null);
        }
    }

    static List<Type> LoadTypes()
    {
        var loadedPaths = AppDomain.CurrentDomain.GetAssemblies()
            .Where(a => !a.IsDynamic && !string.IsNullOrEmpty(a.Location))
            .Select(a => a.Location)
            .ToHashSet(StringComparer.OrdinalIgnoreCase);

        foreach (var dllPath in Directory.GetFiles(AppContext.BaseDirectory, "*.dll"))
        {
            if (loadedPaths.Contains(dllPath))
                continue;

            try
            {
                Assembly.LoadFrom(dllPath);
            }
            catch
            {
                // Not every DLL in the output directory is a managed assembly we can load; skip those.
            }
        }

        return AppDomain.CurrentDomain.GetAssemblies()
            .Where(a => !a.IsDynamic)
            .SelectMany(GetLoadableTypes)
            .ToList();
    }
}

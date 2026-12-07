using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace Glyphotype;

/// <summary>
/// The application-wide configuration Glyphotype itself reads, bound from the <c>GlobalSettings</c>
/// section of the host's appsettings files. Resolved once, on first use, by <see cref="Current"/> - see
/// there for why this loads itself rather than being handed in by a host.
/// </summary>
public class GlobalSettings
{
    const string _sectionName = nameof(GlobalSettings);
    const string _baseFileName = "appsettings";

    /// <summary>Whether a corpus's documents with no text are read too - a hint to its <see cref="Interfaces.IDocumentRepository"/>.</summary>
    public bool IncludeEmptyDocuments { get; init; }

    /// <summary>
    /// Whether an agent writing glyphs documents each one it adds or changes: its <see cref="GlyphDocumentation"/> -
    /// a summary of what it's for, a corpus document it's meant for, and the text there it captures. When true, the
    /// agent is told to, and its tools remind it of a glyph without all three - never refusing one.
    /// </summary>
    public bool AgentDocumentsGlyphs { get; init; }

    /// <summary>
    /// The settings this process is running under, resolved on first access and fixed thereafter.
    /// <para>
    /// Self-loading rather than host-injected because it's what <see cref="GlyphGrammar.Default"/> is built
    /// under, and that's reached statically - built at whatever moment some caller first touches it, with
    /// nothing reliably able to run *before* that to hand settings in. Reading the same appsettings the host
    /// reads is the same move <see cref="GlyphGrammar.Default"/> makes for Glyph types: go look at what shipped
    /// next to the executing assembly and work it out. Any other <see cref="GlyphGrammar"/> takes its settings
    /// explicitly, and never reads this.
    /// </para>
    /// </summary>
    public static GlobalSettings Current { get; } = Load();

    /// <summary>
    /// Binds <see cref="Current"/> from the <c>GlobalSettings</c> section of <c>appsettings.json</c>
    /// overlaid with <c>appsettings.{environment}.json</c>, both looked for next to the executing
    /// assembly (where the build drops them). Mirrors the layering a generic host would apply, so a
    /// host binding the same section through <c>IConfiguration</c> would land on the same values.
    /// </summary>
    static GlobalSettings Load() =>
        ReadSection<GlobalSettings>(_sectionName, _baseFileName)
            ?? throw new InvalidOperationException(
                $"No '{_sectionName}' section was found in any of [{string.Join(", ", GetFileNamesInPrecedenceOrder(_baseFileName))}] " +
                $"under {AppContext.BaseDirectory}.");

    /// <summary>
    /// The <paramref name="sectionName"/> section of <c>{baseFileName}.json</c> overlaid with <c>{baseFileName}.{environment}.json</c>,
    /// both looked for next to the executing assembly, as <typeparamref name="T"/> - or null where neither has it. How a consumer
    /// assembly reads settings of its own (a corpus's database, say), from a file it ships beside itself, the way
    /// <see cref="Current"/> reads the app's.
    /// </summary>
    public static T ReadSection<T>(string sectionName, string baseFileName) where T : class
    {
        JObject merged = null;

        foreach (var fileName in GetFileNamesInPrecedenceOrder(baseFileName))
        {
            var section = ReadSection(Path.Combine(AppContext.BaseDirectory, fileName), sectionName);

            if (section == null)
                continue;

            if (merged == null)
                merged = section;
            else
                // Later files win key by key, exactly as a layered IConfiguration would resolve them -
                // an environment overlay that only sets one key leaves the rest of the base file intact.
                merged.Merge(section, new JsonMergeSettings { MergeArrayHandling = MergeArrayHandling.Replace });
        }

        return merged?.ToObject<T>();
    }

    /// <summary>
    /// The base file, then the environment-specific overlay if one is named - lowest precedence first,
    /// since <see cref="Load"/> merges in the order this yields.
    /// </summary>
    static IEnumerable<string> GetFileNamesInPrecedenceOrder(string baseFileName)
    {
        yield return $"{baseFileName}.json";

        if (GetEnvironmentName() is string environmentName)
            yield return $"{baseFileName}.{environmentName}.json";
    }

    /// <summary>
    /// The host environment name, or null if unset. Checks both variables the generic host does, so a web
    /// host (ASPNETCORE_) and a console host (DOTNET_) each resolve the overlay they'd expect.
    /// </summary>
    static string GetEnvironmentName()
    {
        var environmentName =
            Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT")
            ?? Environment.GetEnvironmentVariable("DOTNET_ENVIRONMENT");

        return string.IsNullOrWhiteSpace(environmentName) ? null : environmentName;
    }

    /// <summary>
    /// The <paramref name="sectionName"/> object out of <paramref name="filePath"/>, or null if the file doesn't
    /// exist or carries no such section. A file that exists but can't be parsed is an error rather than a
    /// silent miss: falling back to defaults there would quietly change how the corpus tokenizes.
    /// </summary>
    static JObject ReadSection(string filePath, string sectionName)
    {
        if (!File.Exists(filePath))
            return null;

        JObject root;

        try
        {
            root = JObject.Parse(File.ReadAllText(filePath));
        }
        catch (JsonException e)
        {
            throw new InvalidOperationException($"Could not parse {filePath} while loading {sectionName}.", e);
        }

        return root[sectionName] as JObject;
    }
}

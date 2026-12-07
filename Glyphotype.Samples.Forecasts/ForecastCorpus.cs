namespace Glyphotype.Samples.Forecasts;

/// <summary>
/// The sample corpus: seven-day text forecasts for a handful of places, one document per forecast period, one volume
/// per place. Read from <c>Corpus/Forecasts.txt</c>, embedded in this assembly, so the sample runs with nothing to set up.
/// </summary>
public sealed class ForecastCorpus : ICorpusDefinition
{
    public string Name => "Forecasts";

    public string Description => "the text of each period of a seven-day weather forecast";

    public string VolumesDescription => "places, by number";

    public string GlyphSourceDirectory { get; } = Path.Combine(ICorpusDefinition.SourceFolder(), "GlyphDefinitions");

    public string GlyphSourceNamespace => "Glyphotype.Samples.Forecasts.GlyphDefinitions";

    public string Guidance => ForecastRepository.ReadResource("Guidance.md");

    public IDocumentRepository CreateRepository(GlobalSettings settings) => new ForecastRepository();
}

/// <summary>One forecast period: "Harbor Point, Tuesday Night", and what's forecast for it.</summary>
public sealed record ForecastPeriod(string Name, string Text, int? Volume) : IDocument;

/// <summary>The forecasts in <c>Corpus/Forecasts.txt</c>: each <c>## Place</c> heading starts a volume, and each <c>Period: text</c> line under it is a document.</summary>
public sealed class ForecastRepository : IDocumentRepository
{
    static readonly Lazy<(List<IDocument> Documents, Dictionary<int, string> Places)> _corpus = new(Read);

    public Task<List<IDocument>> GetDocumentsAsync() =>
        Task.FromResult(_corpus.Value.Documents.ToList());

    public Task<List<IDocument>> GetDocumentsAsync(params int[] volumes) =>
        Task.FromResult(_corpus.Value.Documents.Where(x => volumes.Contains(x.Volume ?? 0)).ToList());

    public int[] GetVolumes() => [.. _corpus.Value.Places.Keys.Order()];

    public IReadOnlyDictionary<int, string> GetVolumeNames() => _corpus.Value.Places;

    internal static string ReadResource(string name)
    {
        using var stream = typeof(ForecastRepository).Assembly.GetManifestResourceStream(name)
            ?? throw new InvalidOperationException($"{name} isn't embedded in {typeof(ForecastRepository).Assembly.GetName().Name}");
        using var reader = new StreamReader(stream);

        return reader.ReadToEnd();
    }

    static (List<IDocument>, Dictionary<int, string>) Read()
    {
        var documents = new List<IDocument>();
        var places = new Dictionary<int, string>();

        foreach (var raw in ReadResource("Forecasts.txt").Split('\n'))
        {
            var line = raw.Trim();

            if (line.StartsWith("## "))
                places[places.Count + 1] = line[3..].Trim();
            else if (line.Length > 0 && !line.StartsWith('#') && places.Count > 0 && line.IndexOf(": ") is var colon and > 0)
                documents.Add(new ForecastPeriod($"{places[places.Count]}, {line[..colon]}", line[(colon + 2)..], places.Count));
        }

        return (documents, places);
    }
}

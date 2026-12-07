using Glyphotype.Samples.Forecasts;

namespace Glyphotype.Tests;

/// <summary>
/// The forecasts sample (Glyphotype.Samples.Forecasts): its corpus reads, and its starter grammar captures every sentence
/// but the few it deliberately leaves for a first session in the app to take on.
/// </summary>
public class SampleCorpusTests
{
    static readonly GlyphGrammar _grammar = GlyphGrammar.FromAssemblies([typeof(ForecastCorpus).Assembly]);

    static async Task<List<(string Document, string Signature)>> TokenizeAllAsync()
    {
        var documents = await new ForecastCorpus().CreateRepository(settings: null).GetDocumentsAsync();

        return documents
            .SelectMany(document => document.GetFormattedLines().SelectMany(line => _grammar.Tokenize(line).Select(unit => (document.Name, GlyphSignature.Of(unit)))))
            .ToList();
    }

    [Fact]
    public async Task The_corpus_reads_as_forty_periods_across_five_places()
    {
        var repository = new ForecastCorpus().CreateRepository(settings: null);

        Assert.Equal(40, (await repository.GetDocumentsAsync()).Count);
        Assert.Equal([1, 2, 3, 4, 5], repository.GetVolumes());
        Assert.Equal("Cedar Falls", repository.GetVolumeNames()[3]);
        Assert.Equal(8, (await repository.GetDocumentsAsync(3)).Count);
    }

    [Fact]
    public async Task The_starter_grammar_leaves_only_the_sentences_meant_for_a_first_session()
    {
        var unmatched = (await TokenizeAllAsync()).Select(x => x.Signature).Where(x => x.StartsWith('«')).Distinct().Order(StringComparer.Ordinal);

        Assert.Equal(
            [
                "«breezy»",
                "«heat index values as high as 102»",
                "«sunny and hot, with a high near 88»",
                "«widespread haze»",
                "«wind chill values as low as -15»",
                "«wind chill values as low as zero»",
            ],
            unmatched);
    }

    [Theory]
    [InlineData("Harbor Point, Wednesday", "GustyWind{Direction=South, Speed=WindSpeed{SpeedRange{From=15, To=20}}, Gusts=30}")]
    [InlineData("Harbor Point, Wednesday", "WeatherLikelyMainly{Weather=Showers, When=TimeLimit{Mainly=True, Bound=Before, Time=TimeOfDay{Noon}}}")]
    [InlineData("Harbor Point, Tonight", "WeatherInPlaces{Coverage=Patchy, Weather=Fog, When=TimeLimit{Bound=After, Time=TimeOfDay{ClockTime{Hour=2, Meridiem=Am}}}}")]
    [InlineData("Cedar Falls, Monday", "NewAmount{Measure=Snow, Amount=Amount{InchRange{From=2, To=4}}}")]
    public async Task A_sentence_is_captured_with_its_meaning(string document, string signature)
    {
        Assert.Contains((document, signature), await TokenizeAllAsync());
    }
}

namespace Glyphotype.Samples.Forecasts.GlyphDefinitions;

/// <summary>What an amount measures: "new rainfall amounts", "new snow accumulation".</summary>
public enum AmountMeasure
{
    [RegexPattern("rainfall amounts")]
    Rainfall,

    [RegexPattern("precipitation amounts")]
    Precipitation,

    [RegexPattern("snow accumulation")]
    Snow,
}

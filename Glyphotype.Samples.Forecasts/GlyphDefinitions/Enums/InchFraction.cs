namespace Glyphotype.Samples.Forecasts.GlyphDefinitions;

/// <summary>A fraction of an inch, as an amount of rain is written: "between a tenth and quarter of an inch".</summary>
public enum InchFraction
{
    [RegexPattern("a tenth")]
    Tenth,

    [RegexPattern("(a )?quarter")]
    Quarter,

    [RegexPattern("a half")]
    Half,

    [RegexPattern("three quarters")]
    ThreeQuarters,
}

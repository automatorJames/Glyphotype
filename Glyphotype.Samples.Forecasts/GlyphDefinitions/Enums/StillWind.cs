namespace Glyphotype.Samples.Forecasts.GlyphDefinitions;

/// <summary>A wind too light to have a direction or speed: "calm wind", "light and variable wind".</summary>
public enum StillWind
{
    Calm,

    [RegexPattern("light and variable")]
    LightAndVariable,
}

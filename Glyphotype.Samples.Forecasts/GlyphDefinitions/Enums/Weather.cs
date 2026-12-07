namespace Glyphotype.Samples.Forecasts.GlyphDefinitions;

/// <summary>What might fall, or hang in the air: "showers", "snow showers", "rain and snow", "fog".</summary>
public enum Weather
{
    Rain,
    Snow,
    Showers,
    Thunderstorms,
    SnowShowers,

    [RegexPattern("rain and snow")]
    RainAndSnow,

    [RegexPattern("showers and thunderstorms")]
    ShowersAndThunderstorms,

    Fog,
}

namespace Glyphotype.Samples.Forecasts.GlyphDefinitions;

/// <summary>Weather that may happen: "a chance of showers after 11pm", "a slight chance of snow showers".</summary>
/// <exampledoc>Harbor Point, Tuesday Night</exampledoc>
/// <examplecapture>a chance of showers after 11pm</examplecapture>
public class ChanceOfWeather : Glyph
{
    public override Nib[] Nibs => ["a", Prop(Slight), "chance of", Prop(Weather), Prop(When)];

    [RegexPattern("slight")]
    public bool Slight { get; set; }
    public Weather Weather { get; set; }
    [Optional]
    public TimeLimit When { get; set; }
}

/// <summary>Weather that probably will happen: "rain and snow likely", "snow likely after midnight".</summary>
/// <exampledoc>Summit Pass, Wednesday Night</exampledoc>
/// <examplecapture>snow likely after midnight</examplecapture>
public class WeatherLikely : Glyph
{
    public override Nib[] Nibs => [Prop(Weather), "likely", Prop(When)];

    public Weather Weather { get; set; }
    [Optional]
    public TimeLimit When { get; set; }
}

/// <summary>
/// Weather that probably will happen, set off from when it's most likely: "showers likely, mainly before noon". Its own
/// glyph rather than an optional comma in <see cref="WeatherLikely"/>, since an optional part can't yet open with a comma.
/// </summary>
/// <exampledoc>Harbor Point, Wednesday</exampledoc>
/// <examplecapture>showers likely, mainly before noon</examplecapture>
public class WeatherLikelyMainly : Glyph
{
    public override Nib[] Nibs => [Prop(Weather), "likely", ",", Prop(When)];

    public Weather Weather { get; set; }
    public TimeLimit When { get; set; }
}

/// <summary>Weather over part of the area: "patchy fog after 2am", "isolated thunderstorms after noon".</summary>
/// <exampledoc>Harbor Point, Tonight</exampledoc>
/// <examplecapture>patchy fog after 2am</examplecapture>
public class WeatherInPlaces : Glyph
{
    public override Nib[] Nibs => [Prop(Coverage), Prop(Weather), Prop(When)];

    public Coverage Coverage { get; set; }
    public Weather Weather { get; set; }
    [Optional]
    public TimeLimit When { get; set; }
}

/// <summary>Weather that will happen, said by itself: "snow", "showers and thunderstorms".</summary>
/// <exampledoc>Cedar Falls, Monday</exampledoc>
/// <examplecapture>snow</examplecapture>
public class WeatherExpected : Glyph
{
    public override Nib[] Nibs => [Prop(Weather)];

    public Weather Weather { get; set; }
}

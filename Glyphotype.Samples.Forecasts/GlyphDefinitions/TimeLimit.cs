namespace Glyphotype.Samples.Forecasts.GlyphDefinitions;

/// <summary>When in the period weather is expected: "after 2am", "mainly before noon".</summary>
/// <exampledoc>Harbor Point, Wednesday</exampledoc>
/// <examplecapture>mainly before noon</examplecapture>
[Dependent]
public class TimeLimit : Glyph
{
    public override Nib[] Nibs => [Prop(Mainly), Prop(Bound), Prop(Time)];

    [RegexPattern("mainly")]
    public bool Mainly { get; set; }
    public TimeBound Bound { get; set; }
    public TimeOfDay Time { get; set; }
}

/// <summary>A time of day: on the clock, "11pm", or named, "midnight".</summary>
/// <exampledoc>Harbor Point, Tuesday Night</exampledoc>
/// <examplecapture>11pm</examplecapture>
[Dependent]
public class TimeOfDay : GlyphOneOf
{
    public ClockTime Clock { get; set; }
    public NamedTime? Named { get; set; }
}

/// <summary>An hour on the clock, written with no space before its "am" or "pm": "2am".</summary>
/// <exampledoc>Harbor Point, Tonight</exampledoc>
/// <examplecapture>2am</examplecapture>
[Dependent]
public class ClockTime : Glyph
{
    public override Joiner Joiner => Joiner.None;
    public override Nib[] Nibs => [Prop(Hour), Prop(Meridiem)];

    public int Hour { get; set; }
    public Meridiem Meridiem { get; set; }
}

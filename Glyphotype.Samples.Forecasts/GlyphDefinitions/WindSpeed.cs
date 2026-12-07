namespace Glyphotype.Samples.Forecasts.GlyphDefinitions;

/// <summary>How fast a wind blows: a range, "5 to 10 mph", or one speed, "around 5 mph".</summary>
/// <exampledoc>Harbor Point, Monday</exampledoc>
/// <examplecapture>5 to 10 mph</examplecapture>
[Dependent]
public class WindSpeed : GlyphOneOf
{
    public SpeedRange Range { get; set; }
    public SpeedAround Around { get; set; }
}

/// <summary>A range of wind speeds: "15 to 20 mph".</summary>
/// <exampledoc>Harbor Point, Wednesday</exampledoc>
/// <examplecapture>15 to 20 mph</examplecapture>
[Dependent]
public class SpeedRange : Glyph
{
    public override Nib[] Nibs => [Prop(From), "to", Prop(To), "mph"];

    public int From { get; set; }
    public int To { get; set; }
}

/// <summary>One wind speed, hedged: "around 5 mph".</summary>
/// <exampledoc>Harbor Point, Tonight</exampledoc>
/// <examplecapture>around 5 mph</examplecapture>
[Dependent]
public class SpeedAround : Glyph
{
    public override Nib[] Nibs => ["around", Prop(Mph), "mph"];

    public int Mph { get; set; }
}

namespace Glyphotype.Samples.Forecasts.GlyphDefinitions;

/// <summary>The chance of measurable precipitation, as a percentage: "chance of precipitation is 30%".</summary>
/// <exampledoc>Harbor Point, Tuesday Night</exampledoc>
/// <examplecapture>chance of precipitation is 30%</examplecapture>
public class PrecipitationChance : Glyph
{
    public override Nib[] Nibs => ["chance of precipitation is", Prop(Chance)];

    public Percentage Chance { get; set; }
}

/// <summary>A percentage, written with no space before its sign: "30%".</summary>
/// <exampledoc>Harbor Point, Tuesday Night</exampledoc>
/// <examplecapture>30%</examplecapture>
[Dependent]
public class Percentage : Glyph
{
    public override Joiner Joiner => Joiner.None;
    public override Nib[] Nibs => [Prop(Percent), "%"];

    public int Percent { get; set; }
}

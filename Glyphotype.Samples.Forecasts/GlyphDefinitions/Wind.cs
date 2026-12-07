namespace Glyphotype.Samples.Forecasts.GlyphDefinitions;

/// <summary>The wind's direction and speed: "west wind 5 to 10 mph", "southwest wind around 5 mph".</summary>
/// <exampledoc>Harbor Point, Monday</exampledoc>
/// <examplecapture>west wind 5 to 10 mph</examplecapture>
public class Wind : Glyph
{
    public override Nib[] Nibs => [Prop(Direction), "wind", Prop(Speed)];

    public CompassDirection Direction { get; set; }
    public WindSpeed Speed { get; set; }
}

/// <summary>
/// A wind that gusts: "south wind 15 to 20 mph, with gusts as high as 30 mph". Its own glyph rather than an optional
/// tail on <see cref="Wind"/>, since an optional part can't yet open with the comma that joins it on.
/// </summary>
/// <exampledoc>Harbor Point, Wednesday</exampledoc>
/// <examplecapture>south wind 15 to 20 mph, with gusts as high as 30 mph</examplecapture>
public class GustyWind : Glyph
{
    public override Nib[] Nibs => [Prop(Direction), "wind", Prop(Speed), ",", "with gusts as high as", Prop(Gusts), "mph"];

    public CompassDirection Direction { get; set; }
    public WindSpeed Speed { get; set; }
    public int Gusts { get; set; }
}

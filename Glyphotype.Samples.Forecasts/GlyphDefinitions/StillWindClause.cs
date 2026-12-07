namespace Glyphotype.Samples.Forecasts.GlyphDefinitions;

/// <summary>A wind with no direction or speed to give: "calm wind", "light and variable wind".</summary>
/// <exampledoc>Mesa Verde Junction, Tonight</exampledoc>
/// <examplecapture>light and variable wind</examplecapture>
public class StillWindClause : Glyph
{
    public override Nib[] Nibs => [Prop(Wind), "wind"];

    public StillWind Wind { get; set; }
}

/// <summary>A still wind picking up later in the period: "calm wind becoming southwest 5 to 10 mph in the afternoon".</summary>
/// <exampledoc>Mesa Verde Junction, Monday</exampledoc>
/// <examplecapture>calm wind becoming southwest 5 to 10 mph in the afternoon</examplecapture>
public class WindPickingUp : Glyph
{
    public override Nib[] Nibs => [Prop(From), "wind becoming", Prop(Direction), Prop(Speed), "in the", Prop(When)];

    public StillWind From { get; set; }
    public CompassDirection Direction { get; set; }
    public WindSpeed Speed { get; set; }
    public DayPart When { get; set; }
}

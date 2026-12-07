namespace Glyphotype.Samples.Forecasts.GlyphDefinitions;

/// <summary>A forecast temperature: "high near 64", "low around 48".</summary>
/// <exampledoc>Harbor Point, Monday</exampledoc>
/// <examplecapture>high near 64</examplecapture>
[Dependent]
public class Temperature : Glyph
{
    public override Nib[] Nibs => [Prop(Kind), Prop(Approximation), Prop(Degrees)];

    public TemperatureKind Kind { get; set; }
    public Approximation Approximation { get; set; }
    public int Degrees { get; set; }
}

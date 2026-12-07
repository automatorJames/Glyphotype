namespace Glyphotype.Samples.Forecasts.GlyphDefinitions;

/// <summary>A temperature said by itself, where the weather already says what the sky is: "high near 29".</summary>
/// <exampledoc>Cedar Falls, Monday</exampledoc>
/// <examplecapture>high near 29</examplecapture>
public class TemperatureAlone : Glyph
{
    public override Nib[] Nibs => [Prop(Temperature)];

    public Temperature Temperature { get; set; }
}

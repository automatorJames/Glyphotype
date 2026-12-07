namespace Glyphotype.Samples.Forecasts.GlyphDefinitions;

/// <summary>The sky and the temperature, the sentence nearly every period has: "mostly sunny, with a high near 64", after weather that's only part of the period: "otherwise, ...".</summary>
/// <exampledoc>Harbor Point, Monday</exampledoc>
/// <examplecapture>otherwise, mostly sunny, with a high near 64</examplecapture>
public class SkyAndTemperature : Glyph
{
    public override Nib[] Nibs => [Prop(Otherwise), Prop(Sky), ",", "with a", Prop(Temperature)];

    [RegexPattern("otherwise,")]
    public bool Otherwise { get; set; }
    public Sky Sky { get; set; }
    public Temperature Temperature { get; set; }
}

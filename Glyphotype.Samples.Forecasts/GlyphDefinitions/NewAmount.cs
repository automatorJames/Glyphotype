namespace Glyphotype.Samples.Forecasts.GlyphDefinitions;

/// <summary>How much might fall: "new snow accumulation of 2 to 4 inches possible".</summary>
/// <exampledoc>Cedar Falls, Monday</exampledoc>
/// <examplecapture>new snow accumulation of 2 to 4 inches possible</examplecapture>
public class NewAmount : Glyph
{
    public override Nib[] Nibs => ["new", Prop(Measure), Prop(Amount), "possible"];

    public AmountMeasure Measure { get; set; }
    public Amount Amount { get; set; }
}

/// <summary>An amount of precipitation: whole inches, fractions of one, or less than one.</summary>
/// <exampledoc>Cedar Falls, Monday</exampledoc>
/// <examplecapture>of 2 to 4 inches</examplecapture>
[Dependent]
public class Amount : GlyphOneOf
{
    public InchRange Inches { get; set; }
    public FractionRange Fractions { get; set; }
    [RegexPattern("of less than one inch")]
    public bool LessThanAnInch { get; set; }
}

/// <summary>A range of whole inches: "of 2 to 4 inches".</summary>
/// <exampledoc>Cedar Falls, Monday</exampledoc>
/// <examplecapture>of 2 to 4 inches</examplecapture>
[Dependent]
public class InchRange : Glyph
{
    public override Nib[] Nibs => ["of", Prop(From), "to", Prop(To), "inches"];

    public int From { get; set; }
    public int To { get; set; }
}

/// <summary>A range within one inch: "between a tenth and quarter of an inch".</summary>
/// <exampledoc>Harbor Point, Wednesday</exampledoc>
/// <examplecapture>between a tenth and quarter of an inch</examplecapture>
[Dependent]
public class FractionRange : Glyph
{
    public override Nib[] Nibs => ["between", Prop(From), "and", Prop(To), "of an inch"];

    public InchFraction From { get; set; }
    public InchFraction To { get; set; }
}

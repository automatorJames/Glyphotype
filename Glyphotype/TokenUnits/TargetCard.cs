namespace MTGPlexer.TokenUnits;

public class TargetCard : TokenUnit
{
    protected override Snippet[] Snippets => ["target", Prop(CardType)];

    public CardType CardType { get; set; }
}
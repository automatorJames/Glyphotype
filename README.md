# Glyphotype

**Glyphotype is a toolkit for composing a grammar of a large, templated text corpus, one small piece at a time, with a
person and an AI agent working on the same live grammar.**

A grammar is plain C#: each *glyph* is a class whose nibs say what text it matches and whose properties say what it
captures. Glyphotype compiles the glyphs into regular expressions, tokenizes every line of the corpus with them, and
scores the result by **minimum description length**, the bits needed to describe the grammar plus the bits needed to
describe the corpus given the grammar. Lower is better, and both extremes pay. A grammar that matches little leaves the
corpus to the residual code, and one that spells the corpus out in literals pays for every character of its own
description. So the score rewards what a person writing a grammar by hand is after: small, reusable pieces with
meaningful slots.

On top of the engine, a Blazor workbench shows the corpus as the grammar reads it and serves the same tools over
**MCP**, so an agent (Claude Code, say) can drive the loop: find recurring unmatched text, draft a glyph, test it,
score it, apply it. Everything the agent does appears live in the app, and the reverse is also true. Committing a
working grammar back to C# source stays the person's decision.

## A glyph

From the forecasts sample in this repo:

```csharp
/// <summary>The sky and the temperature: "mostly sunny, with a high near 64".</summary>
public class SkyAndTemperature : Glyph
{
    public override Nib[] Nibs => [Prop(Otherwise), Prop(Sky), ",", "with a", Prop(Temperature)];

    [RegexPattern("otherwise,")]
    public bool Otherwise { get; set; }
    public Sky Sky { get; set; }                 // an enum: a vocabulary
    public Temperature Temperature { get; set; } // another glyph: "high near 64"
}
```

"otherwise, mostly sunny, with a high near 64." tokenizes to

```
SkyAndTemperature{Otherwise=True, Sky=MostlySunny, Temperature=Temperature{Kind=High, Approximation=Near, Degrees=64}}
```

Glyphs compose through their properties. The engine supports alternatives (`OneOf<…>`, `GlyphOneOf`), optional and
plural parts, lists with their joiners ("a, b, and c"), and back-references that resolve "it" and "that one" to what
they refer to. Vocabularies are enums, with `[RegexPattern]` for their synonyms.

## What's here

| Project | What it is |
|---|---|
| `Glyphotype` | The engine: glyph primitives and attributes, regex generation, the tokenizer, back-reference resolution, grammar definitions (a grammar as data, emitted to types at run time), and the corpus contract (`ICorpusDefinition`, `IDocumentRepository`, an optional `ILoweringEngine`). |
| `Glyphotype.Distiller` | Grammar work on top of the engine: the MDL scorer, the workbench (try a change, see what it gains or costs line by line), workspaces with journals and history, reading glyph sources and committing changes back to them, and the agent's tools and guide. |
| `DocumentAnalysisInterface` | The Blazor workbench and MCP server (`/mcp`): Corpus Captures (each line as the grammar reads it), Glyph Regex (each glyph's generated regex, explained), Echo Trees (recurring phrases the grammar doesn't capture yet, with what varies around them), Grammar Tools (workspaces, score, history, and an agent chat pane), and a Lowered view when the corpus has a lowering engine. |
| `Glyphotype.Samples.Forecasts` | A sample corpus, forty periods of seven-day text weather forecasts, with a starter grammar that leaves a few sentences unmatched for a first session to take on. |
| `Glyphotype.Tests` | Engine, scoring, workspace, agent, and sample-corpus tests. |

## Running it

Requires the .NET 10 SDK.

```
dotnet test
dotnet run --project DocumentAnalysisInterface --launch-profile DocumentAnalysisInterface
```

The app opens on the forecasts sample. To give an agent the grammar tools, point an MCP client at
`http://localhost:5253/mcp`. With Claude Code, for example:

```
claude mcp add --transport http glyphotype http://localhost:5253/mcp
```

then ask it to read the guide and work on the grammar.

## Your own corpus

A corpus is a class library that references `Glyphotype` and contains:

- an `ICorpusDefinition`, which gives the corpus's name, its documents (an `IDocumentRepository`), where its glyph
  sources live, and guidance for an agent working on it;
- its glyphs and vocabularies, in the folder that definition names;
- optionally, an `ILoweringEngine`, which turns tokenized documents into whatever representation a downstream program
  consumes.

The app finds each of these in the assemblies beside it, so the app never names a corpus. To build the app for your
corpus, set the `GlyphotypeCorpusProjects` MSBuild property to your project(s), either on the command line or in a
git-ignored `DocumentAnalysisInterface/CorpusProjects.props`:

```xml
<Project>
  <PropertyGroup>
    <GlyphotypeCorpusProjects>..\..\MyCorpus\MyCorpus.csproj</GlyphotypeCorpusProjects>
  </PropertyGroup>
</Project>
```

The app keeps each corpus's workspaces apart, under `%LOCALAPPDATA%\Glyphotype\<corpus name>`.

## Glyphotype at scale

Glyphotype was built for, and is still used on, the rules text of *Magic: The Gathering*: about 26,000 cards of
heavily templated English. There, a grammar of roughly 4,400 glyphs feeds a lowering pass into a rules
representation that a game engine executes. That project lives in its own repository and consumes Glyphotype
as a corpus like any other.

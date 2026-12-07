using System.Runtime.CompilerServices;

namespace Glyphotype.Interfaces;

/// <summary>
/// What an app built on Glyphotype needs to know about the corpus it's built for, supplied by the corpus's own assembly
/// (the one defining its Glyph types) so the app never refers to it by name: its documents, where its glyph sources are
/// kept, and how an agent writing glyphs for it should understand it. An app finds the one implementation shipped beside
/// it (see <see cref="StaticRegistry.AppAssemblies.CreateSingle{T}"/>); it must have a public parameterless constructor.
/// <para>
/// A lowering stage, where the corpus has one, is supplied the same way, as an <see cref="Lowering.ILoweringEngine"/>.
/// </para>
/// </summary>
public interface ICorpusDefinition
{
    /// <summary>The grammar's name: what its source workspace is called.</summary>
    string Name { get; }

    /// <summary>What the documents are, as an agent is told: "the text of each recipe in the collection", say.</summary>
    string Description { get; }

    /// <summary>What the corpus's volumes are, as an agent is told alongside the ones chosen - "chapters, by number" - or null if it has none.</summary>
    string VolumesDescription => null;

    /// <summary>The folder the grammar's glyph sources are read from, and committed to.</summary>
    string GlyphSourceDirectory { get; }

    /// <summary>The namespace the glyph sources declare.</summary>
    string GlyphSourceNamespace { get; }

    /// <summary>
    /// Guidance an agent is given at the start of every session in the source workspace: what the corpus is, and how a
    /// grammar of it should be approached - or null for none. Travels with the code, so it can't be changed in the app.
    /// </summary>
    string Guidance => null;

    /// <summary>The corpus's documents, read under <paramref name="settings"/>.</summary>
    IDocumentRepository CreateRepository(GlobalSettings settings);

    /// <summary>
    /// The folder of the source file calling this - for an implementation to name its glyph sources by where they sit
    /// beside it in the source tree, which the build records, rather than by a path relative to whatever app runs it.
    /// </summary>
    static string SourceFolder([CallerFilePath] string callerFilePath = "") =>
        Path.GetDirectoryName(callerFilePath);
}

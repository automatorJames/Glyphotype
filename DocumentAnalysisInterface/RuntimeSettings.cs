using DocumentAnalysisInterface.Dialogs;
using Glyphotype.Interfaces;
using Microsoft.AspNetCore.Components.Server.ProtectedBrowserStorage;

namespace DocumentAnalysisInterface
{
    public class RuntimeSettings : IAsyncDisposable
    {
        private const string Key = "runtime-settings";
        private readonly ProtectedLocalStorage _pls;
        private readonly ActiveCorpus _corpus;
        private bool _loaded;
        private CancellationTokenSource _saveCts;

        /// <summary>
        /// Public flag to indicate if the initial settings have been loaded from storage.
        /// </summary>
        public bool IsLoaded => _loaded;

        /// <summary>
        /// Event that fires when settings values change.
        /// </summary>
        public event Action OnChanged;

        public RuntimeSettings(ProtectedLocalStorage pls, ActiveCorpus corpus)
        {
            _pls = pls;
            _corpus = corpus;
        }

        /// <summary>
        /// Which of the corpus's volumes are read. Unlike the other settings, it isn't this browser's own: the corpus is
        /// shared by every page, every browser and the agent, so this is the app's - kept between runs by
        /// <see cref="ActiveCorpus"/> - and a change made anywhere raises <see cref="CorpusVolumesChanged"/> rather than <see cref="OnChanged"/>.
        /// </summary>
        public VolumeSelection CorpusVolumes => _corpus.Volumes;

        /// <summary>The volumes being read in place of <see cref="CorpusVolumes"/>, while a load is under way - else null.</summary>
        public VolumeSelection LoadingCorpusVolumes => _corpus.LoadingVolumes;

        /// <summary>The numbers of the corpus's volumes, to choose from - empty if it isn't divided into volumes.</summary>
        public int[] GetAvailableCorpusVolumes() => _corpus.GetAvailableVolumes();

        /// <summary>Reads <paramref name="volumes"/> of the corpus in place of <see cref="CorpusVolumes"/>, refreshing every page once it's read.</summary>
        public Task SetCorpusVolumesAsync(VolumeSelection volumes) => _corpus.LoadVolumesAsync(volumes);

        /// <summary>Fires, from whatever thread, when <see cref="CorpusVolumes"/> or <see cref="LoadingCorpusVolumes"/> changes.</summary>
        public event Action CorpusVolumesChanged
        {
            add => _corpus.VolumesChanged += value;
            remove => _corpus.VolumesChanged -= value;
        }

        private bool _hideFullyMatchedDocuments;
        public bool HideFullyMatchedDocuments
        {
            get => _hideFullyMatchedDocuments;
            set
            {
                if (_hideFullyMatchedDocuments != value)
                {
                    _hideFullyMatchedDocuments = value;
                    OnChanged?.Invoke();
                    _ = DebouncedSaveAsync(); // Persist the change
                }
            }
        }
        
        private bool _hideFullyLoweredDocuments;
        /// <summary>Whether the Lowered view leaves out documents whose every line lowered with nothing opaque.</summary>
        public bool HideFullyLoweredDocuments
        {
            get => _hideFullyLoweredDocuments;
            set
            {
                if (_hideFullyLoweredDocuments != value)
                {
                    _hideFullyLoweredDocuments = value;
                    OnChanged?.Invoke();
                    _ = DebouncedSaveAsync();
                }
            }
        }

        private bool _showLoweredText;
        /// <summary>Whether the Lowered view shows each document's lowering as the engine writes it (JSON), under its trees.</summary>
        public bool ShowLoweredText
        {
            get => _showLoweredText;
            set
            {
                if (_showLoweredText != value)
                {
                    _showLoweredText = value;
                    OnChanged?.Invoke();
                    _ = DebouncedSaveAsync();
                }
            }
        }

        private bool _showCoverageStats;
        public bool ShowCoverageStats
        {
            get => _showCoverageStats;
            set
            {
                if (_showCoverageStats != value)
                {
                    _showCoverageStats = value;
                    OnChanged?.Invoke();
                    _ = DebouncedSaveAsync(); // Persist the change
                }
            }
        }

        private bool _hideCollapsibleCaptureNodes;
        public bool HideCollapsibleCaptureNodes
        {
            get => _hideCollapsibleCaptureNodes;
            set
            {
                if (_hideCollapsibleCaptureNodes != value)
                {
                    _hideCollapsibleCaptureNodes = value;
                    OnChanged?.Invoke();
                    _ = DebouncedSaveAsync(); // Persist the change
                }
            }
        }

        /// <summary>
        /// Whether Corpus Captures spells declared class and property names out as prose ("Small
        /// Animal") instead of showing them exactly as declared ("SmallAnimal"). Cosmetic only - the
        /// data-paths hover highlighting keys off are always built from the declared names. Off by
        /// default, so what's on screen matches what's in the glyph definitions.
        /// </summary>
        private bool _useFriendlyCaseNames;
        public bool UseFriendlyCaseNames
        {
            get => _useFriendlyCaseNames;
            set
            {
                if (_useFriendlyCaseNames != value)
                {
                    _useFriendlyCaseNames = value;
                    OnChanged?.Invoke();
                    _ = DebouncedSaveAsync(); // Persist the change
                }
            }
        }

        private bool _orderByWordCount;
        public bool OrderByWordCount
        {
            get => _orderByWordCount;
            set
            {
                if (_orderByWordCount != value)
                {
                    _orderByWordCount = value;
                    OnChanged?.Invoke();
                    _ = DebouncedSaveAsync(); // Persist the change
                }
            }
        }

        private bool _orderByOccurrenceCount = true;
        public bool OrderByOccurrenceCount
        {
            get => _orderByOccurrenceCount;
            set
            {
                if (_orderByOccurrenceCount != value)
                {
                    _orderByOccurrenceCount = value;
                    OnChanged?.Invoke();
                    _ = DebouncedSaveAsync(); // Persist the change
                }
            }
        }

        private RegexDisplayMode _regexFormat = RegexDisplayMode.MatchedOnly;
        public RegexDisplayMode RegexFormat
        {
            get => _regexFormat;
            set
            {
                if (_regexFormat != value)
                {
                    _regexFormat = value;
                    OnChanged?.Invoke();
                    _ = DebouncedSaveAsync(); // Persist the change
                }
            }
        }

        /// <summary>How the formatted regex names its groups, whatever its <see cref="RegexFormat"/> - though <see cref="RegexDisplayMode.Minified"/> always shows the regex the engine runs.</summary>
        private GroupNameStyle _groupNameStyle = GroupNameStyle.ShortestUnique;
        public GroupNameStyle GroupNameStyle
        {
            get => _groupNameStyle;
            set
            {
                if (_groupNameStyle != value)
                {
                    _groupNameStyle = value;
                    OnChanged?.Invoke();
                    _ = DebouncedSaveAsync(); // Persist the change
                }
            }
        }

        private bool _hideBlankLines;
        public bool HideBlankLines
        {
            get => _hideBlankLines;
            set
            {
                if (_hideBlankLines != value)
                {
                    _hideBlankLines = value;
                    OnChanged?.Invoke();
                    _ = DebouncedSaveAsync(); // Persist the change
                }
            }
        }

        /// <summary>
        /// Whether the formatted regex blocks carry a line-number gutter. Only meaningful for the
        /// multi-line formats - <see cref="RegexDisplayMode.Minified"/> renders a single wrapped
        /// line, so numbering it says nothing.
        /// </summary>
        private bool _showLineNumbers;
        public bool ShowLineNumbers
        {
            get => _showLineNumbers;
            set
            {
                if (_showLineNumbers != value)
                {
                    _showLineNumbers = value;
                    OnChanged?.Invoke();
                    _ = DebouncedSaveAsync(); // Persist the change
                }
            }
        }

        private FooterTrayContent _footerTrayContent = FooterTrayContent.Hidden;
        public FooterTrayContent FooterTrayContent
        {
            get => _footerTrayContent;
            set
            {
                if (_footerTrayContent != value)
                {
                    _footerTrayContent = value;
                    OnChanged?.Invoke();
                    _ = DebouncedSaveAsync(); // Persist the change
                }
            }
        }

        private bool _hideRegexesWithZeroCaptures;
        public bool HideRegexesWithZeroCaptures
        {
            get => _hideRegexesWithZeroCaptures;
            set
            {
                if (_hideRegexesWithZeroCaptures != value)
                {
                    _hideRegexesWithZeroCaptures = value;
                    OnChanged?.Invoke();
                    _ = DebouncedSaveAsync(); // Persist the change
                }
            }
        }

        private int _minSpanWords = 3;
        public int MinSpanWords
        {
            get => _minSpanWords;
            set
            {
                if (_minSpanWords != value)
                {
                    _minSpanWords = value;
                    OnChanged?.Invoke();
                    _ = DebouncedSaveAsync(); // Persist the change
                }
            }
        }

        private int _minSpanOccurences = 3;
        public int MinSpanOccurences
        {
            get => _minSpanOccurences;
            set
            {
                if (_minSpanOccurences != value)
                {
                    _minSpanOccurences = value;
                    OnChanged?.Invoke();
                    _ = DebouncedSaveAsync(); // Persist the change
                }
            }
        }

        private bool _showEchoes;
        public bool ShowEchoes
        {
            get => _showEchoes;
            set
            {
                if (_showEchoes != value)
                {
                    _showEchoes = value;
                    OnChanged?.Invoke();
                    _ = DebouncedSaveAsync(); // Persist the change
                }
            }
        }

        private bool _showLineAgentButtons;

        /// <summary>
        /// Whether Corpus Captures puts an agent button on each line, opening a chat in which the local agent writes
        /// the glyphs that capture the line. Only offered where there's a local agent to chat with.
        /// </summary>
        public bool ShowLineAgentButtons
        {
            get => _showLineAgentButtons;
            set
            {
                if (_showLineAgentButtons != value)
                {
                    _showLineAgentButtons = value;
                    OnChanged?.Invoke();
                    _ = DebouncedSaveAsync(); // Persist the change
                }
            }
        }

        private DefinitionView _definitionView = DefinitionView.CSharp;

        /// <summary>The definition viewer's tab last chosen: the one it opens on, and the one a definition's tooltip previews.</summary>
        public DefinitionView DefinitionView
        {
            get => _definitionView;
            set
            {
                if (_definitionView != value)
                {
                    _definitionView = value;
                    OnChanged?.Invoke();
                    _ = DebouncedSaveAsync(); // Persist the change
                }
            }
        }

        private string _searchTerm = string.Empty;
        public string SearchTerm
        {
            get => _searchTerm;
            set
            {
                var newTerm = value ?? string.Empty;
                if (_searchTerm != newTerm)
                {
                    _searchTerm = newTerm;
                    OnChanged?.Invoke();
                }
            }
        }

        /// <summary>
        /// Loads settings from ProtectedLocalStorage. Should only be called once.
        /// </summary>
        public async Task EnsureLoadedAsync()
        {
            if (_loaded) return;

            try
            {
                var result = await _pls.GetAsync<RuntimeSettingsDto>(Key);
                if (result.Success && result.Value is { } dto)
                {
                    _hideFullyMatchedDocuments = dto.HideFullyMatchedDocuments;
                    _showCoverageStats = dto.ShowCoverageStats;
                    _hideCollapsibleCaptureNodes = dto.HideCollapsibleCaptureNodes;
                    _useFriendlyCaseNames = dto.UseFriendlyCaseNames;
                    _orderByWordCount = dto.OrderByWordCount;
                    _orderByOccurrenceCount = dto.OrderByOccurrenceCount;
                    _regexFormat = dto.RegexFormat;
                    _groupNameStyle = dto.GroupNameStyle;
                    _hideRegexesWithZeroCaptures = dto.HideRegexesWithZeroCaptures;
                    _hideBlankLines = dto.HideBlankLines;
                    _showLineNumbers = dto.ShowLineNumbers;
                    _footerTrayContent = dto.FooterTrayContent;
                    _minSpanWords = dto.MinSpanWords;
                    _minSpanOccurences = dto.MinSpanOccurences;
                    _showEchoes = dto.ShowEchoes;
                    _showLineAgentButtons = dto.ShowLineAgentButtons;
                    _definitionView = dto.DefinitionView;
                    _hideFullyLoweredDocuments = dto.HideFullyLoweredDocuments;
                    _showLoweredText = dto.ShowLoweredText;
                }
            }
            catch
            {

            }

            // Mark as loaded AFTER attempting to load, so we don't try again.
            _loaded = true;

            // Notify all subscribers that the settings are now final (either default or loaded).
            OnChanged?.Invoke();
        }

        private async Task DebouncedSaveAsync()
        {
            _saveCts?.Cancel();
            _saveCts = new CancellationTokenSource();
            var token = _saveCts.Token;

            try
            {
                await Task.Delay(200, token); // debounce bursty toggles
                await _pls.SetAsync(Key, new RuntimeSettingsDto(this));
            }
            catch (TaskCanceledException) { /* expected when re-debouncing */ }
        }

        public async ValueTask DisposeAsync()
        {
            // Flush any pending save on circuit end
            _saveCts?.Cancel();
            if (_saveCts != null)
            {
                await DebouncedSaveAsync();
            }
        }
    }

    /// <summary>
    /// Data Transfer Object for persisting settings.
    /// </summary>
    public record RuntimeSettingsDto
    {
        public bool HideFullyMatchedDocuments { get; init; }
        public bool ShowCoverageStats { get; init; }
        public bool HideCollapsibleCaptureNodes { get; init; }
        public bool UseFriendlyCaseNames { get; init; }
        public bool OrderByWordCount { get; init; }
        public bool OrderByOccurrenceCount { get; init; } = true;
        public RegexDisplayMode RegexFormat { get; init; } = RegexDisplayMode.MatchedOnly;
        public GroupNameStyle GroupNameStyle { get; init; }
        public bool HideRegexesWithZeroCaptures { get; init; }
        public bool HideBlankLines { get; init; }
        public bool ShowLineNumbers { get; init; }
        public FooterTrayContent FooterTrayContent { get; init; } = FooterTrayContent.Hidden;
        public int MinSpanWords { get; init; }
        public int MinSpanOccurences { get; init; }
        public bool ShowEchoes { get; init; }
        public bool ShowLineAgentButtons { get; init; }
        public DefinitionView DefinitionView { get; init; }
        public bool HideFullyLoweredDocuments { get; init; }
        public bool ShowLoweredText { get; init; }

        // Parameterless constructor for deserialization
        public RuntimeSettingsDto() { }

        public RuntimeSettingsDto(RuntimeSettings runtimeSettings)
        {
            HideFullyMatchedDocuments = runtimeSettings.HideFullyMatchedDocuments;
            HideFullyLoweredDocuments = runtimeSettings.HideFullyLoweredDocuments;
            ShowLoweredText = runtimeSettings.ShowLoweredText;
            ShowCoverageStats = runtimeSettings.ShowCoverageStats;
            HideCollapsibleCaptureNodes = runtimeSettings.HideCollapsibleCaptureNodes;
            UseFriendlyCaseNames = runtimeSettings.UseFriendlyCaseNames;
            OrderByWordCount = runtimeSettings.OrderByWordCount;
            OrderByOccurrenceCount = runtimeSettings.OrderByOccurrenceCount;
            RegexFormat = runtimeSettings.RegexFormat;
            GroupNameStyle = runtimeSettings.GroupNameStyle;
            HideRegexesWithZeroCaptures = runtimeSettings.HideRegexesWithZeroCaptures;
            HideBlankLines = runtimeSettings.HideBlankLines;
            ShowLineNumbers = runtimeSettings.ShowLineNumbers;
            FooterTrayContent = runtimeSettings.FooterTrayContent;
            MinSpanWords = runtimeSettings.MinSpanWords;
            MinSpanOccurences = runtimeSettings.MinSpanOccurences;
            ShowEchoes = runtimeSettings.ShowEchoes;
            ShowLineAgentButtons = runtimeSettings.ShowLineAgentButtons;
            DefinitionView = runtimeSettings.DefinitionView;
        }
    }
}
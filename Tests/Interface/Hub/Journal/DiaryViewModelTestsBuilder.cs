using FlickerVoid.Engine.Gameplay.Localization;
using FlickerVoid.Engine.Runtime.Loop;
using Bleeders.Interface.Hub.Journal;

using Microsoft.Extensions.Logging.Abstractions;

namespace Bleeders.Interface.Tests.Hub.Journal;

/// <summary>Builds the diary over a game with no world to speak of, with the entries given, each text its title and what happened.</summary>
internal sealed class DiaryViewModelTestsBuilder : IDisposable
{
    private readonly List<DiaryEntrySample> _entries = [];

    public Game Game { get; } = new(NullLoggerFactory.Instance);

    public DiaryViewModelTestsBuilder WithEntry(int day, int hour, int minute, string title)
    {
        LocalizedText titleText = new("Test." + title, title);
        LocalizedText text = new("Test." + title + ".Text", title + " happened.");
        _entries.Add(new DiaryEntrySample(day, new TimeOnly(hour, minute), titleText, text));
        return this;
    }

    /// <summary>The diary, shown.</summary>
    public DiaryViewModel Build()
    {
        DiaryViewModel diary = new(Game, _entries);
        diary.Show();
        return diary;
    }

    public void Dispose() => Game.Dispose();
}

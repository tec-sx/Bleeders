using FlickerVoid.Engine.Gameplay.Localization;
using Bleeders.Interface.Hub.Journal;

namespace Bleeders.Interface;

/// <summary>The stand-in entries of the journal's diary, until the game writes it.</summary>
public static partial class Samples
{
    /// <summary>Four entries over two days, so the diary shows two pages.</summary>
    public static IReadOnlyList<DiaryEntrySample> Diary { get; } =
    [
        Entry(1, 18, 5, "Arrival", "The Gilded Fox", "Rain all the way from the station. The innkeeper gave me the corner by the window and a look that counts the spoons."),
        Entry(1, 18, 40, "Cellar", "A door that stays shut", "Something knocks under the floor of the inn. The cellar door is locked and the key is gone from its hook."),
        Entry(1, 19, 15, "Ale", "Ale and gossip", "Two mugs bought me half a story: the key went missing the night the stranger in the grey coat left."),
        Entry(2, 9, 30, "Morning", "Morning light", "The street looks smaller by day. Nobody at the inn remembers the stranger's face, which is a kind of answer."),
    ];

    private static IEnumerable<LocalizedText> DiarySampleTexts()
    {
        foreach (DiaryEntrySample entry in Diary)
        {
            yield return entry.Title;
            yield return entry.Text;
        }
    }

    private static DiaryEntrySample Entry(int day, int hour, int minute, string key, string title, string text)
    {
        LocalizedText titleText = Text("Diary." + key + ".Title", title, "The title of a stand-in diary entry; shown in capitals.");
        LocalizedText bodyText = Text("Diary." + key + ".Text", text, "A stand-in diary entry, as the fox wrote it.");
        return new DiaryEntrySample(day, new TimeOnly(hour, minute), titleText, bodyText);
    }
}

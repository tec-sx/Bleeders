using FlickerVoid.Engine.Gameplay.Localization;
using FlickerVoid.Engine.Gameplay.Tags;

namespace Bleeders.Interface.Hub.Character.Abilities;

/// <summary>
/// A stand-in kink: a quirk the fox picks up from a habit, with a gain and a price, deepening in three stages. Its id is the fact of
/// its stage (0 while it is only a habit), and <c>&lt;id&gt;.Progress</c> counts the habit toward taking hold, then toward the next stage.
/// </summary>
public sealed record KinkSample(
    Tag Id,
    string Picture,
    LocalizedText Name,
    LocalizedText Description,
    LocalizedText Gain,
    LocalizedText Price,
    LocalizedText DeepensBy,
    LocalizedText Habit,
    int HoldsAfter,
    int DeepensAfter)
{
    /// <summary>The deepest stage.</summary>
    public const int Stages = 3;

    /// <summary>The fact counting the habit toward taking hold, then toward the next stage.</summary>
    public Tag Progress => new(Id.Name + ".Progress");
}

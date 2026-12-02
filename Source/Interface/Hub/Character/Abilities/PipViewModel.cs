using CommunityToolkit.Mvvm.ComponentModel;

namespace Bleeders.Interface.Hub.Character.Abilities;

/// <summary>One mark of a row of them, such as a perk taken of a skill's six or a kink's stage of three: lit or not.</summary>
public sealed partial class PipViewModel : ObservableObject
{
    [ObservableProperty]
    public partial bool IsOn { get; set; }

    /// <summary>Makes a row of marks, kept and lit in place as what they count changes.</summary>
    public static IReadOnlyList<PipViewModel> Row(int count)
    {
        PipViewModel[] pips = new PipViewModel[count];
        for (int index = 0; index < count; index++)
        {
            pips[index] = new PipViewModel();
        }

        return pips;
    }

    /// <summary>Lights the first marks of a row, as many as given.</summary>
    public static void Light(IReadOnlyList<PipViewModel> pips, int lit)
    {
        for (int index = 0; index < pips.Count; index++)
        {
            pips[index].IsOn = index < lit;
        }
    }
}

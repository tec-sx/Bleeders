using FlickerVoid.Engine.Gameplay.Localization;
using FlickerVoid.Engine.Gameplay.Tags;
using Bleeders.Interface.Hub.Character.Abilities;

namespace Bleeders.Interface.Tests.Hub.Character.Abilities;

/// <summary>
/// Builds a tree of six perks laid out by <see cref="TreeLayout"/>: Root (tier I), Left and Right under it (tier II), and Far left
/// under Left, Middle under both and Far right under Right (tier III), each where it was set to stand, locked by default.
/// </summary>
internal sealed class TreeLayoutTestsBuilder
{
    public static readonly Tag Root = new("Perk.Root");

    public static readonly Tag Left = new("Perk.Left");

    public static readonly Tag Right = new("Perk.Right");

    public static readonly Tag FarLeft = new("Perk.FarLeft");

    public static readonly Tag Middle = new("Perk.Middle");

    public static readonly Tag FarRight = new("Perk.FarRight");

    private readonly Dictionary<Tag, PerkState> _states = [];

    public TreeLayoutTestsBuilder With(Tag perk, PerkState state)
    {
        _states[perk] = state;
        return this;
    }

    public TreeShape Build()
    {
        PerkSample[] perks =
        [
            Perk(FarLeft, 3, [Left]),
            Perk(Root, 1, []),
            Perk(Left, 2, [Root]),
            Perk(Middle, 3, [Left, Right]),
            Perk(Right, 2, [Root]),
            Perk(FarRight, 3, [Right]),
        ];
        return TreeLayout.Lay(perks, perk => _states.GetValueOrDefault(perk.Id, PerkState.Locked));
    }

    private static PerkSample Perk(Tag id, int tier, IReadOnlyList<Tag> needs)
    {
        LocalizedText name = new("Test." + id.Name, id.Name);
        return new PerkSample(id, new Tag("Attribute.Skill.Perception"), tier, "Awareness", name, name, [], needs);
    }
}

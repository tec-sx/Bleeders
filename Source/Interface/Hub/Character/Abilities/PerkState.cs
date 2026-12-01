namespace Bleeders.Interface.Hub.Character.Abilities;

/// <summary>Where a perk stands: not yet within reach, within reach (its tier open and what it hangs from taken), or taken.</summary>
public enum PerkState
{
    Locked,
    Available,
    Taken,
}

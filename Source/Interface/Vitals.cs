using Arch.Core;

using FlickerVoid.Engine.Attributes.Values;
using FlickerVoid.Engine.Gameplay.Tags;
using FlickerVoid.Engine.Runtime.Localization;

namespace Bleeders.Interface;

/// <summary>
/// A body's meters, as the HUD's character panel and the character's Identity show them: the owner's attributes but its skills (the
/// abilities show those), in the order it has them, each with how full it is between its least and most (0 and 100 without a definition).
/// </summary>
public static class Vitals
{
    public static IReadOnlyList<Vital> Of(Entity owner, AttributeSystem attributes, IReadOnlySet<Tag> skills, TextLocalizer localizer)
    {
        List<Vital> vitals = [];
        IReadOnlyDictionary<Tag, AttributeValue> values = attributes.GetValues(owner);
        foreach ((Tag tag, AttributeValue value) in values)
        {
            if (skills.Contains(tag))
            {
                continue;
            }

            string name = DisplayNames.OfAttribute(tag, attributes, localizer);
            float least = value.Definition?.Min ?? 0;
            float most = value.Definition?.Max ?? 100;
            double fill = 0;
            if (most > least)
            {
                fill = Math.Clamp((value.Current - least) / (most - least), 0, 1);
            }

            vitals.Add(new Vital(name, value.Current, most, fill));
        }

        return vitals;
    }
}

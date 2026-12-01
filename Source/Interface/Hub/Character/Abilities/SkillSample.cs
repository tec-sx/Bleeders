using FlickerVoid.Engine.Gameplay.Localization;
using FlickerVoid.Engine.Gameplay.Tags;

namespace Bleeders.Interface.Hub.Character.Abilities;

/// <summary>
/// What the stand-in progression adds to a skill, whose level, name and picture are its attribute's: what makes it grow, and the
/// fact that counts toward its next level.
/// </summary>
public sealed record SkillSample(Tag Attribute, LocalizedText GrowsBy, Tag Experience);

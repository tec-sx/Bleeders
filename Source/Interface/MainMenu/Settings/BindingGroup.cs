using FlickerVoid.Engine.Gameplay.Localization;
using FlickerVoid.Engine.Gameplay.Tags;

namespace Bleeders.Interface.MainMenu.Settings;

/// <summary>A titled group of the actions the player may bind, such as WORLD, in the order the bindings screen lists them.</summary>
public sealed record BindingGroup(LocalizedText Title, IReadOnlyList<Tag> Actions);

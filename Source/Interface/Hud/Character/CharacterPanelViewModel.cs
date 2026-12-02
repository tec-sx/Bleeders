using System.Collections.ObjectModel;
using System.Globalization;

using Arch.Core;

using CommunityToolkit.Mvvm.ComponentModel;

using FlickerVoid.Engine.Attributes.Modifiers;
using FlickerVoid.Engine.Attributes.Values;
using FlickerVoid.Engine.Dialogue.Conversations;
using FlickerVoid.Engine.Gameplay.Tags;
using FlickerVoid.Engine.Runtime.Localization;
using FlickerVoid.Engine.Runtime.Loop;

namespace Bleeders.Interface.Hud.Character;

/// <summary>
/// The HUD's character panel at the top left: the protagonist's picture, its body as meters (<see cref="Vitals"/>, the first the main
/// one) and the latest three effects on it, followed as its attributes change.
/// </summary>
public sealed partial class CharacterPanelViewModel : ObservableObject
{
    public const int MaxEffects = 3;

    private readonly World _world;
    private readonly AttributeSystem? _attributes;
    private readonly TextLocalizer _localizer;
    private readonly HashSet<Tag> _skills = [.. Samples.Skills.Select(skill => skill.Attribute)];
    private Entity _shown = Entity.Null;

    public CharacterPanelViewModel(Game game)
    {
        _world = game.World;
        _attributes = game.Services.GetService<AttributeSystem>();
        _localizer = game.Localization;
        _localizer.Changed += Refresh;
        game.Events.Handle((in AttributeChangedEvent e) =>
        {
            if (e.Owner == _shown)
            {
                Refresh();
            }
        });
    }

    [ObservableProperty]
    public partial bool IsVisible { get; private set; }

    /// <summary>The name of the protagonist's picture: the character it speaks as (Character.Fox shows Fox).</summary>
    [ObservableProperty]
    public partial string Picture { get; private set; } = string.Empty;

    public ObservableCollection<MeterViewModel> Meters { get; } = [];

    /// <summary>The names of the latest three modifiers on the protagonist, in the order they came, in capitals.</summary>
    public ObservableCollection<string> Effects { get; } = [];

    /// <summary>Follows the protagonist, filling the panel anew when it is another one, such as after a load.</summary>
    public void Update(Entity protagonist)
    {
        if (protagonist == _shown)
        {
            return;
        }

        _shown = protagonist;
        Refresh();
    }

    private void Refresh()
    {
        IsVisible = _shown != Entity.Null && _world.IsAlive(_shown);
        Meters.Clear();
        Effects.Clear();
        if (!IsVisible)
        {
            Picture = string.Empty;
            return;
        }

        Picture = FindPicture();
        if (_attributes is null)
        {
            return;
        }

        IReadOnlyList<Vital> vitals = Vitals.Of(_shown, _attributes, _skills, _localizer);
        foreach (Vital vital in vitals)
        {
            string name = vital.Name.ToUpperInvariant();
            string value = vital.Current.ToString("0.#", CultureInfo.InvariantCulture);
            bool main = Meters.Count == 0;
            Meters.Add(new MeterViewModel(name, value, vital.Fill, main));
        }

        IReadOnlyList<AppliedModifier> modifiers = _attributes.GetModifiers(_shown);
        int first = Math.Max(0, modifiers.Count - MaxEffects);
        for (int index = first; index < modifiers.Count; index++)
        {
            string name = DisplayNames.Of(modifiers[index].Modifier, _localizer);
            string effect = name.ToUpperInvariant();
            Effects.Add(effect);
        }
    }

    private string FindPicture()
    {
        if (!_world.TryGet(_shown, out DialogueParticipant participant))
        {
            return string.Empty;
        }

        return DisplayNames.Leaf(participant.Speaker);
    }
}

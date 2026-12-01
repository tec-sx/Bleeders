using System.Collections.ObjectModel;
using System.Globalization;

using Arch.Core;

using CommunityToolkit.Mvvm.ComponentModel;

using FlickerVoid.Engine.Abilities.Activation;
using FlickerVoid.Engine.Abilities.Definitions;
using FlickerVoid.Engine.Attributes.Modifiers;
using FlickerVoid.Engine.Attributes.Values;
using FlickerVoid.Engine.Dialogue.Conversations;
using FlickerVoid.Engine.Gameplay.Tags;
using FlickerVoid.Engine.Inventory.Inventories;
using FlickerVoid.Engine.Runtime.Loop;
using Bleeders.Interface.Hub.Character.Abilities;
using Bleeders.Interface.Localization;
using Bleeders.Interface.Menus;

namespace Bleeders.Interface.Hub.Character;

/// <summary>
/// The character's Identity: who the protagonist is, its body (its attributes but the skills, which the abilities show) as meters,
/// the effects on it now with what each changes, and what it can do, ready now or with what it lacks.
/// </summary>
public sealed partial class IdentityViewModel : HubContent
{
    private readonly World _world;
    private readonly AttributeSystem _attributes;
    private readonly AbilitySystem _abilities;
    private readonly HashSet<Tag> _skills;

    public IdentityViewModel(Game game, Progression progression)
        : base(game)
    {
        _world = game.World;
        _attributes = game.Services.GetService<AttributeSystem>()!;
        _abilities = game.Services.GetService<AbilitySystem>()!;
        _skills = [.. progression.Skills.Select(skill => skill.Attribute)];
        game.Events.Handle((in AttributeChangedEvent e) => RefreshFor(e.Owner));
        game.Events.Handle((in AbilityActivatedEvent e) => RefreshFor(e.Owner));
        game.Events.Handle((in AbilityEndedEvent e) => RefreshFor(e.Owner));
        game.Events.Handle((in StackChangedEvent e) => RefreshFor(e.Owner));
    }

    /// <summary>The protagonist's name, as it speaks in conversations, in capitals.</summary>
    [ObservableProperty]
    public partial string Name { get; private set; } = string.Empty;

    public ObservableCollection<VitalViewModel> Vitals { get; } = [];

    public ObservableCollection<EffectViewModel> Effects { get; } = [];

    public ObservableCollection<CanDoViewModel> Abilities { get; } = [];

    protected override void Refresh()
    {
        Name = FindName();
        RefreshVitals();
        RefreshEffects();
        RefreshAbilities();
    }

    private string FindName()
    {
        if (Owner == Entity.Null || !_world.TryGet(Owner, out DialogueParticipant participant))
        {
            return string.Empty;
        }

        string name = DisplayNames.Leaf(participant.Speaker);
        return name.ToUpperInvariant();
    }

    private void RefreshVitals()
    {
        Vitals.Clear();
        IReadOnlyDictionary<Tag, AttributeValue> values = _attributes.GetValues(Owner);
        foreach ((Tag tag, AttributeValue value) in values)
        {
            if (_skills.Contains(tag))
            {
                continue;
            }

            string name = DisplayNames.OfAttribute(tag, _attributes, Localizer);
            float least = value.Definition?.Min ?? 0;
            float most = value.Definition?.Max ?? 100;
            string current = value.Current.ToString("0.#", CultureInfo.InvariantCulture);
            string limit = most.ToString("0.#", CultureInfo.InvariantCulture);
            string text = MenuTimes.Format(Localizer, InterfaceTexts.OutOf, current, limit);
            double fill = 0;
            if (most > least)
            {
                fill = Math.Clamp((value.Current - least) / (most - least), 0, 1);
            }

            Vitals.Add(new VitalViewModel(name.ToUpperInvariant(), text, fill));
        }
    }

    private void RefreshEffects()
    {
        Effects.Clear();
        foreach (AppliedModifier applied in _attributes.GetModifiers(Owner))
        {
            ModifierDefinition modifier = applied.Modifier;
            string name = DisplayNames.Of(modifier, Localizer);
            string description = Localizer.Get(modifier.Display.ShortDescription);
            List<ChangeViewModel> changes = [];
            foreach (AttributeModifier change in modifier.Changes)
            {
                changes.Add(Describe(change));
            }

            Effects.Add(new EffectViewModel(name.ToUpperInvariant(), description, changes));
        }
    }

    /// <summary>A change as the player reads it, the attribute and how (Stealth -2, Speed x1.5, Luck = 3), and whether it gains.</summary>
    private ChangeViewModel Describe(AttributeModifier change)
    {
        string attribute = DisplayNames.OfAttribute(change.Attribute, _attributes, Localizer);
        string amount;
        bool gain;
        switch (change.Operation)
        {
            case ModifierOperation.Multiply:
                amount = "x" + change.Value.ToString("0.##", CultureInfo.InvariantCulture);
                gain = change.Value >= 1;
                break;
            case ModifierOperation.Override:
                amount = "= " + change.Value.ToString("0.##", CultureInfo.InvariantCulture);
                gain = change.Value >= _attributes.GetBaseValue(Owner, change.Attribute);
                break;
            default:
                amount = change.Value.ToString("+0.##;-0.##;0", CultureInfo.InvariantCulture);
                gain = change.Value >= 0;
                break;
        }

        return new ChangeViewModel(attribute + " " + amount, gain);
    }

    private void RefreshAbilities()
    {
        Abilities.Clear();
        foreach (AbilitySpec spec in _abilities.GetAbilities(Owner))
        {
            AbilityDefinition ability = spec.Ability;
            string name = DisplayNames.Of(ability, Localizer);
            string description = Localizer.Get(ability.Display.ShortDescription);
            bool ready = _abilities.CanActivate(Owner, ability.Id, out Tag reason, Entity.Null);
            string status = Localizer.Get(InterfaceTexts.Ready);
            if (!ready)
            {
                status = DescribeLack(ability, reason);
            }

            Abilities.Add(new CanDoViewModel(name.ToUpperInvariant(), description, ready, status));
        }
    }

    /// <summary>What the ability tells the player when it fails for the reason, else that it can't be done now.</summary>
    private string DescribeLack(AbilityDefinition ability, Tag reason)
    {
        AbilityFailureMessage? message = ability.FailureMessages.FirstOrDefault(failure => reason.MatchesTag(failure.Reason));
        if (message is null)
        {
            return Localizer.Get(InterfaceTexts.NotNow);
        }

        return Localizer.Get(message.Text);
    }
}

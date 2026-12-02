using System.Collections.ObjectModel;

using Arch.Core;

using CommunityToolkit.Mvvm.ComponentModel;

using FlickerVoid.Engine.Dialogue.Conversations;
using FlickerVoid.Engine.Interaction.Interactables;
using FlickerVoid.Engine.Interaction.Interactors;
using FlickerVoid.Engine.Gameplay.Localization;
using FlickerVoid.Engine.Runtime.Components;
using FlickerVoid.Engine.Runtime.Localization;
using Bleeders.Interface.Menus;

namespace Bleeders.Interface.Hud.Prompts;

/// <summary>
/// The HUD's interaction prompt: the name and kind of the interactable under the pointer, in capitals, and up to three of its offers
/// as the protagonist sees them, each with the keys of its input; hidden away from interactables and while the protagonist talks.
/// </summary>
public sealed partial class InteractionPromptViewModel : ObservableObject
{
    public const int MaxOffers = 3;

    private static readonly QueryDescription Protagonists = new QueryDescription().WithAll<Gameplay.Protagonist.Protagonist, Interactor>();

    private readonly InteractionSystem _interaction;
    private readonly DialogueSystem _dialogue;
    private readonly World _world;
    private readonly TextLocalizer _localizer;
    private readonly KeyHints _keys;
    private Entity _shown = Entity.Null;
    private int _version = -1;

    public InteractionPromptViewModel(InteractionSystem interaction, DialogueSystem dialogue, World world, TextLocalizer localizer, KeyHints keys)
    {
        _interaction = interaction;
        _dialogue = dialogue;
        _world = world;
        _localizer = localizer;
        _keys = keys;

        // The next update lists the offers again with the keys the player bound.
        keys.Changed += () => _version = -1;
    }

    [ObservableProperty]
    public partial bool IsVisible { get; private set; }

    /// <summary>The interactable's name, else what kind of thing it is, in capitals.</summary>
    [ObservableProperty]
    public partial string Title { get; private set; } = string.Empty;

    /// <summary>What kind of thing a named interactable is (its definition's name: the innkeeper is a Person), in capitals; empty when that is the title.</summary>
    [ObservableProperty]
    public partial string Kind { get; private set; } = string.Empty;

    public ObservableCollection<PromptOfferViewModel> Offers { get; } = [];

    /// <summary>Shows the offers of what the pointer is over, or hides the prompt; offers are listed again when the target or its uses change.</summary>
    public void Update(Entity hovered)
    {
        Entity protagonist = FindProtagonist();
        bool show = protagonist != Entity.Null && !_dialogue.IsInConversation && hovered != Entity.Null && _world.IsAlive(hovered)
            && _world.Has<ActiveInteractable>(hovered);
        if (!show)
        {
            Hide();
            return;
        }

        int version = Version(hovered);
        if (hovered == _shown && version == _version)
        {
            return;
        }

        _shown = hovered;
        _version = version;
        string kind = FindKind(hovered);
        string name = FindName(hovered);
        if (name.Length == 0)
        {
            name = kind;
            kind = string.Empty;
        }

        Title = name.ToUpperInvariant();
        Kind = kind.ToUpperInvariant();
        Offers.Clear();
        IReadOnlyList<OfferView> offers = _interaction.GetOffers(protagonist, hovered);
        int count = Math.Min(offers.Count, MaxOffers);
        for (int index = 0; index < count; index++)
        {
            OfferView offer = offers[index];
            string offerName = _localizer.Get(offer.Display.Name);
            string shownName = offerName.ToUpperInvariant();
            string reason = _localizer.Get(offer.LockedReason);
            KeyHintViewModel? hint = _keys.Of(offerName, offer.Input);
            IReadOnlyList<string> offerKeys = hint?.Keys ?? [];
            Offers.Add(new PromptOfferViewModel(shownName, offerKeys, offer.CanExecute, reason));
        }

        IsVisible = Offers.Count > 0;
    }

    private void Hide()
    {
        _shown = Entity.Null;
        _version = -1;
        IsVisible = false;
        Offers.Clear();
    }

    /// <summary>Changes when the interactable's state or uses change, so the prompt follows a door that unlocked or a pickup taken, or the language changes.</summary>
    private int Version(Entity hovered)
    {
        ActiveInteractable active = _world.Get<ActiveInteractable>(hovered);
        HashCode hash = new();
        hash.Add(_localizer.Culture.Value);
        hash.Add(active.State);
        foreach (int uses in active.Uses)
        {
            hash.Add(uses);
        }

        return hash.ToHashCode();
    }

    private string FindName(Entity hovered)
    {
        if (_world.TryGet(hovered, out EntityName name))
        {
            return name.Value;
        }

        return string.Empty;
    }

    private string FindKind(Entity hovered)
    {
        LocalizedText display = _world.Get<ActiveInteractable>(hovered).Definition.Display.Name;
        return _localizer.Get(display);
    }

    private Entity FindProtagonist()
    {
        Entity found = Entity.Null;
        _world.Query(in Protagonists, (Entity entity) =>
        {
            if (found == Entity.Null)
            {
                found = entity;
            }
        });
        return found;
    }
}

using FlickerVoid.Engine.Gameplay.Localization;
using FlickerVoid.Engine.Platform.Input;
using Bleeders.Interface.Menus;

namespace Bleeders.Interface.Tests.Menus;

/// <summary>A menu's content for tests: counts its refreshes and updates, can take Back and gives a hint for Accept.</summary>
internal sealed class StandInContent : MenuContent
{
    public int Refreshes { get; private set; }

    public float Updated { get; private set; }

    /// <summary>Whether it takes the menu's Back, once.</summary>
    public bool TakesBack { get; set; }

    public bool ReadReset { get; private set; }

    public override IEnumerable<KeyHintViewModel?> GetHints(KeyHints keys)
    {
        yield return keys.Of(new LocalizedText("Test.Take", "TAKE"), MenuInput.Accept);
    }

    public override bool Back()
    {
        bool took = TakesBack;
        TakesBack = false;
        return took;
    }

    public override void Read(InputActions actions)
    {
        ReadReset |= actions.WasPressed(MenuInput.Reset);
    }

    public override void Update(float deltaSeconds) => Updated += deltaSeconds;

    public void ChangeHints() => OnHintsChanged();

    protected override void Refresh() => Refreshes++;
}

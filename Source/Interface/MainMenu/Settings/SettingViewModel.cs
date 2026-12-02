using CommunityToolkit.Mvvm.ComponentModel;

using FlickerVoid.Engine.Gameplay.Localization;
using FlickerVoid.Engine.Runtime.Debugging;
using FlickerVoid.Engine.Runtime.Localization;

namespace Bleeders.Interface.MainMenu.Settings;

/// <summary>
/// A row of the settings page over a console variable: its name, what the card tells of it, its value as its editor holds it and
/// whether it can be changed now. A change the player makes sets the variable at once and is raised as <see cref="Changed"/> with the
/// value before, so the page can ask to keep it and save it.
/// </summary>
public abstract partial class SettingViewModel : ObservableObject
{
    private const int Pips = 3;

    private readonly SettingInfo _info;
    private readonly Func<bool>? _isAvailable;
    private bool _reading;

    protected SettingViewModel(ConsoleVariable variable, SettingInfo info, TextLocalizer localizer, Func<bool>? isAvailable)
    {
        Variable = variable;
        _info = info;
        _isAvailable = isAvailable;
        Localizer = localizer;
        CostPips = [.. Enumerable.Range(0, Pips).Select(pip => pip < info.Cost)];
    }

    /// <summary>Raised when the player changed the variable, with its value before as text.</summary>
    public event Action<SettingViewModel, string>? Changed;

    public ConsoleVariable Variable { get; }

    public string Name => Localizer.Get(_info.Name);

    /// <summary>Its name in capitals, over the card.</summary>
    public string Heading => Name.ToUpperInvariant();

    public string Description => Localizer.Get(_info.Description);

    /// <summary>The card's three pips, those lit for what it costs.</summary>
    public IReadOnlyList<bool> CostPips { get; }

    public string CostLine => Get(_info.CostLine);

    public string Needs => Get(_info.Needs);

    public string Without => Get(_info.Without);

    /// <summary>Whether the player can change it now, such as the resolution only in a frame or fullscreen.</summary>
    [ObservableProperty]
    public partial bool IsEnabled { get; private set; } = true;

    /// <summary>Whether a change asks to be kept and goes back unless it is, such as the window's mode and size.</summary>
    public bool AsksToKeep { get; init; }

    protected TextLocalizer Localizer { get; }

    /// <summary>Puts the variable back to its default, as a change the player makes.</summary>
    public void Reset() => Change(Variable.Reset);

    /// <summary>Sets the variable back to a value it had, such as a display not kept; not a change the player makes.</summary>
    public void Restore(string text)
    {
        Variable.TrySet(text);
        Refresh();
    }

    /// <summary>Reads its value again from the variable, and whether it can be changed now.</summary>
    public void Refresh()
    {
        IsEnabled = _isAvailable?.Invoke() ?? true;
        ReadQuietly();
    }

    /// <summary>Shows its texts again, in the language chosen now.</summary>
    public void Relabel()
    {
        ReadQuietly();
        OnPropertyChanged(string.Empty);
    }

    /// <summary>Reads the variable's value into what its editor holds.</summary>
    protected abstract void Read();

    /// <summary>Sets the variable as its editor says, as a change the player makes, unless the value is being read into the editor.</summary>
    protected void Change(Action set)
    {
        if (_reading)
        {
            return;
        }

        string before = Variable.Text;
        set();

        // The editor shows what the variable took, such as an amount snapped to its steps.
        ReadQuietly();
        if (Variable.Text != before)
        {
            Changed?.Invoke(this, before);
        }
    }

    private string Get(LocalizedText? text) => text is null ? string.Empty : Localizer.Get(text);

    private void ReadQuietly()
    {
        _reading = true;
        try
        {
            Read();
        }
        finally
        {
            _reading = false;
        }
    }
}

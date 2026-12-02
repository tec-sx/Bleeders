using System.Globalization;

using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace Bleeders.Interface.Menus;

/// <summary>
/// A question a menu asks over itself before a step that loses something (leaving a game, deleting or writing over a save) or that
/// may need taking back (a new window size): two answers, the first the step, the second staying as things were. With a time limit
/// it answers the second by itself when the time runs out.
/// </summary>
public sealed partial class QuestionViewModel : ObservableObject
{
    private readonly Action _yes;
    private readonly Action? _no;
    private float? _timeLeft;

    public QuestionViewModel(string question, string line, string yes, string no, Action onYes, Action? onNo = null, float? timeLimit = null)
    {
        Question = question;
        Line = line;
        Yes = yes;
        No = no;
        _yes = onYes;
        _no = onNo;
        _timeLeft = timeLimit;
        UpdateCountdown();
    }

    /// <summary>Raised once it is answered either way, so the menu takes it away.</summary>
    public event Action? Answered;

    public string Question { get; }

    public string Line { get; }

    public string Yes { get; }

    public string No { get; }

    /// <summary>The seconds left before it answers itself, as shown; empty without a time limit.</summary>
    [ObservableProperty]
    public partial string Countdown { get; private set; } = string.Empty;

    public bool IsAnswered { get; private set; }

    [RelayCommand]
    public void Accept()
    {
        Answer(_yes);
    }

    [RelayCommand]
    public void Decline()
    {
        Answer(_no);
    }

    /// <summary>Counts its time limit down, answering the second answer when it runs out.</summary>
    public void Update(float deltaSeconds)
    {
        if (_timeLeft is not { } left || IsAnswered)
        {
            return;
        }

        left -= deltaSeconds;
        _timeLeft = left;
        if (left <= 0)
        {
            Decline();
            return;
        }

        UpdateCountdown();
    }

    private void UpdateCountdown()
    {
        if (_timeLeft is { } left)
        {
            Countdown = MathF.Ceiling(left).ToString(CultureInfo.InvariantCulture);
        }
    }

    private void Answer(Action? answer)
    {
        if (IsAnswered)
        {
            return;
        }

        IsAnswered = true;
        answer?.Invoke();
        Answered?.Invoke();
    }
}

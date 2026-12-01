using FlickerVoid.Engine.Gameplay.Localization;

namespace Bleeders.Interface.Hub.Journal;

/// <summary>A stand-in diary entry, until the game writes its diary: the day and time it was written, its title and its text.</summary>
public sealed record DiaryEntrySample(int Day, TimeOnly At, LocalizedText Title, LocalizedText Text);

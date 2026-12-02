namespace Bleeders.Interface.Hub.Character;

/// <summary>Something the protagonist can do, such as pick a lock: its name, what it does, and whether it is ready now or what it lacks.</summary>
public sealed record CanDoViewModel(string Name, string Description, bool IsReady, string Status);

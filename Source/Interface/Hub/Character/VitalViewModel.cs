namespace Bleeders.Interface.Hub.Character;

/// <summary>One of the body's attributes on the identity: its name, its value out of its most, and how full its meter is, from 0 to 1.</summary>
public sealed record VitalViewModel(string Name, string Value, double Fill);

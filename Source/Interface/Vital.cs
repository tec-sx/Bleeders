namespace Bleeders.Interface;

/// <summary>One of a body's meters: the attribute's name in the chosen language, its value and most, and how full it is, from 0 to 1.</summary>
public sealed record Vital(string Name, float Current, float Most, double Fill);

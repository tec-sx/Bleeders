using Arch.Core;

namespace Bleeders.Gameplay.Tests.Protagonist.Control;

using World = Arch.Core.World;

/// <summary>Builds a world with one entity carrying the components given, the target a use timeline is found for.</summary>
internal sealed class UseTimelinesTestsBuilder : IDisposable
{
    public World World { get; } = World.Create();

    public Entity Target { get; private set; } = Entity.Null;

    public UseTimelinesTestsBuilder With<T>(T component)
    {
        if (Target == Entity.Null)
        {
            Target = World.Create(component);
            return this;
        }

        World.Add(Target, component);
        return this;
    }

    public void Dispose() => World.Destroy(World);
}

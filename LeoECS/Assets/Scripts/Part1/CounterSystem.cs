using Leopotam.EcsLite;

public class CounterSystem : IEcsRunSystem
{
    public void Run(IEcsSystems systems)
    {
        var world = systems.GetWorld();
        var aspect = new GameAspect(world);
        var filter = world.Filter<Counter>().End();

        foreach (var entity in filter)
        {
            ref var counter = ref aspect.Counter.Get(entity);
            counter.Count++;
        }
    }
}
using Leopotam.EcsLite;

public struct GameAspect
{
    public EcsPool<Counter> Counter;
    public EcsPool<Moving> Moving;

    public GameAspect(EcsWorld world)
    {
        Counter = world.GetPool<Counter>();
        Moving = world.GetPool<Moving>();
    }
}
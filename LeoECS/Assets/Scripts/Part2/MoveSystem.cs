using Leopotam.EcsLite;
using UnityEngine;
using Unity.Profiling;

public class MoveSystem : IEcsRunSystem
{
    private static readonly ProfilerMarker _marker = new ProfilerMarker("MoveSystem");

    public void Run(IEcsSystems systems)
    {
        _marker.Begin();

        var world = systems.GetWorld();
        var pool = world.GetPool<Moving>();
        var filter = world.Filter<Moving>().End();

        foreach (var entity in filter)
        {
            ref var moving = ref pool.Get(entity);
            moving.Time += Time.deltaTime;

            var z = moving.Time * moving.Speed;
            var x = moving.StartX + Mathf.PingPong(moving.Time * moving.Frequency, moving.Amplitude * 2f) - moving.Amplitude;

            moving.Transform.position = new Vector3(x, moving.Transform.position.y, z);
        }

        _marker.End();
    }
}
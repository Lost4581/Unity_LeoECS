using Leopotam.EcsLite;
using UnityEngine;

public class SpawnSystem : IEcsInitSystem, IEcsRunSystem
{
    private int _spawned;

    public void Init(IEcsSystems systems)
    {
        var world = systems.GetWorld();
        var entity = world.NewEntity();
        var pool = world.GetPool<SpawnRequest>();
        ref var request = ref pool.Add(entity);
        request.Count = Object.FindObjectOfType<Startup>().BallCount;
    }

    public void Run(IEcsSystems systems)
    {
        if (_spawned > 0) return;

        var world = systems.GetWorld();
        var requestPool = world.GetPool<SpawnRequest>();
        var filter = world.Filter<SpawnRequest>().End();

        foreach (var entity in filter)
        {
            ref var request = ref requestPool.Get(entity);
            var aspect = new GameAspect(world);

            for (var i = 0; i < request.Count; i++)
            {
                var ball = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                ball.transform.position = new Vector3(0, 0, i * 2f);
                var material = Object.FindObjectOfType<Startup>().BallMaterial;

                var ballEntity = world.NewEntity();
                ref var moving = ref aspect.Moving.Add(ballEntity);
                moving.Transform = ball.transform;
                moving.Speed = 5f;
                moving.Amplitude = 3f;
                moving.Frequency = 2f;
                moving.Time = 0f;
                moving.StartX = 0f;
            }

            _spawned = request.Count;
            requestPool.Del(entity);
        }
    }
}
using Leopotam.EcsLite;
using UnityEngine;

public class Startup : MonoBehaviour
{
    [SerializeField] private int startCount;
    [SerializeField] private int ballCount = 1000;
    [SerializeField] private Material ballMaterial;

    public int BallCount => ballCount;
    public Material BallMaterial => ballMaterial;

    private EcsWorld _world;
    private IEcsSystems _systems;
    private EcsPackedEntity _counterEntity;

    private void Awake()
    {
        System.IO.File.WriteAllText(Application.persistentDataPath + "/awake_log.txt", "Awake called");
    }

    private void Start()
    {
        _world = new EcsWorld();
        _systems = new EcsSystems(_world);

        var aspect = new GameAspect(_world);

        var counterEntity = _world.NewEntity();
        ref var counter = ref aspect.Counter.Add(counterEntity);
        counter.Count = startCount;
        _counterEntity = _world.PackEntity(counterEntity);

        _systems
        .Add(new SpawnSystem())
        .Add(new CounterSystem())
        .Add(new MoveSystem())
        .Init();
    }

    private void Update()
    {
        _systems?.Run();
    }

    private void OnDestroy()
    {
        _systems?.Destroy();
        _world?.Destroy();
    }

    private void OnGUI()
    {
        if (_counterEntity.Unpack(_world, out var entity))
        {
            var aspect = new GameAspect(_world);
            ref var counter = ref aspect.Counter.Get(entity);
            GUI.Label(new Rect(10, 10, 200, 30), $"Count: {counter.Count}");
        }
    }
}
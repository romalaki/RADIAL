using UnityEngine;
using Zenject;

public class LevelBuilder : IInitializable
{
    private readonly DiContainer _container;
    private readonly LevelGenerator _generator;
    private readonly LevelProgressService _progress;
    private readonly LevelDatabase _db;
    private readonly GameFlow _flow;

    public LevelBuilder(DiContainer container, LevelGenerator generator,
                        LevelProgressService progress, LevelDatabase db, GameFlow flow)
    {
        _container = container; _generator = generator; _progress = progress; _db = db; _flow = flow;
    }

    public void Initialize()
    {
        var blocks = _generator.GetBlocks(_progress.CurrentLevelIndex);
        var root = new GameObject($"Level_{_progress.CurrentLevelIndex}").transform;
        float y = _db.StartOffset;

        foreach (var block in blocks)
        {
            var blockRoot = new GameObject(block.name).transform;
            blockRoot.SetParent(root, false);
            blockRoot.localPosition = new Vector3(0, y, 0);

            foreach (var p in block.Obstacles)
                Spawn(p, blockRoot);

            var activator = _container.InstantiateComponent<BlockActivator>(blockRoot.gameObject);
            activator.Setup(block.ActivationDistance);

            y += block.Height;
        }

        if (_db.FinishPrefab != null)
            _container.InstantiatePrefab(_db.FinishPrefab, new Vector3(0, y, 0), Quaternion.identity, root);

        _flow.FinishY = y;
    }

    private void Spawn(ObstaclePlacement p, Transform parent)
    {
        var go = _container.InstantiatePrefab(p.Prefab, parent);
        var t = go.transform;
        t.localPosition = p.Position;
        t.localRotation = Quaternion.Euler(0, 0, p.Rotation);

        switch (p.Motion)
        {
            case MotionType.Linear when go.TryGetComponent(out LinearMotion lm):
                lm.Setup(p.MoveTarget, p.Speed);
                break;
            case MotionType.Pendulum when go.TryGetComponent(out PendulumMotion pm):
                pm.Setup(p.SwingAngle, p.SwingPeriod, p.SwingPhase);
                break;
        }
    }
}
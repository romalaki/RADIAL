using System;
using System.Collections.Generic;
using UnityEngine;
using Zenject;

public class BlackHole : MonoBehaviour
{
    [SerializeField] private float _radius = 0.8f;
    [SerializeField] private float _pullTime = 0.35f;
    [SerializeField] private float _spinDegrees = 540f;

    public event Action<int> Absorbed;
    public event Action<Vector3> FragmentCaptured;

    private ObstacleRegistry _registry;
    private FragmentPool _pool;

    private struct Captured { public MeshRenderer R; public Vector3 Offset; public float Scale, Time; }
    private readonly List<Captured> _captured = new();
    private readonly List<MeshRenderer> _buffer = new();

    [Inject]
    public void Construct(ObstacleRegistry registry, FragmentPool pool)
    {
        _registry = registry; _pool = pool;
    }

    private void Update()
    {
        Vector3 c = transform.position;

        int absorbedNow = 0;
        var obstacles = _registry.Items;
        for (int o = 0; o < obstacles.Count; o++)
        {
            _buffer.Clear();
            obstacles[o].Absorb(c, _radius, _buffer);
            absorbedNow += _buffer.Count;

            foreach (var r in _buffer)
            {
                _captured.Add(new Captured { R = r, Offset = r.transform.position - c, Scale = r.transform.localScale.x });
                FragmentCaptured?.Invoke(r.transform.position);
            }
        }
        if (absorbedNow > 0) Absorbed?.Invoke(absorbedNow);

        float dt = Time.deltaTime;
        for (int i = _captured.Count - 1; i >= 0; i--)
        {
            var f = _captured[i];
            f.Time += dt;
            float k = f.Time / _pullTime;

            if (k >= 1f)
            {
                _pool.Release(f.R);
                _captured[i] = _captured[^1];
                _captured.RemoveAt(_captured.Count - 1);
                continue;
            }

            float e = k * k;
            Vector3 offset = Quaternion.Euler(0, 0, _spinDegrees * k) * f.Offset * (1f - e);
            var t = f.R.transform;
            t.position = c + offset;
            t.localScale = Vector3.one * f.Scale * (1f - e);
            t.Rotate(0, 0, _spinDegrees * dt);
            _captured[i] = f;
        }
    }
}
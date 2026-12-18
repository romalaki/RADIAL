using System.Collections.Generic;
using UnityEngine;
using Zenject;

public class Obstacle : MonoBehaviour
{
    [SerializeField] private ObstacleShape _shape;
    [SerializeField] private MeshFilter _wholeFilter;
    [SerializeField] private MeshRenderer _wholeRenderer;
    [SerializeField] private string _sortingLayer = "Default";
    [SerializeField] private int _sortingOrder = 10;

    private FragmentPool _pool;
    private ObstacleRegistry _registry;
    private bool[] _alive;
    private MeshRenderer[] _views;
    private int _aliveCount;
    private bool _broken;

    [Inject]
    public void Construct(FragmentPool pool, ObstacleRegistry registry)
    {
        _pool = pool; _registry = registry;
    }

    private void Awake()
    {
        _wholeFilter.sharedMesh = _shape.WholeMesh;
        _wholeRenderer.sharedMaterial = _shape.Material;
        _wholeRenderer.sortingLayerName = _sortingLayer;
        _wholeRenderer.sortingOrder = _sortingOrder;
        int n = _shape.Cells.Count;
        _alive = new bool[n]; _views = new MeshRenderer[n];
        for (int i = 0; i < n; i++) _alive[i] = true;
        _aliveCount = n;
    }

    private void OnEnable()  => _registry.Add(this);
    private void OnDisable() => _registry.Remove(this);

    // Шар задел остатки?
    public bool Overlaps(Vector2 worldPoint, float worldRadius)
    {
        if (_aliveCount == 0) return false;
        Vector2 local = transform.InverseTransformPoint(worldPoint);
        float r = worldRadius / transform.lossyScale.x + _shape.CellSize * 0.5f;
        float r2 = r * r;
        var cells = _shape.Cells;
        for (int i = 0; i < cells.Count; i++)
            if (_alive[i] && (cells[i] - local).sqrMagnitude <= r2) return true;
        return false;
    }

    // Дыра забирает фрагменты в радиусе
    public void Absorb(Vector2 worldPoint, float worldRadius, List<MeshRenderer> captured)
    {
        if (_aliveCount == 0) return;
        Vector2 local = transform.InverseTransformPoint(worldPoint);
        float r = worldRadius / transform.lossyScale.x;
        float r2 = r * r;
        var cells = _shape.Cells;

        for (int i = 0; i < cells.Count; i++)
        {
            if (!_alive[i] || (cells[i] - local).sqrMagnitude > r2) continue;
            if (!_broken) Break();

            _alive[i] = false; _aliveCount--;
            var v = _views[i]; _views[i] = null;
            v.transform.SetParent(null, true);   // дальше им управляет дыра, а не препятствие
            captured.Add(v);
        }
    }

    // Подмена цельной модели на фрагменты
    private void Break()
    {
        _broken = true;
        _wholeRenderer.enabled = false;
        var cells = _shape.Cells;
        for (int i = 0; i < cells.Count; i++)
        {
            if (!_alive[i]) continue;
            var r = _pool.Get(_shape.Material);
            var t = r.transform;
            t.SetParent(transform, false);
            t.localPosition = cells[i];
            t.localRotation = Quaternion.identity;
            t.localScale = Vector3.one * _shape.CellSize;
            _views[i] = r;
        }
    }
}
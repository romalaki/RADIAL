using UnityEngine;
using UnityEngine.Pool;
using Zenject;

public class ScorePopupSpawner : MonoBehaviour
{
    [SerializeField] private ScorePopup _prefab;
    [SerializeField] private Transform _parent;          // Main Camera: надписи не уезжают вниз с миром
    [SerializeField] private float _minInterval = 0.06f;
    [SerializeField] private float _jitterX = 0.25f;

    private BlackHole _hole;
    private ObjectPool<ScorePopup> _pool;
    private int _pending;
    private Vector3 _pendingPos;
    private float _cooldown;

    [Inject] public void Construct(BlackHole hole) => _hole = hole;

    private void Awake()
    {
        _pool = new ObjectPool<ScorePopup>(
            () => Instantiate(_prefab, _parent),
            p => p.gameObject.SetActive(true),
            p => p.gameObject.SetActive(false),
            null, false, 20, 100);
    }

    private void OnEnable()  => _hole.FragmentCaptured += OnCaptured;
    private void OnDisable() => _hole.FragmentCaptured -= OnCaptured;

    private void OnCaptured(Vector3 worldPos)
    {
        _pending++;
        _pendingPos = worldPos;
    }

    private void Update()
    {
        _cooldown -= Time.deltaTime;
        if (_pending == 0 || _cooldown > 0f) return;

        Vector3 local = _parent.InverseTransformPoint(_pendingPos);
        local.x += Random.Range(-_jitterX, _jitterX);
        local.y += 0.2f;
        local.z = -_parent.position.z;             // в мире z = 0, как у остальных объектов

        _pool.Get().Play(local, _pending, _pool.Release);
        _pending = 0;
        _cooldown = _minInterval;
    }
}
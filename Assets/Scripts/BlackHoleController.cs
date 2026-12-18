using UnityEngine;
using UnityEngine.InputSystem;
using Zenject;

public class BlackHoleController : MonoBehaviour
{
    [SerializeField] private Camera _camera;
    [SerializeField] private float _smoothTime = 0.05f;
    [SerializeField] private Vector2 _padding = new(0.5f, 0.8f);

    private GameFlow _flow;
    private Vector2 _target, _velocity, _grabOffset;
    private bool _dragging;
    private float _localZ;

    public Vector2 Velocity => _velocity;   // пригодится для силы затягивания по скорости

    [Inject] public void Construct(GameFlow flow) => _flow = flow;

    private void Start()
    {
        _localZ = transform.localPosition.z;
        _target = transform.localPosition;
    }

    private void Update()
    {
        var pointer = Pointer.current;
        if (pointer != null && _flow.IsPlaying)
        {
            Vector2 local = ScreenToLocal(pointer.position.ReadValue());

            if (pointer.press.wasPressedThisFrame) { _dragging = true; _grabOffset = _target - local; }
            if (pointer.press.wasReleasedThisFrame) _dragging = false;
            if (_dragging) _target = Clamp(local + _grabOffset);
        }

        Vector2 cur = transform.localPosition;
        cur = Vector2.SmoothDamp(cur, _target, ref _velocity, _smoothTime);
        transform.localPosition = new Vector3(cur.x, cur.y, _localZ);
    }

    private Vector2 ScreenToLocal(Vector2 screen) =>
        _camera.transform.InverseTransformPoint(_camera.ScreenToWorldPoint(screen));

    private Vector2 Clamp(Vector2 p)
    {
        float h = _camera.orthographicSize, w = h * _camera.aspect;
        return new Vector2(
            Mathf.Clamp(p.x, -w + _padding.x, w - _padding.x),
            Mathf.Clamp(p.y, -h + _padding.y, h - _padding.y));
    }
}
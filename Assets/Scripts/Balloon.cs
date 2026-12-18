using UnityEngine;
using Zenject;

public class Balloon : MonoBehaviour
{
    [SerializeField] private float _speed = 1.5f;
    [SerializeField] private float _radius = 0.4f;

    private ObstacleRegistry _registry;
    private GameFlow _flow;

    [Inject]
    public void Construct(ObstacleRegistry registry, GameFlow flow)
    {
        _registry = registry; _flow = flow;
    }

    private void Update()
    {
        if (!_flow.IsPlaying) return;

        transform.position += Vector3.up * _speed * Time.deltaTime;
        Vector2 pos = transform.position;

        var items = _registry.Items;
        for (int i = 0; i < items.Count; i++)
            if (items[i].Overlaps(pos, _radius)) { _flow.Lose(); return; }

        if (pos.y >= _flow.FinishY) _flow.Win();
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, _radius);
    }
}
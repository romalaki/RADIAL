using System.Collections.Generic;
using UnityEngine;
using Zenject;

public class BlockActivator : MonoBehaviour
{
    private Balloon _balloon;
    private readonly List<ObstacleMotion> _motions = new();
    private float _distance;

    [Inject] public void Construct(Balloon balloon) => _balloon = balloon;

    public void Setup(float distance)
    {
        _distance = distance;
        GetComponentsInChildren(true, _motions);
        foreach (var m in _motions) m.enabled = false;
    }

    private void Update()
    {
        if (transform.position.y - _balloon.transform.position.y > _distance) return;

        foreach (var m in _motions) m.enabled = true;
        enabled = false;   // одноразово, дальше Update не вызывается
    }
}
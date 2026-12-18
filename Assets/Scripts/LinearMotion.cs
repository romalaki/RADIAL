using UnityEngine;

public class LinearMotion : ObstacleMotion
{
    [SerializeField] private Vector3 _target;
    [SerializeField] private float _speed = 2f;

    public void Setup(Vector2 target, float speed) { _target = target; _speed = speed; }
    
    private void Update() =>
        transform.localPosition = Vector3.MoveTowards(transform.localPosition, _target, _speed * Time.deltaTime);
}
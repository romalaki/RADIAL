using UnityEngine;

public class PendulumMotion : ObstacleMotion
{
    [SerializeField] private float _angle = 60f, _period = 2f, _phase;
    private float _time;
    
    public void Setup(float angle, float period, float phase) { _angle = angle; _period = period; _phase = phase; }

    private void Update()
    {
        _time += Time.deltaTime;
        float a = Mathf.Sin((_time / _period + _phase) * Mathf.PI * 2f) * _angle;
        transform.localRotation = Quaternion.Euler(0, 0, a);
    }
}
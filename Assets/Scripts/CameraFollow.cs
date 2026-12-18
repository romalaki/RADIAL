using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    [SerializeField] private Transform _target;
    [SerializeField] private float _offsetY = 2.5f;   // шар в нижней трети экрана, видно, что впереди

    private void LateUpdate()
    {
        var p = transform.position;
        p.y = _target.position.y + _offsetY;
        transform.position = p;
    }
}
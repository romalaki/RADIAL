using System;
using TMPro;
using UnityEngine;

public class ScorePopup : MonoBehaviour
{
    [SerializeField] private TextMeshPro _text;
    [SerializeField] private float _lifetime = 0.55f;
    [SerializeField] private float _rise = 0.7f;
    [SerializeField] private float _popScale = 1.3f;

    private Action<ScorePopup> _release;
    private Vector3 _start;
    private float _time;

    public void Play(Vector3 localPos, int value, Action<ScorePopup> release)
    {
        _release = release;
        _start = localPos;
        _time = 0f;
        _text.SetText("+{0}", value);          // без аллокаций строк
        _text.alpha = 1f;
        transform.localPosition = localPos;
        transform.localScale = Vector3.zero;
    }

    private void Update()
    {
        _time += Time.deltaTime;
        float k = _time / _lifetime;
        if (k >= 1f) { _release(this); return; }

        // быстро взлетает и замедляется
        float rise = 1f - (1f - k) * (1f - k);
        transform.localPosition = _start + Vector3.up * (_rise * rise);

        // "хлопок": 0 → 1.3 → 1
        float s = k < 0.15f ? Mathf.Lerp(0f, _popScale, k / 0.15f)
            : Mathf.Lerp(_popScale, 1f, Mathf.Clamp01((k - 0.15f) / 0.2f));
        transform.localScale = Vector3.one * s;

        // исчезает в последние 40% жизни
        _text.alpha = k < 0.6f ? 1f : 1f - (k - 0.6f) / 0.4f;
    }
}
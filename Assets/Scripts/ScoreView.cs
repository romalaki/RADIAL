using TMPro;
using UnityEngine;
using Zenject;

public class ScoreView : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI _text;
    [SerializeField] private float _punch = 0.25f;
    [SerializeField] private float _decay = 12f;

    private ScoreService _score;
    private float _current;

    [Inject] public void Construct(ScoreService score) => _score = score;

    private void OnEnable()  { _score.Changed += OnChanged; _text.SetText("{0}", _score.Score); }
    private void OnDisable() => _score.Changed -= OnChanged;

    private void OnChanged(int value)
    {
        _text.SetText("{0}", value);
        _current = Mathf.Min(_current + _punch, 0.5f);
    }

    private void Update()
    {
        _current *= Mathf.Exp(-_decay * Time.deltaTime);
        _text.transform.localScale = Vector3.one * (1f + _current);
    }
}
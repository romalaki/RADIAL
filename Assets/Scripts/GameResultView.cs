using UnityEngine;
using UnityEngine.UI;
using Zenject;

public class GameResultView : MonoBehaviour
{
    [SerializeField] private GameObject _winPanel, _losePanel;
    [SerializeField] private Button _nextButton, _retryButton;

    private GameFlow _flow;

    [Inject] public void Construct(GameFlow flow) => _flow = flow;

    private void Start()
    {
        _winPanel.SetActive(false);
        _losePanel.SetActive(false);
        _nextButton.onClick.AddListener(_flow.Reload);
        _retryButton.onClick.AddListener(_flow.Reload);
        _flow.Won  += () => _winPanel.SetActive(true);
        _flow.Lost += () => _losePanel.SetActive(true);
    }
}
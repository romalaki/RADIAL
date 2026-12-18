using UnityEngine;
using UnityEngine.SceneManagement;
using Zenject;

public class LevelSelectView : MonoBehaviour
{
    [SerializeField] private Transform _container;   // Buttons
    [SerializeField] private string _gameplayScene = "Gameplay";

    private LevelProgressService _progress;

    [Inject] public void Construct(LevelProgressService progress) => _progress = progress;

    private void OnEnable() => Refresh();

    public void Refresh()
    {
        if (_progress == null) return;   // OnEnable может прийти раньше инъекции

        int number = 0;
        foreach (Transform child in _container)
        {
            if (!child.TryGetComponent(out LevelButton button)) continue;

            int index = number++;
            var state = index < _progress.MaxUnlocked  ? LevelState.Completed
                      : index == _progress.MaxUnlocked ? LevelState.Current
                                                       : LevelState.Locked;

            button.Setup(index + 1, state, StartLevel);
        }
    }

    private void Start() => Refresh();   // на случай, если OnEnable был до инъекции

    private void StartLevel(int levelNumber)
    {
        int index = levelNumber - 1;
        if (index > _progress.MaxUnlocked) return;   // страховка

        _progress.SetLevel(index);
        SceneManager.LoadScene(_gameplayScene);
    }
}
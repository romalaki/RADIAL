using UnityEngine;
using UnityEngine.SceneManagement;
using Zenject;

public class LoadLevel : MonoBehaviour
{
    [Inject] private LevelProgressService _progress;

    public void StartLevel(int levelNumber)
    {
        _progress.SetLevel(levelNumber - 1);
        SceneManager.LoadScene("Gameplay");
    }
}
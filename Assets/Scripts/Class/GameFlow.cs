using System;
using UnityEngine.SceneManagement;

public class GameFlow
{
    private readonly LevelProgressService _progress;

    public bool IsPlaying { get; private set; } = true;
    public float FinishY { get; set; } = float.MaxValue;

    public event Action Won;
    public event Action Lost;

    public GameFlow(LevelProgressService progress) => _progress = progress;

    public void SetLevel(int level)
    {
        _progress.SetLevel(level);
    }

    public void Lose()
    {
        if (!IsPlaying) return;
        IsPlaying = false;
        Lost?.Invoke();
    }

    public void Win()
    {
        if (!IsPlaying) return;
        IsPlaying = false;
        _progress.Complete();          // индекс +1 → новый сид
        Won?.Invoke();
    }

    // после проигрыша: тот же индекс и та же комбинация; после победы: уже следующий уровень
    public void Reload() => SceneManager.LoadScene(SceneManager.GetActiveScene().name);
}
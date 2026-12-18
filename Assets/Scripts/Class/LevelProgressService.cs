using UnityEngine;

public class LevelProgressService
{
    private const string Key = "max_unlocked";

    public int CurrentLevelIndex { get; private set; }
    public int MaxUnlocked { get; private set; }

    public LevelProgressService()
    {
        MaxUnlocked = PlayerPrefs.GetInt(Key, 0);
        CurrentLevelIndex = MaxUnlocked;          // по умолчанию продолжаем с последнего
    }

    public bool IsUnlocked(int index) => index <= MaxUnlocked;

    public void SetLevel(int index)
    {
        CurrentLevelIndex = Mathf.Clamp(index, 0, MaxUnlocked);
    }

    public void Complete()
    {
        CurrentLevelIndex++;
        if (CurrentLevelIndex > MaxUnlocked)
        {
            MaxUnlocked = CurrentLevelIndex;
            PlayerPrefs.SetInt(Key, MaxUnlocked);
            PlayerPrefs.Save();
        }
    }
}
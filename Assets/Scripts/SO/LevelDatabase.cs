using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Game/Level Database")]
public class LevelDatabase : ScriptableObject
{
    public List<LevelConfig> Levels = new();          // сначала статичные, можно и сгенерированные
    public List<BlockConfig> BlockLibrary = new();
    public List<DifficultyTemplate> Templates = new();

    [Header("Когда уровни из списка закончились")]
    public int BaseSeed = 12345;
    public int GeneratedLength = 6;

    [Header("Раскладка")]
    public float StartOffset = 4f;
    public GameObject FinishPrefab;
    
#if UNITY_EDITOR
    [ContextMenu("Preview 10 levels")]
    private void Preview()
    {
        var gen = new LevelGenerator(this);
        for (int i = 0; i < 10; i++)
        {
            var blocks = gen.GetBlocks(i);
            var names = new System.Collections.Generic.List<string>();
            foreach (var b in blocks) names.Add(b != null ? $"{b.name}({b.Category})" : "NULL");
            Debug.Log($"Level {i}: {blocks.Count} blocks → {string.Join(" → ", names)}");
        }
    }
#endif
}
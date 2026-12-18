using System.Collections.Generic;
using UnityEngine;

public class LevelGenerator
{
    private readonly LevelDatabase _db;
    private readonly List<BlockConfig> _candidates = new();

    public LevelGenerator(LevelDatabase db) => _db = db;

    public IReadOnlyList<BlockConfig> GetBlocks(int levelIndex)
    {
        if (levelIndex < _db.Levels.Count)
        {
            var level = _db.Levels[levelIndex];
            return level.IsStatic ? level.FixedBlocks : Generate(level.Seed, level.GeneratedLength);
        }
        return Generate(SeedFromIndex(levelIndex), _db.GeneratedLength);
    }

    public int SeedFromIndex(int levelIndex) =>
        unchecked((int)((uint)levelIndex * 2654435761u) ^ _db.BaseSeed);

    public List<BlockConfig> Generate(int seed, int length)
    {
        var rng = new System.Random(seed);
        var result = new List<BlockConfig>(length);

        while (result.Count < length)
        {
            var template = _db.Templates[rng.Next(_db.Templates.Count)];
            int before = result.Count;

            foreach (var category in template.Sequence)
            {
                if (result.Count >= length) break;

                _candidates.Clear();
                foreach (var b in _db.BlockLibrary)
                    if (b.Category == category) _candidates.Add(b);
                if (_candidates.Count == 0) continue;

                var pick = _candidates[rng.Next(_candidates.Count)];
                // не ставить один и тот же блок два раза подряд
                if (_candidates.Count > 1 && result.Count > 0 && pick == result[^1])
                    pick = _candidates[(_candidates.IndexOf(pick) + 1 + rng.Next(_candidates.Count - 1)) % _candidates.Count];

                result.Add(pick);
            }

            if (result.Count == before)
            {
                Debug.LogError("Generator: в библиотеке нет блоков нужных категорий");
                break;
            }
        }
        return result;
    }
}
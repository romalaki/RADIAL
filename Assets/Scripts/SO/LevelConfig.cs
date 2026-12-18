using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Game/Level")]
public class LevelConfig : ScriptableObject
{
    public int Seed;
    public int GeneratedLength = 6;
    public List<BlockConfig> FixedBlocks = new();

    public bool IsStatic => FixedBlocks.Count > 0;
}
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Game/Difficulty Template")]
public class DifficultyTemplate : ScriptableObject
{
    public List<BlockCategory> Sequence = new() { BlockCategory.Easy, BlockCategory.Medium, BlockCategory.Easy };
}
using System;
using System.Collections.Generic;
using UnityEngine;

public enum BlockCategory { Easy, Medium, Hard }
public enum MotionType { None, Linear, Pendulum }

[Serializable]
public class ObstaclePlacement
{
    
    public Obstacle Prefab;
    public Vector2 Position;          // локально в блоке, y от низа блока
    public float Rotation;

    public MotionType Motion;
    [Header("Linear")]   public Vector2 MoveTarget; public float Speed = 2f;
    [Header("Pendulum")] public float SwingAngle = 60f; public float SwingPeriod = 2f; public float SwingPhase;
}

[CreateAssetMenu(menuName = "Game/Block")]
public class BlockConfig : ScriptableObject
{
    public BlockCategory Category;
    public float Height = 6f;          // сколько места по вертикали занимает блок
    public List<ObstaclePlacement> Obstacles = new();
    [Tooltip("На каком расстоянии от шара до низа блока включаются движения")]
    public float ActivationDistance = 6f;
}
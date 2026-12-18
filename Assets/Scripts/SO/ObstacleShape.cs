using System.Collections.Generic;
using UnityEngine;

public enum ShapeType { Circle, Wall, Axe }

[CreateAssetMenu(menuName = "Game/Obstacle Shape")]
public class ObstacleShape : ScriptableObject
{
    public ShapeType Type;
    public float CellSize = 0.2f;
    public Material Material;

    [Header("Circle")] public float Radius = 1f;
    [Header("Wall")]   public Vector2 WallSize = new(4f, 0.6f);
    [Header("Axe")]    public float HandleLength = 2.5f, HandleWidth = 0.2f, BladeRadius = 1f;

    [Header("Baked")]
    public List<Vector2> Cells = new();   // локальные центры фрагментов
    public Mesh WholeMesh;                // цельная модель

    private bool Contains(Vector2 p) => Type switch
    {
        ShapeType.Circle => p.sqrMagnitude <= Radius * Radius,
        ShapeType.Wall   => Mathf.Abs(p.x) <= WallSize.x / 2 && Mathf.Abs(p.y) <= WallSize.y / 2,
        // Ось вращения топора — в локальном (0,0), рукоять идёт вниз, лезвие на конце
        ShapeType.Axe    => (Mathf.Abs(p.x) <= HandleWidth / 2 && p.y <= 0 && p.y >= -HandleLength)
                         || ((p - new Vector2(0, -HandleLength)).sqrMagnitude <= BladeRadius * BladeRadius
                             && p.y <= -HandleLength + BladeRadius * 0.4f),
        _ => false
    };

    private Rect Bounds() => Type switch
    {
        ShapeType.Circle => new Rect(-Radius, -Radius, Radius * 2, Radius * 2),
        ShapeType.Wall   => new Rect(-WallSize / 2, WallSize),
        ShapeType.Axe    => new Rect(-BladeRadius, -HandleLength - BladeRadius, BladeRadius * 2, HandleLength + BladeRadius),
        _ => default
    };

#if UNITY_EDITOR
    [ContextMenu("Bake")]
    private void Bake()
    {
        Cells.Clear();
        Rect b = Bounds();
        for (float y = b.yMin + CellSize / 2; y < b.yMax; y += CellSize)
        for (float x = b.xMin + CellSize / 2; x < b.xMax; x += CellSize)
            if (Contains(new Vector2(x, y))) Cells.Add(new Vector2(x, y));

        if (WholeMesh == null)
        {
            WholeMesh = new Mesh { name = name + "_Whole" };
            UnityEditor.AssetDatabase.AddObjectToAsset(WholeMesh, this);
        }
        FillWholeMesh(WholeMesh);

        UnityEditor.EditorUtility.SetDirty(this);
        UnityEditor.AssetDatabase.SaveAssets();
        Debug.Log($"{name}: {Cells.Count} fragments");
    }

    private void FillWholeMesh(Mesh m)
    {
        var v = new List<Vector3>(); var uv = new List<Vector2>(); var t = new List<int>();
        float h = CellSize / 2;
        foreach (var c in Cells)
        {
            int i = v.Count;
            v.Add(new(c.x - h, c.y - h)); v.Add(new(c.x - h, c.y + h));
            v.Add(new(c.x + h, c.y + h)); v.Add(new(c.x + h, c.y - h));
            uv.Add(new(0, 0)); uv.Add(new(0, 1)); uv.Add(new(1, 1)); uv.Add(new(1, 0));
            t.AddRange(new[] { i, i + 1, i + 2, i, i + 2, i + 3 });
        }
        m.Clear();
        m.indexFormat = UnityEngine.Rendering.IndexFormat.UInt32;
        m.SetVertices(v); m.SetUVs(0, uv); m.SetTriangles(t, 0);
        m.RecalculateBounds();
    }
#endif
}
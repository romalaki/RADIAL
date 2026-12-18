using UnityEngine;
using UnityEngine.Pool;

public class FragmentPool
{
    private readonly Mesh _quad = CreateQuad();
    private readonly ObjectPool<MeshRenderer> _pool;
    private readonly Transform _root = new GameObject("[Fragments]").transform;

    public FragmentPool()
    {
        _pool = new ObjectPool<MeshRenderer>(Create,
            r => r.gameObject.SetActive(true),
            r => { r.gameObject.SetActive(false); r.transform.SetParent(_root, false); },
            null, false, 500, 5000);
    }

    public MeshRenderer Get(Material mat) { var r = _pool.Get(); r.sharedMaterial = mat; return r; }
    public void Release(MeshRenderer r) => _pool.Release(r);

    private MeshRenderer Create()
    {
        var go = new GameObject("Fragment");
        go.transform.SetParent(_root, false);
        go.AddComponent<MeshFilter>().sharedMesh = _quad;   // общий меш
        return go.AddComponent<MeshRenderer>();             // без коллайдера и Rigidbody
    }

    private static Mesh CreateQuad()
    {
        var m = new Mesh { name = "FragmentQuad" };
        m.SetVertices(new Vector3[] { new(-.5f, -.5f), new(-.5f, .5f), new(.5f, .5f), new(.5f, -.5f) });
        m.SetUVs(0, new Vector2[] { new(0, 0), new(0, 1), new(1, 1), new(1, 0) });
        m.SetTriangles(new[] { 0, 1, 2, 0, 2, 3 }, 0);
        return m;
    }
}
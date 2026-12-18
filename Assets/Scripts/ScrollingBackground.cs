using UnityEngine;

/// Бесконечный вертикальный фон из нескольких плиток одного бесшовного спрайта.
/// Плитки переставляются по кругу, поэтому фон никогда не кончается.
/// Parallax < 1: фон едет медленнее мира и создаёт ощущение глубины.
public class ScrollingBackground : MonoBehaviour
{
    [SerializeField] private Camera _camera;
    [SerializeField] private Sprite _sprite;
    [Range(0f, 1f)]
    [SerializeField] private float _parallax = 0.4f;     // 0 = фон стоит на экране, 1 = движется как мир
    [SerializeField] private string _sortingLayer = "Default";
    [SerializeField] private int _sortingOrder = -100;
    [SerializeField] private bool _mirrorAlternate;       // для НЕбесшовной картинки: зеркалит каждую вторую плитку

    private SpriteRenderer[] _tiles;
    private float _tileHeight;

    private void Start()
    {
        float viewHeight = _camera.orthographicSize * 2f;
        float viewWidth = viewHeight * _camera.aspect;

        // растягиваем по ширине экрана с сохранением пропорций
        Vector2 spriteSize = _sprite.bounds.size;
        float scale = viewWidth / spriteSize.x;
        _tileHeight = spriteSize.y * scale;

        int count = Mathf.CeilToInt(viewHeight / _tileHeight) + 2;
        _tiles = new SpriteRenderer[count];

        for (int i = 0; i < count; i++)
        {
            var go = new GameObject($"BG_Tile_{i}");
            go.transform.SetParent(transform, false);
            go.transform.localScale = new Vector3(scale, scale, 1f);

            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = _sprite;
            sr.sortingLayerName = _sortingLayer;
            sr.sortingOrder = _sortingOrder;
            _tiles[i] = sr;
        }

        LateUpdate();
    }

    private void LateUpdate()
    {
        Vector3 cam = _camera.transform.position;

        // точка отсчёта ленты фона отстаёт от камеры, это и есть параллакс
        float stripOrigin = cam.y * (1f - _parallax);
        float camInStrip = cam.y - stripOrigin;            // = cam.y * parallax
        float halfView = _camera.orthographicSize;

        // первая плитка, которая хотя бы частично попадает в кадр снизу
        int first = Mathf.FloorToInt((camInStrip - halfView) / _tileHeight + 0.5f);

        for (int i = 0; i < _tiles.Length; i++)
        {
            int k = first + i;
            _tiles[i].transform.position = new Vector3(cam.x, stripOrigin + k * _tileHeight, 0f);
            if (_mirrorAlternate) _tiles[i].flipY = (k & 1) != 0;
        }
    }
}

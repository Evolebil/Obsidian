using UnityEditor;
using UnityEngine;
using UnityEngine.Tilemaps;

// Албазин -> Разнообразить землю: крупные пятна травы и плавная смена оттенка. Работает по уже открытой сцене.
public static class AlbazinGroundVariety
{
    [MenuItem("Албазин/Разнообразить землю")]
    static void Run()
    {
        var go = GameObject.Find("Земля и тропы");
        if (!go) { Debug.LogError("Не найден объект 'Земля и тропы'. Открой сцену Ostrog."); return; }
        var map = go.GetComponent<Tilemap>();
        string[] names = { "Grass1", "Grass", "Grass0", "Grass2" };
        var tiles = new Tile[names.Length];
        for (int i = 0; i < names.Length; i++)
            tiles[i] = AssetDatabase.LoadAssetAtPath<Tile>("Assets/AlbazinArt/Tiles/" + names[i] + ".asset");

        Undo.RegisterCompleteObjectUndo(map, "Разнообразить землю");
        var b = map.cellBounds;
        foreach (var p in b.allPositionsWithin)
        {
            var t = map.GetTile(p);
            if (!t || !t.name.StartsWith("Grass")) continue;   // тропы и воду не трогаем
            float n = Mathf.PerlinNoise(p.x * 0.055f + 11f, p.y * 0.055f + 7f);   // большие пятна
            float m = Mathf.PerlinNoise(p.x * 0.30f, p.y * 0.30f);                 // мелкая рябь
            int idx = Mathf.Clamp((int)(n * 4f), 0, 3);
            if (((p.x * 73856093) ^ (p.y * 19349663)) % 9 == 0) idx = Random.Range(0, 4);  // немного вкраплений
            map.SetTile(p, tiles[idx]);
            map.SetTileFlags(p, TileFlags.None);
            Color warm = new Color(1.10f, 1.04f, .88f), cool = new Color(.80f, .90f, .78f);
            Color c = Color.Lerp(cool, warm, n) * (.93f + .14f * m);
            c.a = 1f;
            map.SetColor(p, c);
        }
        EditorUtility.SetDirty(map);
        Debug.Log("Земля разнообразнее. Если не нравится: Ctrl+Z.");
    }
}

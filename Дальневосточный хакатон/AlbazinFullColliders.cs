using UnityEditor;
using UnityEngine;

// Албазин -> Коллайдеры на весь спрайт
// Здания, башни и внешние стены становятся непроходимыми по всему спрайту.
// Ворота 13 и 28: два столба по бокам на всю высоту, проход посередине. Ворота 17 не трогаем.
public static class AlbazinFullColliders
{
    static bool Under(Transform t, string name)
    {
        for (var p = t; p != null; p = p.parent) if (p.name == name) return true;
        return false;
    }

    [MenuItem("Албазин/Коллайдеры на весь спрайт")]
    static void Run()
    {
        int n = 0;
        foreach (var sr in Object.FindObjectsByType<SpriteRenderer>(FindObjectsSortMode.None))
        {
            bool building = Under(sr.transform, "Постройки");
            bool outerWall = Under(sr.transform, "Внешние");
            if (!building && !outerWall) continue;
            if (sr.name == "Постройка 17") continue;

            foreach (var old in sr.GetComponents<BoxCollider2D>()) Undo.DestroyObjectImmediate(old);
            var lb = sr.localBounds;

            if (sr.name == "Постройка 13" || sr.name == "Постройка 28")
            {
                float pillar = 0.65f, x = lb.size.x * 0.39f;
                foreach (float sign in new[] { -1f, 1f })
                {
                    var b = Undo.AddComponent<BoxCollider2D>(sr.gameObject);
                    b.size = new Vector2(pillar, lb.size.y);
                    b.offset = new Vector2(lb.center.x + sign * x, lb.center.y);
                }
            }
            else
            {
                var b = Undo.AddComponent<BoxCollider2D>(sr.gameObject);
                b.size = lb.size;
                b.offset = lb.center;
            }
            n++;
        }
        Debug.Log("Коллайдеры на весь спрайт: " + n + " объектов. Ctrl+S, чтобы сохранить. Отмена — Ctrl+Z.");
    }
}

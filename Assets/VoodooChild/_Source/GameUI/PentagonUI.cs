using UnityEngine;
using UnityEngine.UI;

namespace VoodooChild._Source.GameUI
{
    [ExecuteAlways]
public class PentagonUI : MaskableGraphic
{
    [Range(0f, 1f)]
    public float[] values = new float[5] { 1, 1, 1, 1, 1 };

    public float radius = 80f;
    public bool drawOutline = true;
    public float outlineWidth = 3f;

    protected override void OnPopulateMesh(VertexHelper vh)
    {
        vh.Clear();

        // Safety: если нет значений, заполняем единицами
        if (values == null || values.Length != 5)
        {
            values = new float[5] { 1, 1, 1, 1, 1 };
        }

        Rect r = rectTransform.rect;
        Vector2 center = r.center;

        // Соберём вершины внутреннего полигона
        Vector2[] verts = new Vector2[5];
        Vector2 uvCenter = new Vector2(0.5f, 0.5f);
        Vector2[] uvs = new Vector2[5];
        for (int i = 0; i < 5; i++)
        {
            // смещение так, чтобы вершина вверх (по -90°)
            float angle = (i * Mathf.PI * 2f / 5f) - Mathf.PI / 2f;
            float vRadius = Mathf.Max(0f, radius) * Mathf.Clamp01(values[i]);
            Vector2 local = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle));
            verts[i] = center + new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * vRadius;
            Vector2 uv = (local * 0.5f) + uvCenter;
            uvs[i] = uv;
        }

        // Добавляем треугольники центр->i->i+1
        UIVertex uiVertex = UIVertex.simpleVert;
        uiVertex.color = color;
        int baseIndex = 0;
        for (int i = 0; i < 5; i++)
        {
            uiVertex.position = center;
            uiVertex.uv0 = new Vector2(0.5f, 0.5f);
            vh.AddVert(uiVertex);

            uiVertex.position = verts[i];
            uiVertex.uv0 = uvs[i];
            vh.AddVert(uiVertex);

            uiVertex.position = verts[(i + 1) % 5];
            uiVertex.uv0 = uvs[(i + 1) % 5];
            vh.AddVert(uiVertex);

            vh.AddTriangle(baseIndex, baseIndex + 1, baseIndex + 2);
            baseIndex += 3;
        }

        // Контур (если нужно) — рисуем как отдельные тонкие прямоугольники между вершинами
        if (drawOutline && outlineWidth > 0.01f)
        {
            Color32 outlineColor = color; // можно отдельный цвет
            for (int i = 0; i < 5; i++)
            {
                Vector2 a = verts[i];
                Vector2 b = verts[(i + 1) % 5];
                AddQuadForEdge(vh, a, b, outlineWidth, outlineColor);
            }
        }
    }

    void AddQuadForEdge(VertexHelper vh, Vector2 a, Vector2 b, float width, Color32 col)
    {
        // создаём 4 вершины (плоский прямоугольник) вдоль ребра a->b
        Vector2 dir = (b - a).normalized;
        Vector2 n = new Vector2(-dir.y, dir.x); // наружный нормаль
        Vector2 p0 = a + n * (width * 0.5f);
        Vector2 p1 = a - n * (width * 0.5f);
        Vector2 p2 = b - n * (width * 0.5f);
        Vector2 p3 = b + n * (width * 0.5f);

        int startIndex = vh.currentVertCount;
        UIVertex v = UIVertex.simpleVert;
        v.color = col;

        v.position = p0; v.uv0 = Vector2.zero; vh.AddVert(v);
        v.position = p1; v.uv0 = Vector2.zero; vh.AddVert(v);
        v.position = p2; v.uv0 = Vector2.zero; vh.AddVert(v);
        v.position = p3; v.uv0 = Vector2.zero; vh.AddVert(v);

        vh.AddTriangle(startIndex, startIndex + 1, startIndex + 2);
        vh.AddTriangle(startIndex, startIndex + 2, startIndex + 3);
    }

    // чтобы видеть изменения в редакторе и при изменении значений
    #if UNITY_EDITOR
    protected override void OnValidate()
    {
        base.OnValidate();
        if (values == null || values.Length != 5) values = new float[5] { 1, 1, 1, 1, 1 };
        SetVerticesDirty();
    }
    #endif

    void Update()
    {
        // в playmode или editmode: если значения меняются динамически, обновляем
        SetVerticesDirty();
    }
}
}

using System.Collections.Generic;
using UnityEngine;

public class DebugLineRenderer : MonoBehaviour
{
    [Header("Rendering")]
    public Material lineMaterial;

    public float lineWidth = 0.025f;
    public float renderZ = -0.1f;
    public int sortingOrder = 100;

    private readonly List<LineRenderer> pool
        = new List<LineRenderer>();

    private int usedCount;

    public void BeginFrame()
    {
        usedCount = 0;
    }

    public void EndFrame()
    {
        for (int i = usedCount; i < pool.Count; i++)
        {
            pool[i].enabled = false;
        }
    }

    public void Clear()
    {
        BeginFrame();
        EndFrame();
    }

    private LineRenderer GetLine(
        Color color,
        int pointCount,
        bool loop = false)
    {
        LineRenderer line;

        if (usedCount < pool.Count)
        {
            line = pool[usedCount];
        }
        else
        {
            GameObject obj =
                new GameObject("DebugLine");

            obj.transform.SetParent(
                transform, false);

            line = obj.AddComponent<LineRenderer>();

            line.useWorldSpace = true;

            line.sharedMaterial = lineMaterial;

            line.sortingOrder = sortingOrder;

            line.numCapVertices = 2;

            pool.Add(line);
        }

        usedCount++;

        line.enabled = true;

        line.startColor = color;
        line.endColor = color;

        line.startWidth = lineWidth;
        line.endWidth = lineWidth;

        line.positionCount = pointCount;
        line.loop = loop;

        return line;
    }

    private Vector3 ToVector3(Vector2 point)
    {
        return new Vector3(
            point.x,
            point.y,
            renderZ
        );
    }

    public void DrawLine(
        Vector2 start,
        Vector2 end,
        Color color)
    {
        LineRenderer line = GetLine(color, 2);

        line.SetPosition(0, ToVector3(start));
        line.SetPosition(1, ToVector3(end));
    }

    public void DrawArrow(
        Vector2 start,
        Vector2 direction,
        Color color)
    {
        float length = direction.magnitude;

        if (length < 0.0001f)
            return;

        Vector2 end = start + direction;

        Vector2 forward = direction.normalized;

        Vector2 side = new Vector2(
            -forward.y,
            forward.x
        );

        float headSize = Mathf.Min(
            0.18f, length * 0.3f);

        Vector2 headBase =
            end - forward * headSize;

        Vector2 left =
            headBase + side * headSize * 0.5f;

        Vector2 right =
            headBase - side * headSize * 0.5f;

        DrawLine(start, end, color);

        DrawLine(end, left, color);

        DrawLine(end, right, color);
    }

    public void DrawCircle(
        Vector2 center,
        float radius,
        Color color,
        int segments = 32)
    {
        segments = Mathf.Max(3, segments);

        LineRenderer line = GetLine(
            color, segments, true);

        for (int i = 0; i < segments; i++)
        {
            float angle =
                i * Mathf.PI * 2f / segments;

            Vector2 point =
                center + new Vector2(
                    Mathf.Cos(angle),
                    Mathf.Sin(angle)
                ) * radius;

            line.SetPosition(
                i, ToVector3(point));
        }
    }

    public void DrawOBB(
        Vector2 center,
        Vector2 axisX,
        Vector2 axisY,
        Vector2 halfSize,
        Color color)
    {
        Vector2 x = axisX * halfSize.x;
        Vector2 y = axisY * halfSize.y;

        LineRenderer line = GetLine(
            color, 4, true);

        line.SetPosition(
            0, ToVector3(center - x - y));

        line.SetPosition(
            1, ToVector3(center + x - y));

        line.SetPosition(
            2, ToVector3(center + x + y));

        line.SetPosition(
            3, ToVector3(center - x + y));
    }

    public void DrawPoint(
        Vector2 position,
        Color color,
        float size = 0.06f)
    {
        DrawLine(
            position - Vector2.right * size,
            position + Vector2.right * size,
            color
        );

        DrawLine(
            position - Vector2.up * size,
            position + Vector2.up * size,
            color
        );
    }
}

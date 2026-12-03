using UnityEngine;

public static class ArenaSpawnUtility
{
    public static Rect GetPlayableRect(
        Vector2 fallbackCenter,
        float fallbackHalfWidth,
        float fallbackHalfHeight,
        float padding)
    {
        if (TryGetPlayableRect(padding, out Rect arenaRect))
        {
            return arenaRect;
        }

        float halfWidth = Mathf.Max(0.25f, fallbackHalfWidth - padding);
        float halfHeight = Mathf.Max(0.25f, fallbackHalfHeight - padding);
        return Rect.MinMaxRect(
            fallbackCenter.x - halfWidth,
            fallbackCenter.y - halfHeight,
            fallbackCenter.x + halfWidth,
            fallbackCenter.y + halfHeight
        );
    }

    public static Vector2 RandomPoint(Rect area)
    {
        return new Vector2(
            Random.Range(area.xMin, area.xMax),
            Random.Range(area.yMin, area.yMax)
        );
    }

    private static bool TryGetPlayableRect(float padding, out Rect area)
    {
        area = default;

        if (!TryGetBoundaryBounds("ArenaBoundaryLeft", out Bounds left) ||
            !TryGetBoundaryBounds("ArenaBoundaryRight", out Bounds right) ||
            !TryGetBoundaryBounds("ArenaBoundaryTop", out Bounds top) ||
            !TryGetBoundaryBounds("ArenaBoundaryBottom", out Bounds bottom))
        {
            return false;
        }

        float minX = left.max.x + padding;
        float maxX = right.min.x - padding;
        float minY = bottom.max.y + padding;
        float maxY = top.min.y - padding;

        if (minX >= maxX || minY >= maxY)
        {
            return false;
        }

        area = Rect.MinMaxRect(minX, minY, maxX, maxY);
        return true;
    }

    private static bool TryGetBoundaryBounds(string objectName, out Bounds bounds)
    {
        bounds = default;
        GameObject boundary = GameObject.Find(objectName);
        if (boundary == null)
        {
            return false;
        }

        Collider2D collider = boundary.GetComponent<Collider2D>();
        if (collider != null && collider.enabled)
        {
            bounds = collider.bounds;
            return true;
        }

        Renderer renderer = boundary.GetComponent<Renderer>();
        if (renderer != null && renderer.enabled)
        {
            bounds = renderer.bounds;
            return true;
        }

        return false;
    }
}
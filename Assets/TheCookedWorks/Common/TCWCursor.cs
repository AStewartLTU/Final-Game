using UnityEngine;

namespace TheCookedWorks
{
    /// <summary>
    /// Sets the mouse cursor while this component is enabled.
    /// Assign a cursor texture and its hotspot (x, y from the top-left, see hotspots.json).
    /// </summary>
    public class TCWCursor : MonoBehaviour
    {
        public Texture2D cursor;
        public Vector2 hotspot;
        public CursorMode mode = CursorMode.Auto;

        void OnEnable()
        {
            Set(cursor, hotspot, mode);
        }

        void OnDisable()
        {
            Cursor.SetCursor(null, Vector2.zero, mode);
        }

        public static void Set(Texture2D texture, Vector2 hotspot, CursorMode mode = CursorMode.Auto)
        {
            Cursor.SetCursor(texture, hotspot, mode);
        }
    }
}

using UnityEngine;
using UnityEngine.EventSystems;

namespace TheCookedWorks
{
    /// <summary>
    /// Shows a cursor while the pointer is over this UI element (needs an EventSystem and a Graphic with Raycast Target).
    /// </summary>
    public class TCWCursorHover : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
    {
        public Texture2D cursor;
        public Vector2 hotspot;
        public CursorMode mode = CursorMode.Auto;

        public void OnPointerEnter(PointerEventData eventData)
        {
            Cursor.SetCursor(cursor, hotspot, mode);
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            Cursor.SetCursor(null, Vector2.zero, mode);
        }
    }
}

using UnityEngine;

//[RequireComponent(typeof(CanvasRenderer))]
public class CustomCursor : MonoBehaviour
{
    [Header("Cursor Settings")]
    public Texture2D cursorTexture; 
    public Vector2 hotspot = new Vector2(8, 8); 

    void Start()
    {
        if (cursorTexture != null)
        {
            Cursor.SetCursor(cursorTexture, hotspot, CursorMode.Auto);
        }
        else
        {
            Debug.LogWarning("CustomCursor: cursorTexture is not assigned!");
        }
    }

    void OnDestroy()
    {
        Cursor.SetCursor(null, Vector2.zero, CursorMode.Auto);
    }
}

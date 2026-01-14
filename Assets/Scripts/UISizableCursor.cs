using UnityEngine;
using UnityEngine.UI;

public class UISizableCursor : MonoBehaviour
{
    public Image cursorImage; // Перетащи сюда Image на Canvas
    public Vector2 scaleFactor = new Vector2(3f, 3f); // Увеличение в разах

    void Start()
    {
        // Скрываем системный курсор
        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.None; // или Locked, если нужно
    }

    void Update()
    {
        // Следуем за мышью
        if (cursorImage != null)
        {
            Vector2 mousePos = UnityEngine.InputSystem.Mouse.current.position.ReadValue();
            cursorImage.rectTransform.position = mousePos;

            // Масштабируем (опционально)
            cursorImage.rectTransform.localScale = scaleFactor;
        }
    }

    void OnDestroy()
    {
        // Возвращаем системный курсор
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;
    }
}

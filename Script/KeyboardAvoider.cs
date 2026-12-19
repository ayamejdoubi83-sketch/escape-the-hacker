using UnityEngine;
using UnityEngine.EventSystems;
using TMPro;

public class KeyboardAvoider : MonoBehaviour
{
    public float margin = 40f; // espace entre le champ et le clavier (pixels)

    private Canvas canvas;
    private RectTransform shiftedPanel;
    private Vector2 originalPos;

    void Awake()
    {
        canvas = GetComponent<Canvas>();

        // Applique les réglages à tous les champs, même ceux des panneaux cachés
        foreach (var field in GetComponentsInChildren<TMP_InputField>(true))
        {
            field.shouldHideMobileInput = true;
            field.shouldHideSoftKeyboard = false;
        }
    }

    void LateUpdate()
    {
        TMP_InputField field = null;
        if (EventSystem.current != null &&
            EventSystem.current.currentSelectedGameObject != null)
        {
            field = EventSystem.current.currentSelectedGameObject
                        .GetComponentInParent<TMP_InputField>();
        }

        if (!TouchScreenKeyboard.visible || field == null)
        {
            Restore();
            return;
        }

        RectTransform panel = GetPanel(field.transform);
        if (panel == null) return;

        if (shiftedPanel != panel)
        {
            Restore();
            shiftedPanel = panel;
            originalPos = panel.anchoredPosition;
        }

        float keyboardHeight = TouchScreenKeyboard.area.height;
        if (keyboardHeight <= 0f) keyboardHeight = Screen.height * 0.4f;

        // Bas du champ, en pixels, avant tout décalage
        Vector3[] corners = new Vector3[4];
        ((RectTransform)field.transform).GetWorldCorners(corners);
        float currentShiftPx = (panel.anchoredPosition.y - originalPos.y) * canvas.scaleFactor;
        float bottomOriginal = corners[0].y - currentShiftPx;

        float needPx = Mathf.Max(0f, keyboardHeight + margin - bottomOriginal);
        panel.anchoredPosition = originalPos + Vector2.up * (needPx / canvas.scaleFactor);
    }

    RectTransform GetPanel(Transform t)
    {
        while (t.parent != null && t.parent != transform) t = t.parent;
        return t as RectTransform;
    }

    void Restore()
    {
        if (shiftedPanel != null)
        {
            shiftedPanel.anchoredPosition = originalPos;
            shiftedPanel = null;
        }
    }
}
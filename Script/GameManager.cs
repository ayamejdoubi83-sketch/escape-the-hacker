using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class GameManager : MonoBehaviour
{
    public GameObject passwordDoor;
    public GameObject phishingDoor;
    public GameObject encryptionDoor;
    public GameObject mission3Panel;
    public GameObject finalPanel;

    private bool finished = false;

    void Start()
    {
        BuildFinalScreen();
        finalPanel.SetActive(false);
    }

    void BuildFinalScreen()
    {
        Stretch((RectTransform)finalPanel.transform);

        Image background = finalPanel.GetComponent<Image>();
        if (background != null) background.color = new Color(0.03f, 0.05f, 0.12f);

        TMP_Text label = finalPanel.GetComponentInChildren<TMP_Text>(true);
        if (label == null)
        {
            GameObject textObject = new GameObject("FinalText", typeof(RectTransform));
            textObject.transform.SetParent(finalPanel.transform, false);
            label = textObject.AddComponent<TextMeshProUGUI>();
        }

        Stretch(label.rectTransform);
        label.text = "YOU ESCAPED THE HACKER!\n\n<size=50%><color=white>All 3 missions completed.</color></size>";
        label.fontSize = 90;
        label.color = new Color(0.2f, 0.9f, 1f);
        label.alignment = TextAlignmentOptions.Center;
    }

    void Stretch(RectTransform rect)
    {
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
    }

    void Update()
    {
        if (finished) return;

        if (!passwordDoor.activeSelf && !phishingDoor.activeSelf &&
            !encryptionDoor.activeSelf && !mission3Panel.activeSelf)
        {
            finished = true;
            finalPanel.SetActive(true);
            finalPanel.transform.SetAsLastSibling();
        }
    }
}
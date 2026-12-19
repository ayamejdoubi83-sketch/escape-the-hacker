using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class PasswordMission : MonoBehaviour
{
    public TMP_Text puzzleNumber;
    public TMP_Text puzzleText;
    public TMP_Text hintText;
    public TMP_Text feedback;
    public TMP_InputField answerInput;
    public Button checkButton;
    public Button closeButton;
    public GameObject missionPanel;
    public GameObject passwordDoor;

    private int current = 0;
    private bool completed = false;

    private readonly string[] questions =
        { "3 - 1 - 20", "What is the first letter of the word Orange?",
          "How many days are there in a week?", "Enter the final password." };

    private readonly string[] hints =
        { "A = 1, B = 2, C = 3...", "Look at the first letter.",
          "Monday to Sunday.", "Combine your three answers." };

    private readonly string[] answers = { "CAT", "O", "7", "CATO7" };

    void Start()
    {
        ApplyLayout();
        checkButton.onClick.AddListener(Check);
        closeButton.onClick.AddListener(() => missionPanel.SetActive(false));
        ShowPuzzle();
    }

    void ApplyLayout()
    {
        Place(transform, 0f, 1f, 0f, 1f);
        Image background = GetComponent<Image>();
        if (background != null) background.color = new Color(0.04f, 0.03f, 0.11f);

        StyleText("MissionTitle", 64, 0.84f, 0.94f);
        StyleText("MissionDescription", 34, 0.77f, 0.83f);
        StyleText("Puzzle number", 32, 0.69f, 0.75f);
        StyleText("Puzzle text", 46, 0.51f, 0.67f);
        StyleText("Hint text", 30, 0.42f, 0.48f);
        StyleText("Feedback", 32, 0.07f, 0.14f);

        Place(answerInput.transform, 0.3f, 0.7f, 0.29f, 0.38f);
        Place(checkButton.transform, 0.39f, 0.61f, 0.17f, 0.26f);
        Place(closeButton.transform, 0.93f, 0.97f, 0.89f, 0.96f);

        answerInput.transform.SetAsLastSibling();
        checkButton.transform.SetAsLastSibling();
        closeButton.transform.SetAsLastSibling();
    }

    void StyleText(string childName, float size, float bottom, float top)
    {
        Transform child = transform.Find(childName);
        if (child == null) return;
        TMP_Text label = child.GetComponent<TMP_Text>();
        if (label == null) return;

        label.raycastTarget = false;
        label.alignment = TextAlignmentOptions.Center;
        label.margin = Vector4.zero;
        label.enableAutoSizing = true;
        label.fontSizeMin = 18;
        label.fontSizeMax = size;
        Place(child, 0.1f, 0.9f, bottom, top);
    }

    void Place(Transform item, float left, float right, float bottom, float top)
    {
        RectTransform rect = (RectTransform)item;
        rect.anchorMin = new Vector2(left, bottom);
        rect.anchorMax = new Vector2(right, top);
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
    }

    void ShowPuzzle()
    {
        answerInput.text = "";
        puzzleNumber.text = current < 3 ? "Puzzle " + (current + 1) + "/3" : "FINAL PASSWORD";
        puzzleText.text = questions[current];
        hintText.text = hints[current];
    }

    void Check()
    {
        if (completed) return;

        if (answerInput.text.Trim().ToUpperInvariant() != answers[current])
        {
            feedback.text = "Incorrect answer. Try again!";
            feedback.color = Color.red;
            return;
        }

        current++;
        feedback.color = Color.green;

        if (current < answers.Length)
        {
            feedback.text = "Correct answer!";
            ShowPuzzle();
            return;
        }

        completed = true;
        puzzleNumber.text = "MISSION COMPLETED";
        puzzleText.text = "ACCESS GRANTED";
        hintText.text = "The pink door is unlocked.";
        feedback.text = "Congratulations!";
        answerInput.gameObject.SetActive(false);
        checkButton.gameObject.SetActive(false);
        passwordDoor.SetActive(false);
    }
}
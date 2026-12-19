using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;

public class PhishingMission : MonoBehaviour
{
    public GameObject phishingDoor;                 // trouvée automatiquement si vide
    [HideInInspector] public bool missionCompleted = false;

    class Question { public string text; public string[] options; public int correct; public string explanation; }

    Question[] questions;
    int current = 0, selected = -1;
    bool locked = false, built = false;

    TMP_Text counterText, questionText, feedbackText;
    Button[] optionButtons = new Button[4];
    TMP_Text[] optionLabels = new TMP_Text[4];
    Image[] optionImages = new Image[4];
    GameObject submitObj;

    static readonly Color Cyan  = new Color(0.15f, 0.85f, 1f);
    static readonly Color Dark  = new Color(0.07f, 0.1f, 0.16f, 1f);
    static readonly Color Box   = new Color(0.1f, 0.16f, 0.24f, 1f);
    static readonly Color Opt   = new Color(0.16f, 0.22f, 0.32f, 1f);
    static readonly Color OptOn = new Color(0.1f, 0.45f, 0.6f, 1f);
    static readonly Color Green = new Color(0.3f, 1f, 0.5f);
    static readonly Color Red   = new Color(1f, 0.4f, 0.4f);

    const string Email =
        "<b>From:</b> Security Team <security-alert@paypa1-support.com>\n" +
        "<b>Subject:</b> <color=#FF5555>URGENT! Your account will be blocked!</color>\n\n" +
        "Dear Customer,\n\n" +
        "We detected unusual activity on your account.\n\n" +
        "Your account will be permanently suspended within 24 hours.\n\n" +
        "To avoid losing access, click the link below and confirm your password immediately.\n\n" +
        "Verify your account now:\n" +
        "<color=#66AAFF>http://paypa1-secure-login.example</color>\n\n" +
        "Thank you,\nPayPal Security Department\n\n" +
        "<b>Attachment:</b> Account_Verification.zip";

    void Awake()
    {
        questions = new Question[]
        {
            new Question { text = "What makes the sender's email address suspicious?",
                options = new[] { "The sender's name is \"Security Team\".", "The domain is misspelled: paypa1 instead of paypal.", "The email is written in English.", "The email has no subject line." },
                correct = 1, explanation = "Attackers copy real brand names and change one character." },
            new Question { text = "Which sentence creates a sense of urgency?",
                options = new[] { "Dear Customer,", "Your account will be permanently suspended within 24 hours.", "Thank you,", "PayPal Security Department" },
                correct = 1, explanation = "Threats and deadlines push victims to act without thinking." },
            new Question { text = "Why is the link suspicious?",
                options = new[] { "It does not use a trusted official domain.", "It is too short to be a real link.", "It starts with http instead of ftp.", "It is written in lowercase letters." },
                correct = 0, explanation = "Always check the domain before clicking any link." },
            new Question { text = "Why is the attachment dangerous?",
                options = new[] { "It is too large to download.", "Unexpected attachments may contain malware.", "ZIP files are always blocked by email.", "It has no file name." },
                correct = 1, explanation = "Never open attachments you were not expecting." },
            new Question { text = "What should you do?",
                options = new[] { "Click the link and confirm your password quickly.", "Open the attachment to check the details.", "Avoid the link and attachment, and verify your account through the official website or application.", "Reply to the email with your password." },
                correct = 2, explanation = "Always use the official website or app, never the email's links." }
        };

        if (phishingDoor == null)
            foreach (var t in FindObjectsByType<Transform>(FindObjectsInactive.Include, FindObjectsSortMode.None))
                if (t.name == "PhishingDoor") { phishingDoor = t.gameObject; break; }

        BuildUI();
    }

    void OnEnable()
    {
        if (!built) return;
        if (missionCompleted) { ShowCompleted(); return; }
        current = 0; locked = false;
        ShowQuestion();
    }

    // ---------------- UI construction ----------------

    void BuildUI()
    {
        // Hide every old element of the panel
        foreach (Transform child in transform) child.gameObject.SetActive(false);

        var root = NewRect("Mission2UI", transform, 0, 0, 1, 1);

        // Background
        Img(NewRect("Bg", root, 0, 0, 1, 1), Dark);

        // Title + subtitle
        Txt("Title", root, 0.05f, 0.89f, 0.88f, 0.98f, "PHISHING ATTACK", 30, 56, TextAlignmentOptions.Center, Cyan, true);
        counterText = Txt("Counter", root, 0.05f, 0.82f, 0.95f, 0.89f, "", 18, 32, TextAlignmentOptions.Center, Color.white, false);

        // Left column: email
        var emailBox = NewRect("EmailBox", root, 0.03f, 0.06f, 0.48f, 0.80f);
        Img(emailBox, Box);
        var et = Txt("EmailText", emailBox, 0.03f, 0.03f, 0.97f, 0.97f, Email, 14, 26, TextAlignmentOptions.TopLeft, Color.white, false);
        et.richText = true;

        // Right column: question
        questionText = Txt("Question", root, 0.52f, 0.68f, 0.97f, 0.80f, "", 18, 32, TextAlignmentOptions.Left, Color.white, true);

        // Four options, top to bottom
        float top = 0.66f, h = 0.095f, gap = 0.012f;
        for (int i = 0; i < 4; i++)
        {
            float y1 = top - i * (h + gap);
            var r = NewRect("Option" + (i + 1), root, 0.52f, y1 - h, 0.97f, y1);
            optionImages[i] = Img(r, Opt);
            optionButtons[i] = r.gameObject.AddComponent<Button>();
            optionLabels[i] = Txt("Label", r, 0.03f, 0.05f, 0.97f, 0.95f, "", 14, 26, TextAlignmentOptions.Left, Color.white, false);
            optionLabels[i].raycastTarget = false;
            int idx = i;
            optionButtons[i].onClick.AddListener(() => Select(idx));
        }

        // Submit button
        var sub = NewRect("Submit", root, 0.52f, 0.13f, 0.80f, 0.22f);
        Img(sub, Cyan);
        var sb = sub.gameObject.AddComponent<Button>();
        sb.onClick.AddListener(OnSubmit);
        Txt("Label", sub, 0.05f, 0.1f, 0.95f, 0.9f, "SUBMIT ANSWER", 14, 30, TextAlignmentOptions.Center, Dark, true).raycastTarget = false;
        submitObj = sub.gameObject;

        // Feedback
        feedbackText = Txt("Feedback", root, 0.52f, 0.02f, 0.97f, 0.12f, "", 14, 26, TextAlignmentOptions.TopLeft, Color.white, false);

        // Close button (top right)
        var close = NewRect("Close", root, 0.93f, 0.91f, 0.98f, 0.98f);
        Img(close, new Color(0.15f, 0.45f, 1f));
        var cb = close.gameObject.AddComponent<Button>();
        cb.onClick.AddListener(() => gameObject.SetActive(false));
        Txt("Label", close, 0, 0, 1, 1, "X", 14, 40, TextAlignmentOptions.Center, Color.white, true).raycastTarget = false;

        built = true;
    }

    RectTransform NewRect(string n, Transform parent, float x0, float y0, float x1, float y1)
    {
        var go = new GameObject(n, typeof(RectTransform));
        go.transform.SetParent(parent, false);
        var r = go.GetComponent<RectTransform>();
        r.anchorMin = new Vector2(x0, y0);
        r.anchorMax = new Vector2(x1, y1);
        r.offsetMin = r.offsetMax = Vector2.zero;
        return r;
    }

    Image Img(RectTransform r, Color c)
    {
        var i = r.gameObject.AddComponent<Image>();
        i.color = c;
        return i;
    }

    TMP_Text Txt(string n, Transform parent, float x0, float y0, float x1, float y1,
                 string text, float min, float max, TextAlignmentOptions align, Color color, bool bold)
    {
        var r = NewRect(n, parent, x0, y0, x1, y1);
        var t = r.gameObject.AddComponent<TextMeshProUGUI>();
        t.text = text;
        t.color = color;
        t.alignment = align;
        t.enableAutoSizing = true;
        t.fontSizeMin = min;
        t.fontSizeMax = max;
        t.fontStyle = bold ? FontStyles.Bold : FontStyles.Normal;
        t.textWrappingMode = TextWrappingModes.Normal;
        t.overflowMode = TextOverflowModes.Ellipsis;
        return t;
    }

    // ---------------- Game logic ----------------

    void ShowQuestion()
    {
        Question q = questions[current];
        counterText.text = "Question " + (current + 1) + " / " + questions.Length;
        questionText.text = q.text;
        feedbackText.text = "";
        selected = -1;

        for (int i = 0; i < 4; i++)
        {
            optionButtons[i].gameObject.SetActive(true);
            optionLabels[i].text = (char)('A' + i) + ".  " + q.options[i];
            optionImages[i].color = Opt;
        }
        submitObj.SetActive(true);
    }

    void Select(int i)
    {
        if (locked || missionCompleted) return;
        selected = i;
        for (int k = 0; k < 4; k++) optionImages[k].color = (k == i) ? OptOn : Opt;
    }

    void OnSubmit()
    {
        if (locked || missionCompleted) return;
        if (selected < 0) { Say("Please select an answer.", new Color(1f, 0.8f, 0.3f)); return; }

        Question q = questions[current];
        if (selected == q.correct)
        {
            locked = true;
            optionImages[selected].color = new Color(0.1f, 0.55f, 0.3f);
            Say("Correct! " + q.explanation, Green);
            StartCoroutine(NextAfterDelay());
        }
        else
        {
            Say("Incorrect. Look at the email again and try once more.", Red);
        }
    }

    IEnumerator NextAfterDelay()
    {
        yield return new WaitForSeconds(2f);
        current++;
        locked = false;
        if (current >= questions.Length) CompleteMission();
        else ShowQuestion();
    }

    void CompleteMission()
    {
        missionCompleted = true;
        ShowCompleted();
        if (phishingDoor != null) phishingDoor.SetActive(false);
        Debug.Log("Mission 2 completed!");
    }

    void ShowCompleted()
    {
        counterText.text = "Mission complete";
        questionText.text = "You detected every phishing indicator!";
        for (int i = 0; i < 4; i++) optionButtons[i].gameObject.SetActive(false);
        submitObj.SetActive(false);
        Say("Mission 2 complete! The door is now unlocked.", Green);
    }

    void Say(string msg, Color c) { feedbackText.color = c; feedbackText.text = msg; }
}
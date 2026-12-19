using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class EncryptionMission : MonoBehaviour
{
    public GameObject encryptionDoor;               // found automatically if empty
    [HideInInspector] public bool missionCompleted = false;

    class Phase { public string title, description, puzzle, answer, hint, button, placeholder; }

    Phase[] phases;
    int current = 0;
    bool built = false;

    TMP_Text phaseLabel, titleText, descText, puzzleText, hintText, feedbackText, verifyLabel;
    TMP_InputField input;
    TMP_Text placeholderText;
    GameObject verifyObj, hintObj, inputObj;

    // Emerald theme
    static readonly Color Accent = new Color(0.24f, 0.9f, 0.62f);
    static readonly Color Dark   = new Color(0.02f, 0.06f, 0.09f, 1f);
    static readonly Color Box    = new Color(0.07f, 0.15f, 0.18f, 1f);
    static readonly Color Field  = new Color(0.1f, 0.2f, 0.23f, 1f);
    static readonly Color Green  = new Color(0.55f, 1f, 0.75f);
    static readonly Color Red    = new Color(1f, 0.45f, 0.5f);
    static readonly Color Gold   = new Color(1f, 0.82f, 0.4f);
    static readonly Color Soft   = new Color(0.72f, 0.82f, 0.86f);

    Sprite rounded;
    readonly Image[] steps = new Image[4];

    void Awake()
    {
        phases = new Phase[]
        {
            new Phase {
                title = "FIND THE ENCRYPTION KEY",
                description = "The hacker has hidden the encryption key inside a mathematical expression. Solve it to recover the key.",
                puzzle = "2<sup>3</sup> - 3 = ?",
                answer = "5",
                hint = "Solve the exponent first, then subtract.",
                button = "VERIFY KEY",
                placeholder = "Enter the encryption key..." },
            new Phase {
                title = "DECRYPT THE SECRET MESSAGE",
                description = "An encrypted message has been intercepted. Use the encryption key recovered in Phase 1 to reveal the hidden instructions.",
                puzzle = "IJHTIJ YMJ GNSFWD RJXXFLJ",
                answer = "DECODE THE BINARY MESSAGE",
                hint = "Caesar cipher: shift every letter back in the alphabet by the key.",
                button = "VERIFY MESSAGE",
                placeholder = "Enter the decrypted message..." },
            new Phase {
                title = "DECODE THE BINARY MESSAGE",
                description = "The next security layer contains a binary-encoded secret word. Decode the following sequences to recover it.",
                puzzle = "01001011\n01000101\n01011001",
                answer = "KEY",
                hint = "Convert each binary number to decimal, then to an ASCII letter (65 = A).",
                button = "VERIFY MESSAGE",
                placeholder = "Enter the decoded word..." },
            new Phase {
                title = "FINAL ACCESS TERMINAL",
                description = "You have successfully decrypted all security layers. Reconstruct the final access password using the information recovered during your investigation.",
                puzzle = "SYSTEM LOCKED",
                answer = "KEY5",
                hint = "Combine the word from Phase 3 with the key from Phase 1.",
                button = "UNLOCK FINAL DOOR",
                placeholder = "Enter the final password..." }
        };

        if (encryptionDoor == null)
            foreach (var t in FindObjectsByType<Transform>(FindObjectsInactive.Include, FindObjectsSortMode.None))
                if (t.name == "EncryptionDoor") { encryptionDoor = t.gameObject; break; }

        BuildUI();
    }

    void OnEnable()
    {
        if (!built) return;
        if (missionCompleted) { ShowCompleted(); return; }
        ShowPhase();
    }

    // ---------------- UI construction ----------------

    void BuildUI()
    {
        foreach (Transform child in transform) child.gameObject.SetActive(false);

        var root = NewRect("Mission3UI", transform, 0, 0, 1, 1);
        rounded = MakeRounded();
        var bg = NewRect("Bg", root, 0, 0, 1, 1);
        Img(bg, Color.white).sprite = MakeGradient(new Color(0.01f, 0.03f, 0.06f), new Color(0.03f, 0.13f, 0.14f));
        bg.GetComponent<Image>().type = Image.Type.Simple;

        // Progress bar (one segment per phase)
        for (int i = 0; i < steps.Length; i++)
        {
            float x = 0.12f + i * 0.192f;
            steps[i] = Img(NewRect("Step" + i, root, x, 0.885f, x + 0.184f, 0.898f), Field);
        }

        phaseLabel = Txt("PhaseLabel", root, 0.12f, 0.91f, 0.60f, 0.97f, "", 16, 28, TextAlignmentOptions.Left, Accent, false);
        titleText  = Txt("Title", root, 0.08f, 0.775f, 0.92f, 0.87f, "", 28, 56, TextAlignmentOptions.Center, Color.white, true);
        descText   = Txt("Description", root, 0.14f, 0.68f, 0.86f, 0.77f, "", 16, 28, TextAlignmentOptions.Center, Soft, false);

        var puzzleBox = NewRect("PuzzleBox", root, 0.12f, 0.42f, 0.88f, 0.66f);
        Frame(Img(puzzleBox, Box));
        puzzleText = Txt("PuzzleText", puzzleBox, 0.03f, 0.05f, 0.97f, 0.95f, "", 20, 64, TextAlignmentOptions.Center, Accent, true);
        puzzleText.richText = true;

        BuildInput(root);

        var hint = NewRect("HintButton", root, 0.12f, 0.17f, 0.30f, 0.27f);
        Frame(Img(hint, Box));
        hint.gameObject.AddComponent<Button>().onClick.AddListener(ShowHint);
        Txt("Label", hint, 0.05f, 0.1f, 0.95f, 0.9f, "HINT", 14, 30, TextAlignmentOptions.Center, Gold, true).raycastTarget = false;
        hintObj = hint.gameObject;

        var verify = NewRect("VerifyButton", root, 0.33f, 0.17f, 0.88f, 0.27f);
        Img(verify, Accent);
        verify.gameObject.AddComponent<Button>().onClick.AddListener(Verify);
        verifyLabel = Txt("Label", verify, 0.05f, 0.1f, 0.95f, 0.9f, "VERIFY", 14, 32, TextAlignmentOptions.Center, Dark, true);
        verifyLabel.raycastTarget = false;
        verifyObj = verify.gameObject;

        hintText     = Txt("HintText", root, 0.12f, 0.09f, 0.88f, 0.16f, "", 14, 26, TextAlignmentOptions.Left, Gold, false);
        feedbackText = Txt("Feedback", root, 0.12f, 0.01f, 0.88f, 0.09f, "", 14, 28, TextAlignmentOptions.Left, Color.white, true);

        // Close button (green X)
        var close = NewRect("Close", root, 0.93f, 0.91f, 0.98f, 0.98f);
        Img(close, new Color(0.1f, 0.6f, 0.3f));
        close.gameObject.AddComponent<Button>().onClick.AddListener(() => gameObject.SetActive(false));
        Txt("Label", close, 0, 0, 1, 1, "X", 14, 40, TextAlignmentOptions.Center, Color.white, true).raycastTarget = false;

        BuildIntro(root);
        built = true;
    }

    // Briefing screen shown before the first puzzle
    void BuildIntro(RectTransform root)
    {
        var intro = NewRect("Intro", root, 0, 0, 1, 1);
        Img(intro, Dark).sprite = null;

        var card = NewRect("Card", intro, 0.08f, 0.08f, 0.92f, 0.88f);
        Img(card, new Color(0.06f, 0.11f, 0.1f));

        Txt("Tag", card, 0.04f, 0.87f, 0.9f, 0.96f, "ESCAPE THE HACKER — MISSION 03", 14, 28, TextAlignmentOptions.Left, Accent, false);
        Txt("Title", card, 0.04f, 0.71f, 0.96f, 0.85f, "THE ENCRYPTED SECRET", 26, 58, TextAlignmentOptions.Center, Accent, true);
        Img(NewRect("Line", card, 0.04f, 0.68f, 0.96f, 0.685f), new Color(1f, 1f, 1f, 0.18f)).sprite = null;
        Txt("Story", card, 0.04f, 0.39f, 0.96f, 0.64f,
            "The hacker has encrypted the final access password. Your only way out is to recover the encryption key, decrypt the secret messages and discover the hidden clue.",
            16, 32, TextAlignmentOptions.Left, Color.white, false);
        Txt("Level", card, 0.04f, 0.27f, 0.96f, 0.36f, "SECURITY LEVEL: HIGH", 14, 32, TextAlignmentOptions.Center, Gold, false);

        // Outlined button: tap to start
        var border = NewRect("Start", card, 0.04f, 0.06f, 0.96f, 0.22f);
        Img(border, Accent);
        border.gameObject.AddComponent<Button>().onClick.AddListener(() => intro.gameObject.SetActive(false));
        var fill = NewRect("Fill", border, 0, 0, 1, 1);
        fill.offsetMin = new Vector2(3, 3);
        fill.offsetMax = new Vector2(-3, -3);
        Img(fill, new Color(0.06f, 0.11f, 0.1f)).raycastTarget = false;
        Txt("Label", border, 0.03f, 0.1f, 0.97f, 0.9f, "OBJECTIVE: UNLOCK THE FINAL DOOR", 14, 34,
            TextAlignmentOptions.Center, Accent, true).raycastTarget = false;

        var close = NewRect("Close", intro, 0.93f, 0.91f, 0.98f, 0.98f);
        Img(close, new Color(0.1f, 0.6f, 0.3f));
        close.gameObject.AddComponent<Button>().onClick.AddListener(() => gameObject.SetActive(false));
        Txt("Label", close, 0, 0, 1, 1, "X", 14, 40, TextAlignmentOptions.Center, Color.white, true).raycastTarget = false;
    }

    void BuildInput(RectTransform root)
    {
        var r = NewRect("AnswerInput", root, 0.12f, 0.29f, 0.88f, 0.39f);
        Img(r, Field);
        inputObj = r.gameObject;

        var area = NewRect("TextArea", r, 0.02f, 0.1f, 0.98f, 0.9f);
        area.gameObject.AddComponent<RectMask2D>();

        placeholderText = Txt("Placeholder", area, 0, 0, 1, 1, "", 14, 30, TextAlignmentOptions.Left,
                              new Color(1f, 1f, 1f, 0.4f), false);
        placeholderText.fontStyle = FontStyles.Italic;
        var txt = Txt("Text", area, 0, 0, 1, 1, "", 14, 30, TextAlignmentOptions.Left, Color.white, false);

        input = r.gameObject.AddComponent<TMP_InputField>();
        input.textViewport = area;
        input.textComponent = txt;
        input.placeholder = placeholderText;
        input.targetGraphic = r.GetComponent<Image>();
        input.shouldHideMobileInput = true;
        input.shouldHideSoftKeyboard = false;
        input.lineType = TMP_InputField.LineType.SingleLine;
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
        i.sprite = rounded;
        i.type = Image.Type.Sliced;
        return i;
    }

    // Thin glowing border
    void Frame(Image image)
    {
        var line = image.gameObject.AddComponent<Outline>();
        line.effectColor = new Color(0.24f, 0.9f, 0.62f, 0.45f);
        line.effectDistance = new Vector2(3f, -3f);
    }

    Sprite MakeRounded()
    {
        const int size = 64, radius = 24;
        var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
        tex.wrapMode = TextureWrapMode.Clamp;

        for (int y = 0; y < size; y++)
            for (int x = 0; x < size; x++)
            {
                float dx = Mathf.Max(radius - x - 0.5f, x + 0.5f - (size - radius), 0f);
                float dy = Mathf.Max(radius - y - 0.5f, y + 0.5f - (size - radius), 0f);
                float alpha = Mathf.Clamp01(radius - Mathf.Sqrt(dx * dx + dy * dy) + 0.5f);
                tex.SetPixel(x, y, new Color(1f, 1f, 1f, alpha));
            }

        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), 100f,
                             0, SpriteMeshType.FullRect, new Vector4(radius, radius, radius, radius));
    }

    Sprite MakeGradient(Color bottom, Color top)
    {
        var tex = new Texture2D(1, 64, TextureFormat.RGBA32, false);
        tex.wrapMode = TextureWrapMode.Clamp;
        for (int y = 0; y < 64; y++) tex.SetPixel(0, y, Color.Lerp(bottom, top, y / 63f));
        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, 1, 64), new Vector2(0.5f, 0.5f));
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

    void ShowPhase()
    {
        Phase p = phases[current];
        phaseLabel.text = "PHASE 0" + (current + 1) + " / 04";
        titleText.text = p.title;
        descText.text = p.description;
        puzzleText.text = p.puzzle;
        puzzleText.color = (current == 3) ? Red : Accent;
        for (int i = 0; i < steps.Length; i++) steps[i].color = i <= current ? Accent : Field;
        hintText.text = "";
        feedbackText.text = "";

        input.text = "";
        placeholderText.text = p.placeholder;
        inputObj.SetActive(true);
        verifyLabel.text = p.button;
        verifyObj.SetActive(true);
        hintObj.SetActive(true);
    }

    string Normalize(string s)
    {
        s = s.Trim().ToUpperInvariant();
        while (s.Contains("  ")) s = s.Replace("  ", " ");
        return s;
    }

    void Verify()
    {
        if (missionCompleted) return;

        string given = Normalize(input.text);
        if (given.Length == 0) { Say("Please enter an answer.", Gold); return; }

        if (given == phases[current].answer)
        {
            if (current == phases.Length - 1) { CompleteMission(); return; }
            current++;
            ShowPhase();
            Say("Access granted. Next security layer loaded.", Green);
        }
        else
        {
            Say("Access denied. Try again.", Red);
        }
    }

    void ShowHint() { hintText.text = "Hint: " + phases[current].hint; }

    void CompleteMission()
    {
        missionCompleted = true;
        ShowCompleted();
        if (encryptionDoor != null) encryptionDoor.SetActive(false);
        Debug.Log("Mission 3 completed!");
    }

    void ShowCompleted()
    {
        phaseLabel.text = "MISSION COMPLETE";
        titleText.text = "FINAL ACCESS TERMINAL";
        descText.text = "All security layers have been decrypted.";
        puzzleText.text = "SYSTEM UNLOCKED";
        puzzleText.color = Green;
        foreach (var step in steps) step.color = Accent;
        hintText.text = "";
        inputObj.SetActive(false);
        verifyObj.SetActive(false);
        hintObj.SetActive(false);
        Say("Password accepted! The final door is now unlocked.", Green);
    }

    void Say(string msg, Color c) { feedbackText.color = c; feedbackText.text = msg; }
}
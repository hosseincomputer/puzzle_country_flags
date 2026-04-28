using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

/// <summary>
/// Attach to an empty GameObject in SampleScene — builds the entire game at runtime.
/// </summary>
public class GameSetup : MonoBehaviour
{
    void Start()
    {
        // Managers
        new GameObject("SoundManager").AddComponent<SoundManager>();
        var gm = new GameObject("GameManager").AddComponent<GameManager>();

        // Canvas
        var canvasGO = new GameObject("Canvas");
        var canvas = canvasGO.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        var scaler = canvasGO.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        scaler.matchWidthOrHeight = 0.5f;
        canvasGO.AddComponent<GraphicRaycaster>();

        // EventSystem (New Input System)
        if (!FindObjectOfType<EventSystem>())
        {
            var es = new GameObject("EventSystem");
            es.AddComponent<EventSystem>();
            es.AddComponent<UnityEngine.InputSystem.UI.InputSystemUIInputModule>();
        }

        var root = canvasGO.transform;

        // ── Background ───────────────────────────────────────────────
        MakePanel(root, "BG", 0, 0, 1920, 1080, new Color(0.04f, 0.04f, 0.11f));

        // Background gradient strip (top)
        var strip = MakePanel(root, "GradTop", 0, 480, 1920, 120, new Color(0.15f, 0.15f, 0.35f, 0.3f));
        strip.raycastTarget = false;

        // Stars
        for (int i = 0; i < 80; i++)
            MakeStar(root, Random.Range(-960f, 960f), Random.Range(-540f, 540f));

        // ── Title ────────────────────────────────────────────────────
        MakeText(root, "Title", "Flag Matching Game",
            0, 480, 900, 70, 50, FontStyle.Bold, new Color(1f, 0.88f, 0.2f), TextAnchor.MiddleCenter);

        // ── Score ────────────────────────────────────────────────────
        var scoreTxt = MakeText(root, "Score", "Matched: 0 / 25",
            0, 413, 500, 42, 26, FontStyle.Normal, new Color(0.6f, 0.85f, 1f), TextAnchor.MiddleCenter);
        gm.scoreText = scoreTxt;

        // ── Panel headers ────────────────────────────────────────────
        MakeText(root, "LHeader", "COUNTRIES",
            -540f, 355f, 580, 38, 22, FontStyle.Bold, new Color(0.8f, 0.9f, 1f), TextAnchor.MiddleCenter);
        MakeText(root, "RHeader", "FLAGS",
             540f, 355f, 580, 38, 22, FontStyle.Bold, new Color(0.8f, 0.9f, 1f), TextAnchor.MiddleCenter);

        // ── Left & right frames ──────────────────────────────────────
        MakeFrame(root, -540f, 20f, 600, 700);
        MakeFrame(root,  540f, 20f, 600, 700);

        // ── Center column ────────────────────────────────────────────
        MakePanel(root, "Center", 0, 10, 158, 720, new Color(0.06f, 0.06f, 0.16f, 0.7f));
        MakePanel(root, "DivL", -230f, 10f, 3, 700, new Color(0.2f, 0.3f, 0.55f, 0.6f));
        MakePanel(root, "DivR",  230f, 10f, 3, 700, new Color(0.2f, 0.3f, 0.55f, 0.6f));

        // Light housing
        MakePanel(root, "Housing", 0, 60, 130, 200, new Color(0.12f, 0.12f, 0.2f));

        // Glow ring — add Image FIRST so RectTransform is created
        var glowGO = new GameObject("Glow");
        glowGO.transform.SetParent(root, false);
        var glowImg = glowGO.AddComponent<Image>();
        glowImg.color = new Color(0.3f, 0.3f, 0.35f, 0f);
        SetRT(glowGO, 0, 60, 110, 110);

        // Bulb — same pattern
        var bulbGO = new GameObject("Bulb");
        bulbGO.transform.SetParent(root, false);
        var bulbImg = bulbGO.AddComponent<Image>();
        bulbImg.color = new Color(0.25f, 0.25f, 0.3f);
        SetRT(bulbGO, 0, 60, 88, 88);

        // Light label (rendered on top of bulb since it's later in hierarchy)
        var lightLbl = MakeText(root, "LightLbl", "?",
            0, 60, 80, 60, 36, FontStyle.Bold, Color.white, TextAnchor.MiddleCenter);

        // Wire up LightIndicator
        var liGO = new GameObject("LightIndicator");
        var li = liGO.AddComponent<LightIndicator>();
        li.Init(bulbImg, glowImg, lightLbl);
        gm.lightIndicator = li;

        // ── Shuffle flag indices ──────────────────────────────────────
        var shuffled = new List<int>();
        for (int i = 0; i < CountryDatabase.Count; i++) shuffled.Add(i);
        for (int i = shuffled.Count - 1; i > 0; i--)
        {
            int j = Random.Range(0, i + 1);
            (shuffled[i], shuffled[j]) = (shuffled[j], shuffled[i]);
        }

        // ── Country cards 5×5 ────────────────────────────────────────
        const float cw = 112f, ch = 62f, cgx = 10f, cgy = 8f;
        float csx = -(2 * (cw + cgx));
        float csy = 2 * (ch + cgy) + 20f;
        for (int i = 0; i < 25; i++)
        {
            int col = i % 5, row = i / 5;
            float x = -540f + csx + col * (cw + cgx);
            float y =         csy - row * (ch + cgy);
            CountryCard.Create(root, i, x, y, cw, ch);
        }

        // ── Flag cards 5×5 ───────────────────────────────────────────
        const float fw = 105f, fh = 66f, fgx = 10f, fgy = 9f;
        float fsx = -(2 * (fw + fgx));
        float fsy = 2 * (fh + fgy) + 15f;
        for (int i = 0; i < 25; i++)
        {
            int col = i % 5, row = i / 5;
            float x = 540f + fsx + col * (fw + fgx);
            float y =        fsy - row * (fh + fgy);
            FlagCard.Create(root, shuffled[i], x, y, fw, fh);
        }

        // ── Win panel (hidden) ────────────────────────────────────────
        gm.winPanel = BuildWinPanel(root);
    }

    // ── Helpers ───────────────────────────────────────────────────────

    // Always add Image component FIRST so Unity creates the RectTransform,
    // then call SetRT to position it.
    static Image MakePanel(Transform parent, string name,
        float x, float y, float w, float h, Color color)
    {
        var go = new GameObject(name);
        go.transform.SetParent(parent, false);
        var img = go.AddComponent<Image>();   // RectTransform created here
        img.color = color;
        SetRT(go, x, y, w, h);
        return img;
    }

    static Text MakeText(Transform parent, string name, string content,
        float x, float y, float w, float h,
        int size, FontStyle style, Color color, TextAnchor anchor)
    {
        var go = new GameObject(name);
        go.transform.SetParent(parent, false);
        var txt = go.AddComponent<Text>();    // RectTransform created here
        txt.text = content;
        txt.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        txt.fontSize = size;
        txt.fontStyle = style;
        txt.color = color;
        txt.alignment = anchor;
        txt.horizontalOverflow = HorizontalWrapMode.Wrap;
        txt.verticalOverflow = VerticalWrapMode.Overflow;
        txt.raycastTarget = false;
        SetRT(go, x, y, w, h);
        var sh = go.AddComponent<Shadow>();
        sh.effectColor = new Color(0, 0, 0, 0.7f);
        sh.effectDistance = new Vector2(2, -2);
        return txt;
    }

    // Set RectTransform after a UI component already created it
    static void SetRT(GameObject go, float x, float y, float w, float h)
    {
        var rt = go.GetComponent<RectTransform>();
        rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = new Vector2(x, y);
        rt.sizeDelta = new Vector2(w, h);
    }

    static void MakeFrame(Transform parent, float x, float y, float w, float h)
    {
        var img = MakePanel(parent, "Frame", x, y, w, h, new Color(0.07f, 0.09f, 0.20f, 0.85f));
        var ol = img.gameObject.AddComponent<Outline>();
        ol.effectColor = new Color(0.25f, 0.38f, 0.72f, 0.55f);
        ol.effectDistance = new Vector2(2, -2);
        var sh = img.gameObject.AddComponent<Shadow>();
        sh.effectColor = new Color(0, 0, 0, 0.5f);
        sh.effectDistance = new Vector2(6, -6);
    }

    static void MakeStar(Transform parent, float x, float y)
    {
        var go = new GameObject("Star");
        go.transform.SetParent(parent, false);
        var img = go.AddComponent<Image>();   // RectTransform created here
        img.color = new Color(1, 1, 1, Random.Range(0.1f, 0.5f));
        img.raycastTarget = false;
        float size = Random.Range(1f, 3f);
        SetRT(go, x, y, size, size);
    }

    GameObject BuildWinPanel(Transform root)
    {
        var img = MakePanel(root, "WinPanel", 0, 0, 1920, 1080, new Color(0, 0, 0, 0.78f));
        var panel = img.gameObject;

        MakeText(panel.transform, "WinTitle", "Congratulations!",
            0, 120, 900, 100, 60, FontStyle.Bold, new Color(1f, 0.88f, 0.1f), TextAnchor.MiddleCenter);
        MakeText(panel.transform, "WinSub", "You matched all 25 flags!",
            0, 30, 700, 70, 36, FontStyle.Normal, Color.white, TextAnchor.MiddleCenter);

        // Restart button — add Image first
        var btnGO = new GameObject("RestartBtn");
        btnGO.transform.SetParent(panel.transform, false);
        var btnImg = btnGO.AddComponent<Image>();
        btnImg.color = new Color(0.1f, 0.55f, 0.15f);
        SetRT(btnGO, 0, -80, 260, 65);

        var ol = btnGO.AddComponent<Outline>();
        ol.effectColor = new Color(0.3f, 1f, 0.4f, 0.8f);
        ol.effectDistance = new Vector2(2, -2);

        var btn = btnGO.AddComponent<Button>();
        btn.transition = Selectable.Transition.None;
        var nav = btn.navigation;
        nav.mode = UnityEngine.UI.Navigation.Mode.None;
        btn.navigation = nav;
        btn.onClick.AddListener(() =>
            UnityEngine.SceneManagement.SceneManager.LoadScene(
            UnityEngine.SceneManagement.SceneManager.GetActiveScene().name));

        MakeText(btnGO.transform, "BtnLbl", "Play Again",
            0, 0, 240, 60, 28, FontStyle.Bold, Color.white, TextAnchor.MiddleCenter);

        panel.SetActive(false);
        return panel;
    }
}

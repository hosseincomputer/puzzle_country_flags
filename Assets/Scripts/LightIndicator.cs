using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class LightIndicator : MonoBehaviour
{
    Image bulb, glow;
    Text label;

    static readonly Color Neutral  = new Color(0.25f, 0.25f, 0.3f);
    static readonly Color GreenBulb = new Color(0.1f, 0.9f, 0.2f);
    static readonly Color RedBulb   = new Color(0.95f, 0.1f, 0.1f);
    static readonly Color WinBulb   = new Color(1f, 0.85f, 0.1f);

    public void Init(Image bulbImg, Image glowImg, Text lbl)
    {
        bulb = bulbImg; glow = glowImg; label = lbl;
        SetNeutral();
    }

    public void SetNeutral()  => StartCoroutine(Animate(Neutral, 0f, "?"));
    public void SetGreen()    => StartCoroutine(Animate(GreenBulb, 1f, "✓"));
    public void SetRed()      => StartCoroutine(Animate(RedBulb, 1f, "✗"));
    public void SetWin()      => StartCoroutine(WinPulse());

    IEnumerator Animate(Color target, float glowAlpha, string txt)
    {
        if (label) label.text = txt;
        Color startBulb = bulb.color;
        Color startGlow = glow.color;
        Color targetGlow = new Color(target.r, target.g, target.b, glowAlpha * 0.55f);
        float t = 0f;
        while (t < 1f)
        {
            t += Time.deltaTime / 0.18f;
            float ease = 1 - Mathf.Pow(1 - Mathf.Clamp01(t), 3);
            bulb.color = Color.Lerp(startBulb, target, ease);
            glow.color = Color.Lerp(startGlow, targetGlow, ease);
            // scale pulse
            float scale = 1f + 0.18f * Mathf.Sin(Mathf.Clamp01(t) * Mathf.PI);
            bulb.transform.localScale = Vector3.one * scale;
            yield return null;
        }
        bulb.transform.localScale = Vector3.one;
        bulb.color = target;
        glow.color = targetGlow;
    }

    IEnumerator WinPulse()
    {
        if (label) label.text = "★";
        for (int i = 0; i < 6; i++)
        {
            yield return StartCoroutine(Animate(WinBulb, 1f, "★"));
            yield return StartCoroutine(Animate(GreenBulb, 0.6f, "★"));
        }
    }
}

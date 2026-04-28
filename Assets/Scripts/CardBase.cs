using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public enum CardState { Normal, Selected, Matched, Wrong }

[RequireComponent(typeof(Button), typeof(Image))]
public abstract class CardBase : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    protected Image bg;
    protected Button btn;
    CardState state = CardState.Normal;

    protected static readonly Color CNormal   = new Color(0.08f, 0.12f, 0.28f);
    protected static readonly Color CSelected = new Color(0.15f, 0.45f, 0.90f);
    protected static readonly Color CHover    = new Color(0.12f, 0.20f, 0.42f);
    protected static readonly Color CMatched  = new Color(0.07f, 0.48f, 0.18f);
    protected static readonly Color CWrong    = new Color(0.55f, 0.08f, 0.08f);

    protected virtual void Awake()
    {
        bg  = GetComponent<Image>();
        btn = GetComponent<Button>();
        btn.transition = Selectable.Transition.None;
        btn.onClick.AddListener(OnClick);
        bg.color = CNormal;
    }

    public void SetState(CardState s)
    {
        state = s;
        StopAllCoroutines();
        btn.interactable = s != CardState.Matched;
        switch (s)
        {
            case CardState.Normal:
                StartCoroutine(LerpColor(CNormal, 0.2f));
                StartCoroutine(LerpScale(Vector3.one, 0.2f));
                break;
            case CardState.Selected:
                StartCoroutine(LerpColor(CSelected, 0.12f));
                StartCoroutine(PunchScale(0.93f, 1.1f));
                break;
            case CardState.Matched:
                StartCoroutine(LerpColor(CMatched, 0.15f));
                StartCoroutine(MatchBounce());
                break;
            case CardState.Wrong:
                StartCoroutine(ShakeWrong());
                break;
        }
    }

    IEnumerator LerpColor(Color target, float dur)
    {
        Color start = bg.color;
        for (float t = 0; t < dur; t += Time.deltaTime)
        {
            bg.color = Color.Lerp(start, target, t / dur);
            yield return null;
        }
        bg.color = target;
    }

    IEnumerator LerpScale(Vector3 target, float dur)
    {
        Vector3 start = transform.localScale;
        for (float t = 0; t < dur; t += Time.deltaTime)
        {
            float e = 1 - Mathf.Pow(1 - t / dur, 2);
            transform.localScale = Vector3.Lerp(start, target, e);
            yield return null;
        }
        transform.localScale = target;
    }

    IEnumerator PunchScale(float down, float up)
    {
        yield return StartCoroutine(LerpScale(Vector3.one * down, 0.07f));
        yield return StartCoroutine(LerpScale(Vector3.one * up, 0.09f));
        yield return StartCoroutine(LerpScale(Vector3.one, 0.1f));
    }

    IEnumerator MatchBounce()
    {
        yield return StartCoroutine(LerpScale(Vector3.one * 1.18f, 0.12f));
        yield return StartCoroutine(LerpScale(Vector3.one * 0.95f, 0.08f));
        yield return StartCoroutine(LerpScale(Vector3.one, 0.09f));
    }

    IEnumerator ShakeWrong()
    {
        bg.color = CWrong;
        var rt = GetComponent<RectTransform>();
        Vector2 origin = rt.anchoredPosition;
        float[] offsets = { 14f, -14f, 10f, -10f, 6f, -6f, 0f };
        foreach (float ox in offsets)
        {
            rt.anchoredPosition = origin + new Vector2(ox, 0);
            yield return new WaitForSeconds(0.05f);
        }
        rt.anchoredPosition = origin;
    }

    public void OnPointerEnter(PointerEventData _)
    {
        if (state == CardState.Normal)
        {
            StopAllCoroutines();
            StartCoroutine(LerpColor(CHover, 0.08f));
            StartCoroutine(LerpScale(Vector3.one * 1.04f, 0.08f));
        }
    }

    public void OnPointerExit(PointerEventData _)
    {
        if (state == CardState.Normal)
        {
            StopAllCoroutines();
            StartCoroutine(LerpColor(CNormal, 0.12f));
            StartCoroutine(LerpScale(Vector3.one, 0.12f));
        }
    }

    protected abstract void OnClick();
}

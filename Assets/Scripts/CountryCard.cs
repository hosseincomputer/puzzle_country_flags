using UnityEngine;
using UnityEngine.UI;

public class CountryCard : CardBase
{
    public int countryIndex;

    public static CountryCard Create(Transform parent, int index, float x, float y, float w, float h)
    {
        var go = new GameObject("Country_" + CountryDatabase.Names[index]);
        go.transform.SetParent(parent, false);

        // RequireComponent on CardBase adds Image + Button, which creates RectTransform
        var card = go.AddComponent<CountryCard>();
        card.countryIndex = index;

        // RectTransform now exists — position it
        var rt = go.GetComponent<RectTransform>();
        rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = new Vector2(x, y);
        rt.sizeDelta = new Vector2(w, h);

        go.AddComponent<Shadow>().effectColor   = new Color(0, 0, 0, 0.6f);
        go.GetComponent<Shadow>().effectDistance = new Vector2(4, -4);

        var ol = go.AddComponent<Outline>();
        ol.effectColor    = new Color(0.3f, 0.5f, 0.9f, 0.5f);
        ol.effectDistance = new Vector2(1, -1);

        // Label child — add Text first so RectTransform is created, then stretch it
        var txtGO = new GameObject("Label");
        txtGO.transform.SetParent(go.transform, false);
        var txt = txtGO.AddComponent<Text>();
        txt.text = CountryDatabase.Names[index];
        txt.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        txt.fontSize = 18;
        txt.fontStyle = FontStyle.Bold;
        txt.color = Color.white;
        txt.alignment = TextAnchor.MiddleCenter;
        txt.horizontalOverflow = HorizontalWrapMode.Wrap;
        txt.raycastTarget = false;

        var trt = txtGO.GetComponent<RectTransform>();
        trt.anchorMin = Vector2.zero;
        trt.anchorMax = Vector2.one;
        trt.offsetMin = trt.offsetMax = Vector2.zero;

        var sh = txtGO.AddComponent<Shadow>();
        sh.effectColor    = new Color(0, 0, 0, 0.8f);
        sh.effectDistance = new Vector2(1, -1);

        return card;
    }

    protected override void OnClick()
    {
        GameManager.Instance.SelectCountry(countryIndex, this);
    }
}

using UnityEngine;
using UnityEngine.UI;

public class FlagCard : CardBase
{
    public int countryIndex;

    public static FlagCard Create(Transform parent, int countryIdx, float x, float y, float w, float h)
    {
        var go = new GameObject("Flag_" + CountryDatabase.Names[countryIdx]);
        go.transform.SetParent(parent, false);

        // RequireComponent on CardBase adds Image + Button, which creates RectTransform
        var card = go.AddComponent<FlagCard>();
        card.countryIndex = countryIdx;

        // RectTransform now exists — position it
        var rt = go.GetComponent<RectTransform>();
        rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = new Vector2(x, y);
        rt.sizeDelta = new Vector2(w, h);

        go.AddComponent<Shadow>().effectColor    = new Color(0, 0, 0, 0.65f);
        go.GetComponent<Shadow>().effectDistance  = new Vector2(5, -5);

        var ol = go.AddComponent<Outline>();
        ol.effectColor    = new Color(0.3f, 0.5f, 0.9f, 0.45f);
        ol.effectDistance = new Vector2(1, -1);

        // Flag image child — add Image first so RectTransform is created
        var flagGO = new GameObject("FlagImage");
        flagGO.transform.SetParent(go.transform, false);
        var flagImg = flagGO.AddComponent<Image>();
        var tex = FlagTextureGenerator.Generate(CountryDatabase.Codes[countryIdx]);
        flagImg.sprite = Sprite.Create(tex, new Rect(0, 0, tex.width, tex.height), Vector2.one * 0.5f);
        flagImg.preserveAspect = true;
        flagImg.raycastTarget  = false;

        var frt = flagGO.GetComponent<RectTransform>();
        frt.anchorMin = new Vector2(0.06f, 0.1f);
        frt.anchorMax = new Vector2(0.94f, 0.9f);
        frt.offsetMin = frt.offsetMax = Vector2.zero;

        return card;
    }

    protected override void OnClick()
    {
        GameManager.Instance.SelectFlag(countryIndex, this);
    }
}

using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    public LightIndicator lightIndicator;
    public Text scoreText;
    public GameObject winPanel;

    int selectedCountry = -1;
    int selectedFlag    = -1;
    CountryCard selCountryCard;
    FlagCard    selFlagCard;

    int matched;
    bool busy;

    void Awake() => Instance = this;

    public void SelectCountry(int idx, CountryCard card)
    {
        if (busy) return;
        if (selCountryCard != null && selCountryCard != card)
            selCountryCard.SetState(CardState.Normal);

        selectedCountry = idx;
        selCountryCard  = card;
        card.SetState(CardState.Selected);
        SoundManager.Instance.PlayClick();
        lightIndicator.SetNeutral();
        TryMatch();
    }

    public void SelectFlag(int idx, FlagCard card)
    {
        if (busy) return;
        if (selFlagCard != null && selFlagCard != card)
            selFlagCard.SetState(CardState.Normal);

        selectedFlag = idx;
        selFlagCard  = card;
        card.SetState(CardState.Selected);
        SoundManager.Instance.PlayClick();
        lightIndicator.SetNeutral();
        TryMatch();
    }

    void TryMatch()
    {
        if (selectedCountry == -1 || selectedFlag == -1) return;
        StartCoroutine(ProcessMatch(selectedCountry == selectedFlag));
    }

    IEnumerator ProcessMatch(bool correct)
    {
        busy = true;
        yield return new WaitForSeconds(0.15f);

        if (correct)
        {
            lightIndicator.SetGreen();
            selCountryCard.SetState(CardState.Matched);
            selFlagCard.SetState(CardState.Matched);
            SoundManager.Instance.PlayCorrect();
            matched++;
            UpdateScore();
            Reset();

            if (matched >= CountryDatabase.Count)
            {
                yield return new WaitForSeconds(0.7f);
                SoundManager.Instance.PlayWin();
                lightIndicator.SetWin();
                if (winPanel) winPanel.SetActive(true);
            }
        }
        else
        {
            lightIndicator.SetRed();
            selCountryCard.SetState(CardState.Wrong);
            selFlagCard.SetState(CardState.Wrong);
            SoundManager.Instance.PlayWrong();
            yield return new WaitForSeconds(0.85f);
            selCountryCard?.SetState(CardState.Normal);
            selFlagCard?.SetState(CardState.Normal);
            lightIndicator.SetNeutral();
            Reset();
        }

        busy = false;
    }

    void Reset()
    {
        selectedCountry = -1; selectedFlag = -1;
        selCountryCard  = null; selFlagCard = null;
    }

    void UpdateScore()
    {
        if (scoreText) scoreText.text = $"Matched: {matched} / {CountryDatabase.Count}";
    }
}

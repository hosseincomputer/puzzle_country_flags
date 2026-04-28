using UnityEngine;

public class SoundManager : MonoBehaviour
{
    public static SoundManager Instance;

    AudioSource src;
    AudioClip clickClip, correctClip, wrongClip, winClip;

    void Awake()
    {
        Instance = this;
        src = gameObject.AddComponent<AudioSource>();
        src.volume = 0.8f;
        clickClip   = MakeTone(new[] { 600f }, new[] { 0.06f }, new[] { 0.3f });
        correctClip = MakeTone(new[] { 523f, 659f, 784f, 1047f }, new[] { 0.12f, 0.12f, 0.12f, 0.25f }, new[] { 0.5f, 0.5f, 0.5f, 0.5f });
        wrongClip   = MakeTone(new[] { 392f, 311f, 220f }, new[] { 0.1f, 0.1f, 0.18f }, new[] { 0.4f, 0.35f, 0.3f });
        winClip     = MakeWin();
    }

    public void PlayClick()   => src.PlayOneShot(clickClip);
    public void PlayCorrect() => src.PlayOneShot(correctClip);
    public void PlayWrong()   => src.PlayOneShot(wrongClip);
    public void PlayWin()     => src.PlayOneShot(winClip);

    static AudioClip MakeTone(float[] freqs, float[] durations, float[] amps)
    {
        int rate = 44100;
        int total = 0;
        foreach (var d in durations) total += (int)(rate * d);
        var data = new float[total];
        int pos = 0;
        for (int n = 0; n < freqs.Length; n++)
        {
            int len = (int)(rate * durations[n]);
            for (int i = 0; i < len; i++)
            {
                float t = i / (float)rate;
                float env = Mathf.Sin(Mathf.PI * i / len);
                data[pos + i] = amps[n] * Mathf.Sin(2 * Mathf.PI * freqs[n] * t) * env;
            }
            pos += len;
        }
        var clip = AudioClip.Create("sfx", total, 1, rate, false);
        clip.SetData(data, 0);
        return clip;
    }

    static AudioClip MakeWin()
    {
        int rate = 44100;
        float[][] notes = { new[]{523f,.15f,.5f}, new[]{523f,.1f,.5f}, new[]{523f,.1f,.5f},
                            new[]{698f,.35f,.5f}, new[]{784f,.15f,.5f},
                            new[]{698f,.35f,.5f}, new[]{784f,.6f,.5f} };
        int total = 0;
        foreach (var n in notes) total += (int)(rate * n[1]);
        var data = new float[total];
        int pos = 0;
        foreach (var n in notes)
        {
            int len = (int)(rate * n[1]);
            for (int i = 0; i < len; i++)
            {
                float t = i / (float)rate;
                float env = Mathf.Sin(Mathf.PI * i / len);
                data[pos + i] = n[2] * (Mathf.Sin(2 * Mathf.PI * n[0] * t) + 0.3f * Mathf.Sin(4 * Mathf.PI * n[0] * t)) * env;
            }
            pos += len;
        }
        var clip = AudioClip.Create("win", total, 1, rate, false);
        clip.SetData(data, 0);
        return clip;
    }
}

using System.Collections;
using UnityEngine;

/// <summary>Lightning flash, then thunder: a longer delay means a farther, quieter strike.</summary>
public class Thunder : MonoBehaviour
{
    public AudioSource source;
    public AudioClip[] clips;
    public float minWait = 30, maxWait = 60, flashSeconds = 0.12f, maxDelay = 2;
    public Color flashColor = new Color(0.3f, 0.35f, 0.5f);

    float wait;
    int last = -1;

    void Start() => wait = Random.Range(minWait, maxWait);

    void Update()
    {
        wait -= Time.deltaTime;
        if (wait > 0) return;
        wait = Random.Range(minWait, maxWait);
        StartCoroutine(Strike());
    }

    IEnumerator Strike()
    {
        var normal = RenderSettings.ambientLight;
        RenderSettings.ambientLight = flashColor;
        yield return new WaitForSeconds(flashSeconds);
        RenderSettings.ambientLight = normal;

        float delay = Random.Range(0.3f, maxDelay);
        yield return new WaitForSeconds(delay);
        if (clips == null || clips.Length == 0) yield break;
        last = Footsteps.PickClipIndex(clips.Length, last);
        source.pitch = Random.Range(0.9f, 1.1f);
        source.PlayOneShot(clips[last], Mathf.Lerp(1, 0.6f, delay / maxDelay));
    }
}

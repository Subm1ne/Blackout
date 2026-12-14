using UnityEngine;

public class Thunder : MonoBehaviour
{
    public AudioSource source;
    public AudioClip[] clips;
    public float minWait = 30, maxWait = 60;

    float wait;
    int last = -1;

    void Start() => wait = Random.Range(minWait, maxWait);

    void Update()
    {
        wait -= Time.deltaTime;
        if (wait > 0) return;
        wait = Random.Range(minWait, maxWait);
        if (clips == null || clips.Length == 0) return;
        last = Footsteps.PickClipIndex(clips.Length, last);
        source.pitch = Random.Range(0.9f, 1.1f);
        source.PlayOneShot(clips[last], Random.Range(0.6f, 1f));
    }
}

using UnityEngine;

/// <summary>Fades a room's ambience in while the player is inside the trigger.</summary>
public class RoomAmbience : MonoBehaviour
{
    public AudioSource source;
    public float fadeSeconds = 1.5f;

    bool inside;

    void Start()
    {
        source.volume = 0;
        if (source.clip) source.Play();
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player")) inside = true;
    }

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player")) inside = false;
    }

    void Update() =>
        source.volume = Mathf.MoveTowards(source.volume, inside ? 1 : 0, Time.deltaTime / fadeSeconds);
}

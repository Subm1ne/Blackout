using UnityEngine;

/// <summary>Fuse or battery, collected by walking into its trigger.</summary>
[RequireComponent(typeof(Collider))]
public class Pickup : MonoBehaviour
{
    public enum Kind { Fuse, Battery }

    public Kind kind;
    public GameState state;
    public AudioSource sound;
    public AudioSource hint; // optional 3D loop that leads the player to a fuse
    public Renderer model;
    public float batteryAmount = 0.5f;

    void Start()
    {
        if (hint && hint.clip) hint.Play();
    }

    void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;
        if (kind == Kind.Fuse) state.TakeFuse();
        else other.GetComponentInChildren<Flashlight>().Recharge(batteryAmount);

        if (hint) hint.Stop();
        if (sound.clip) sound.Play();
        GetComponent<Collider>().enabled = false;
        model.enabled = false;
    }
}

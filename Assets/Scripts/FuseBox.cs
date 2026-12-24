using UnityEngine;

public class FuseBox : Interactable
{
    public AudioSource hum;    // 3D loop
    public AudioSource insert; // fuse inserted
    public AudioSource surge;  // power comes back

    void Start()
    {
        if (hum.clip) hum.Play();
    }

    public override string Prompt(GameState state) =>
        state.PowerOn ? "The power is on" : state.Carried > 0 ? "Insert fuses" : "Fuses are missing";

    public override bool CanUse(GameState state) => state.Carried > 0;

    public override void Interact(GameState state)
    {
        if (state.InsertFuses() == 0) return;
        if (insert.clip) insert.Play();
        if (state.PowerOn && surge.clip) surge.Play();
    }
}

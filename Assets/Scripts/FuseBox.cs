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
        state.PowerOn ? "Power is on" : state.Carried > 0 ? "Insert fuses" : "You need fuses";

    public override void Interact(GameState state)
    {
        if (state.InsertFuses() == 0) return;
        if (insert.clip) insert.Play();
        if (state.PowerOn && surge.clip) surge.Play();
    }
}

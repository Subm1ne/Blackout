using UnityEngine;

/// <summary>The only way out. Its electric lock opens when the power is back; opening it ends the game.</summary>
public class FrontDoor : Interactable
{
    public GameState state;
    public Menu menu;
    public Transform leftLeaf, rightLeaf;
    public Renderer lamp;      // on the lock: dead without power, green once it is back
    public Material lampOpen;
    public Light lampLight;
    public float openAngle = 100, openSeconds = 1.6f;
    public AudioSource source;
    public AudioClip lockedClip, unlockClip, openClip;
    public float unlockDelay = 1.5f; // lets the surge at the fuse box ring out first

    float amount;
    bool open;

    void Start() => state.PowerRestored += () =>
    {
        lamp.sharedMaterial = lampOpen;
        lampLight.enabled = true;
        if (!unlockClip) return;
        source.clip = unlockClip;
        source.PlayDelayed(unlockDelay);
    };

    public override string Prompt(GameState state) => state.PowerOn ? "Leave the house" : "Locked. No power.";
    public override bool CanUse(GameState state) => state.PowerOn;

    public override void Interact(GameState state)
    {
        if (open) return;
        open = state.PowerOn;
        var clip = open ? openClip : lockedClip;
        if (clip) source.PlayOneShot(clip);
        if (open) menu.Win();
    }

    void Update()
    {
        if (!open || amount >= 1) return;
        amount = Mathf.Min(1, amount + Time.deltaTime / openSeconds);
        float angle = Mathf.SmoothStep(0, openAngle, amount);
        leftLeaf.localRotation = Quaternion.Euler(0, -angle, 0);
        rightLeaf.localRotation = Quaternion.Euler(0, angle, 0);
    }
}

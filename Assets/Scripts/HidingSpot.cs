using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>Wardrobe or bed: E to hide, E again to leave.</summary>
public class HidingSpot : Interactable
{
    public Transform inside;
    public AudioSource source;
    public AudioClip enterClip, exitClip;
    public float eyeHeight = 1.65f; // low for under the bed

    PlayerController player;
    Vector3 outside;
    bool hidden;
    int enteredFrame;

    public override string Prompt(GameState state) => "Hide";

    public override void Interact(GameState state)
    {
        player = FindAnyObjectByType<PlayerController>();
        outside = player.transform.position;
        Move(inside.position, true);
        enteredFrame = Time.frameCount;
        if (enterClip) source.PlayOneShot(enterClip);
    }

    void Update()
    {
        if (!hidden || Time.frameCount == enteredFrame || Time.timeScale == 0) return;
        if (Keyboard.current == null || !Keyboard.current.eKey.wasPressedThisFrame) return;
        Move(outside, false);
        if (exitClip) source.PlayOneShot(exitClip);
    }

    void Move(Vector3 position, bool hide)
    {
        hidden = hide;
        player.IsHidden = hide;
        var body = player.GetComponent<CharacterController>();
        body.enabled = false;
        player.transform.position = position;
        body.enabled = !hide;
        if (hide) player.view.localPosition = Vector3.up * eyeHeight;
    }
}

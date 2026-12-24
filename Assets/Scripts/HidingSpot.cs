using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>Wardrobe or curtain: E to step in, E again to step out.</summary>
public class HidingSpot : Interactable
{
    public Transform inside; // looks out of the hiding spot
    public Transform leftDoor, rightDoor; // wardrobes only, turning on their hinges
    public AudioSource source;
    public AudioClip enterClip, exitClip, shutClip; // shutClip: the wardrobe doors closing
    public float eyeHeight = 1.65f;
    public float openAngle = 105, ajarAngle = 35; // ajar: a slit to watch through while inside

    const float DoorSeconds = 1.6f, CurtainSeconds = 0.7f;

    PlayerController player;
    Vector3 outside;
    bool hidden, moving;

    public override string Prompt(GameState state) => "Hide";

    public override void Interact(GameState state)
    {
        if (moving) return;
        player = FindAnyObjectByType<PlayerController>();
        outside = player.transform.position;
        StartCoroutine(StepIn());
    }

    void Update()
    {
        if (!hidden || moving || Time.timeScale == 0) return;
        if (Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame) StartCoroutine(StepOut());
    }

    IEnumerator StepIn()
    {
        Hold();
        if (enterClip) source.PlayOneShot(enterClip);
        var body = player.transform;
        var view = player.view;
        var from = body.position;
        var turn = body.rotation;
        var look = view.localRotation;
        float eye = view.localPosition.y;
        bool shut = false;
        float length = leftDoor ? DoorSeconds : CurtainSeconds;
        for (float t = 0; t < length; t += Time.deltaTime)
        {
            if (leftDoor)
            {
                body.position = Vector3.Lerp(Vector3.Lerp(from, Front, Ease(0, 0.5f, t)), inside.position, Ease(0.55f, 1.15f, t));
                // face the wardrobe, step in, then turn round
                body.rotation = t < 0.7f ? Quaternion.Slerp(turn, TurnedBy(180), Ease(0, 0.5f, t)) : TurnedBy(180 * (1 - Ease(0.7f, 1.35f, t)));
                Swing(Mathf.Lerp(openAngle * Ease(0, 0.55f, t), ajarAngle, Ease(1.1f, DoorSeconds, t)));
                HoldLight(Ease(0.7f, 1.35f, t));
                if (!shut && shutClip && t > DoorSeconds - 0.15f)
                {
                    shut = true;
                    source.PlayOneShot(shutClip);
                }
            }
            else
            {
                body.position = Vector3.Lerp(from, inside.position, Ease(0, length, t));
                body.rotation = Quaternion.Slerp(turn, inside.rotation, Ease(0, length, t));
            }
            view.localRotation = Quaternion.Slerp(look, Quaternion.identity, Ease(0, 0.5f, t));
            view.localPosition = Vector3.up * Mathf.Lerp(eye, eyeHeight, Ease(0, length, t));
            yield return null;
        }
        Swing(ajarAngle);
        player.Place(inside.position, inside.rotation);
        player.enabled = hidden = true;
        moving = false;
    }

    IEnumerator StepOut()
    {
        Hold();
        if (exitClip) source.PlayOneShot(exitClip);
        var body = player.transform;
        var view = player.view;
        var turn = body.rotation;
        var look = view.localRotation;
        float stand = player.standHeight - 0.15f, walk = leftDoor ? 1.3f : CurtainSeconds;
        for (float t = 0; t < walk; t += Time.deltaTime)
        {
            Swing(Mathf.Lerp(ajarAngle, openAngle, Ease(0, 0.5f, t)));
            if (leftDoor) HoldLight(1 - Ease(0.3f, 0.9f, t));
            body.position = leftDoor
                ? Vector3.Lerp(Vector3.Lerp(inside.position, Front, Ease(0.3f, 0.9f, t)), outside, Ease(0.8f, walk, t))
                : Vector3.Lerp(inside.position, outside, Ease(0, walk, t));
            body.rotation = Quaternion.Slerp(turn, inside.rotation, Ease(0, 0.4f, t));
            view.localRotation = Quaternion.Slerp(look, Quaternion.identity, Ease(0, 0.4f, t));
            view.localPosition = Vector3.up * Mathf.Lerp(eyeHeight, stand, Ease(0, walk, t));
            yield return null;
        }
        player.Place(outside, inside.rotation);
        player.GetComponent<CharacterController>().enabled = player.enabled = true;
        player.IsHidden = hidden = false;

        // the doors fall shut behind the player, who can already walk
        for (float t = 0; leftDoor && t < 0.45f; t += Time.deltaTime)
        {
            Swing(openAngle * (1 - Ease(0, 0.45f, t)));
            yield return null;
        }
        Swing(0);
        if (leftDoor && shutClip) source.PlayOneShot(shutClip);
        moving = false;
    }

    /// <summary>The player cannot act, and counts as hidden so that nobody is caught halfway in or out.</summary>
    void Hold()
    {
        moving = true;
        player.IsHidden = true;
        player.enabled = player.GetComponent<CharacterController>().enabled = false;
    }

    Vector3 Front => inside.position + inside.forward * 1.2f; // clear of the open doors

    Quaternion TurnedBy(float degrees) => inside.rotation * Quaternion.Euler(0, degrees, 0);

    void Swing(float angle)
    {
        if (!leftDoor) return;
        leftDoor.localRotation = Quaternion.Euler(0, -angle, 0);
        rightDoor.localRotation = Quaternion.Euler(0, angle, 0);
    }

    void HoldLight(float amount) =>
        player.GetComponentInChildren<Flashlight>().HeldOut = inside.forward * (0.8f * amount);

    static float Ease(float from, float to, float t) => Mathf.SmoothStep(0, 1, Mathf.InverseLerp(from, to, t));
}

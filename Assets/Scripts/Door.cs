using UnityEngine;

/// <summary>Hinged door (openAngle, swings away from whoever opens it) or sliding drawer (openOffset).</summary>
public class Door : Interactable
{
    public float openAngle;
    public Vector3 openOffset;
    public float speed = 2;
    public AudioSource source;
    public AudioClip openClip, closeClip;

    public bool IsOpen => open;
    public Vector3 Center { get; private set; } // panel centre when closed

    bool open;
    float amount; // -1..1: 0 is closed, the sign is the side it swings to
    float side = 1;
    Vector3 closedPosition, closedForward;
    Quaternion closedRotation;

    void Start()
    {
        closedPosition = transform.localPosition;
        closedRotation = transform.localRotation;
        closedForward = transform.forward;
        Center = GetComponentInChildren<Renderer>().bounds.center;
    }

    public void Open(Vector3 opener)
    {
        if (!open) Toggle(opener);
    }

    public override string Prompt(GameState state) => open ? "Close" : "Open";

    public override void Interact(GameState state) => Toggle(Camera.main.transform.position);

    /// <summary>Sign of the swing that carries the leaf away from the opener. The leaf lies along local +x,
    /// so a positive angle moves it towards local -z.</summary>
    public static float SwingSide(float openAngle, float openerForward) =>
        openAngle == 0 ? 1 : (openerForward > 0 ? 1 : -1) * Mathf.Sign(openAngle);

    void Toggle(Vector3 opener)
    {
        open = !open;
        if (open) side = SwingSide(openAngle, Vector3.Dot(closedForward, opener - transform.position));
        var clip = open ? openClip : closeClip;
        if (clip) source.PlayOneShot(clip);
    }

    void Update()
    {
        float goal = open ? side : 0;
        if (amount == goal) return; // at rest: moving it anyway would make physics and rendering update it every frame
        amount = Mathf.MoveTowards(amount, goal, speed * Time.deltaTime);
        transform.localRotation = closedRotation * Quaternion.Euler(0, openAngle * amount, 0);
        transform.localPosition = closedPosition + openOffset * amount;
    }
}

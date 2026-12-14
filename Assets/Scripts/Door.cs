using UnityEngine;

/// <summary>Hinged door (openAngle) or sliding drawer (openOffset).</summary>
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
    float amount;
    Vector3 closedPosition;
    Quaternion closedRotation;

    void Start()
    {
        closedPosition = transform.localPosition;
        closedRotation = transform.localRotation;
        Center = GetComponentInChildren<Renderer>().bounds.center;
    }

    public void Open()
    {
        if (!open) Interact(null);
    }

    public override string Prompt(GameState state) => open ? "Close" : "Open";

    public override void Interact(GameState state)
    {
        open = !open;
        var clip = open ? openClip : closeClip;
        if (clip) source.PlayOneShot(clip);
    }

    void Update()
    {
        amount = Mathf.MoveTowards(amount, open ? 1 : 0, speed * Time.deltaTime);
        transform.localRotation = closedRotation * Quaternion.Euler(0, openAngle * amount, 0);
        transform.localPosition = closedPosition + openOffset * amount;
    }
}

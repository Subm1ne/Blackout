using UnityEngine;
using UnityEngine.InputSystem;

public class Interactor : MonoBehaviour
{
    public GameState state;
    public float reach = 2;

    /// <summary>What to show on screen, null for nothing.</summary>
    public string Prompt => player.IsHidden ? player.enabled ? "Step out" : null : target ? target.Prompt(state) : null;
    public bool CanUse => player.IsHidden || target && target.CanUse(state);

    Interactable target;
    PlayerController player;

    void Awake() => player = GetComponentInParent<PlayerController>();

    void Update()
    {
        target = null;
        if (Time.timeScale == 0 || player.IsHidden || !player.enabled) return;
        if (Physics.Raycast(transform.position, transform.forward, out var hit, reach,
                Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore))
            target = hit.collider.GetComponentInParent<Interactable>();
        if (target && Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame)
            target.Interact(state);
    }
}

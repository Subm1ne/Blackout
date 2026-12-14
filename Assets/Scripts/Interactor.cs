using UnityEngine;
using UnityEngine.InputSystem;

public class Interactor : MonoBehaviour
{
    public GameState state;
    public float reach = 2;

    Interactable target;
    PlayerController player;

    void Awake() => player = GetComponentInParent<PlayerController>();

    void Update()
    {
        target = null;
        if (Time.timeScale == 0 || player.IsHidden) return;
        if (Physics.Raycast(transform.position, transform.forward, out var hit, reach,
                Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore))
            target = hit.collider.GetComponentInParent<Interactable>();
        if (target && Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame)
            target.Interact(state);
    }

    void OnGUI()
    {
        if (Time.timeScale == 0) return;
        GUI.Label(new Rect(20, 20, 300, 25), $"Fuses: {state.Inserted + state.Carried}/{state.fusesNeeded}");
        if (player.IsHidden)
            GUI.Label(new Rect(Screen.width / 2 - 100, Screen.height * 0.6f, 200, 25), "E - Leave");
        else if (target)
            GUI.Label(new Rect(Screen.width / 2 - 100, Screen.height * 0.6f, 200, 25), "E - " + target.Prompt(state));
    }
}

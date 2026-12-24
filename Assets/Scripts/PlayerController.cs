using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
public class PlayerController : MonoBehaviour
{
    public Transform view;
    public float walkSpeed = 2.5f, runSpeed = 4.5f, crouchSpeed = 1.3f, lookSpeed = 0.1f;
    public float standHeight = 1.8f, crouchHeight = 1.1f;

    public bool IsRunning { get; private set; }
    public bool IsCrouching { get; private set; }
    public bool IsMoving { get; private set; }
    public bool IsHidden { get; set; }

    CharacterController body;
    float pitch, fall;

    void Awake() => body = GetComponent<CharacterController>();

    void Update()
    {
        var keys = Keyboard.current;
        var mouse = Mouse.current;
        if (keys == null || mouse == null || Time.timeScale == 0) return;

        var look = mouse.delta.ReadValue() * lookSpeed;
        transform.Rotate(0, look.x, 0);
        pitch = Mathf.Clamp(pitch - look.y, -85, 85);
        view.localRotation = Quaternion.Euler(pitch, 0, 0);

        if (IsHidden)
        {
            IsRunning = IsMoving = false;
            return;
        }

        var input = Vector2.ClampMagnitude(new Vector2(
            (keys.dKey.isPressed ? 1 : 0) - (keys.aKey.isPressed ? 1 : 0),
            (keys.wKey.isPressed ? 1 : 0) - (keys.sKey.isPressed ? 1 : 0)), 1);

        // stay crouched while something is overhead
        IsCrouching = keys.leftCtrlKey.isPressed || (IsCrouching && !CanStand());
        IsMoving = input != Vector2.zero;
        IsRunning = !IsCrouching && keys.leftShiftKey.isPressed && IsMoving;

        body.height = IsCrouching ? crouchHeight : standHeight;
        body.center = Vector3.up * (body.height / 2);
        view.localPosition = Vector3.up * (body.height - 0.15f);

        float speed = IsCrouching ? crouchSpeed : IsRunning ? runSpeed : walkSpeed;
        fall = body.isGrounded ? -2 : fall - 9.81f * Time.deltaTime;
        var move = (transform.right * input.x + transform.forward * input.y) * speed;
        body.Move((move + Vector3.up * fall) * Time.deltaTime);
    }

    /// <summary>Puts the player somewhere else, standing and looking straight ahead.</summary>
    public void Place(Vector3 position, Quaternion rotation)
    {
        transform.SetPositionAndRotation(position, rotation);
        Physics.SyncTransforms(); // not by switching the controller off: the rooms left behind would never hear about it
        pitch = fall = 0;
        view.localRotation = Quaternion.identity;
    }

    bool CanStand() =>
        !Physics.Raycast(transform.position + Vector3.up * body.height, Vector3.up, standHeight - body.height);
}

using UnityEngine;
using UnityEngine.InputSystem;

public class Flashlight : MonoBehaviour
{
    public Light beam;
    public AudioSource click, lowBuzz; // lowBuzz: looping source
    public float batterySeconds = 240, lowLevel = 0.2f, fullDistance = 3; // beam is dimmed on anything closer than this

    public float Charge { get; private set; } = 1;
    public Vector3 HeldOut { get; set; } // moves the light, not the view: out through the slit of a wardrobe

    bool on = true;
    float intensity, near = 1;
    Vector3 rest;

    void Start()
    {
        intensity = beam.intensity;
        rest = beam.transform.localPosition;
    }

    public void Recharge(float amount) => Charge = Mathf.Clamp01(Charge + amount);

    void Update()
    {
        if (Time.timeScale == 0) return;

        if (Keyboard.current != null && Keyboard.current.fKey.wasPressedThisFrame)
        {
            on = !on;
            if (click.clip) click.Play();
        }

        if (on) Charge = Drain(Charge, Time.deltaTime, batterySeconds);
        bool lit = on && Charge > 0;
        bool low = lit && Charge < lowLevel;

        beam.enabled = lit;
        beam.transform.position = beam.transform.parent.TransformPoint(rest) + HeldOut;
        // light falls off with distance squared, so without this anything within arm's reach burns out to white
        near = Mathf.MoveTowards(near, NearFactor(Physics.Raycast(transform.position + HeldOut, transform.forward, out var hit, fullDistance,
            Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore) ? hit.distance : fullDistance, fullDistance), Time.deltaTime * 4);
        beam.intensity = intensity * near * (low && Random.value < 0.08f ? 0.2f : 1);

        if (lowBuzz.clip && low != lowBuzz.isPlaying)
        {
            if (low) lowBuzz.Play();
            else lowBuzz.Stop();
        }
    }

    public static float NearFactor(float distance, float full) =>
        Mathf.Clamp(distance * distance / (full * full), 0.12f, 1);

    public static float Drain(float charge, float deltaTime, float life) =>
        Mathf.Max(0, charge - deltaTime / life);
}

using UnityEngine;
using UnityEngine.InputSystem;

public class Flashlight : MonoBehaviour
{
    public Light beam;
    public AudioSource click, lowBuzz; // lowBuzz: looping source
    public float batterySeconds = 240, lowLevel = 0.2f;

    public float Charge { get; private set; } = 1;

    bool on = true;
    float intensity;

    void Start() => intensity = beam.intensity;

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
        beam.intensity = low && Random.value < 0.08f ? intensity * 0.2f : intensity;

        if (lowBuzz.clip && low != lowBuzz.isPlaying)
        {
            if (low) lowBuzz.Play();
            else lowBuzz.Stop();
        }
    }

    public static float Drain(float charge, float deltaTime, float life) =>
        Mathf.Max(0, charge - deltaTime / life);
}

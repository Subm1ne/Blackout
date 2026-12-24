using UnityEngine;

/// <summary>Heartbeat and tension drone that rise as the creature gets closer.</summary>
public class DangerAudio : MonoBehaviour
{
    public Creature creature;
    public PlayerController player;
    public GameState state;
    public AudioSource heartbeat, tension; // both 2D loops
    public float far = 15, near = 3, tensionDistance = 10, fadeSeconds = 2;
    public float heartbeatVolume = 0.45f, tensionVolume = 0.4f; // level when the creature is closest

    void Start()
    {
        foreach (var source in new[] { heartbeat, tension })
        {
            source.volume = 0;
            if (source.clip) source.Play();
        }
    }

    void Update()
    {
        var gap = creature.transform.position - player.transform.position;
        gap.y *= 3; // right above, but a floor away, is not close
        float distance = creature.isActiveAndEnabled ? gap.magnitude : float.MaxValue;
        bool chase = creature.isActiveAndEnabled && creature.Current == Creature.State.Chase;

        float level = Mathf.InverseLerp(far, near, distance);
        heartbeat.volume = level * heartbeatVolume;
        heartbeat.pitch = 1 + level * 0.4f + (chase ? 0.2f : 0);

        float target = state.PowerOn ? 0 : chase ? 1 : distance < tensionDistance ? 0.4f : 0; // the final run has its own music
        tension.volume = Mathf.MoveTowards(tension.volume, target * tensionVolume, Time.deltaTime / fadeSeconds);
    }
}

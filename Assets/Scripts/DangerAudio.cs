using UnityEngine;

/// <summary>Heartbeat and tension drone that rise as the creature gets closer.</summary>
public class DangerAudio : MonoBehaviour
{
    public Creature creature;
    public PlayerController player;
    public AudioSource heartbeat, tension; // both 2D loops
    public float far = 15, near = 3, tensionDistance = 10, fadeSeconds = 2;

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
        float distance = Vector3.Distance(creature.transform.position, player.transform.position);
        bool chase = creature.Current == Creature.State.Chase;

        float level = Mathf.InverseLerp(far, near, distance);
        heartbeat.volume = level;
        heartbeat.pitch = 1 + level * 0.4f + (chase ? 0.2f : 0);

        float target = chase ? 1 : distance < tensionDistance ? 0.4f : 0;
        tension.volume = Mathf.MoveTowards(tension.volume, target, Time.deltaTime / fadeSeconds);
    }
}

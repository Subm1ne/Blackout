using UnityEngine;
using UnityEngine.AI;

public class CreatureAudio : MonoBehaviour
{
    public Creature creature;
    public AudioSource steps, breath, voice; // all 3D; breath loops
    public AudioClip[] stepClips, growls;
    public AudioClip scream;
    public float stride = 1.4f, minGrowl = 8, maxGrowl = 16, growlVolume = 0.7f; // the scream plays at full level

    NavMeshAgent agent;
    float travelled, growlIn;
    int lastStep = -1, lastGrowl = -1;

    void Start()
    {
        agent = creature.GetComponent<NavMeshAgent>();
        growlIn = Random.Range(minGrowl, maxGrowl);
        if (breath.clip) breath.Play();
        creature.StateChanged += state =>
        {
            if (state == Creature.State.Chase && scream)
            {
                voice.Stop(); // a growl must not cover it
                voice.pitch = 1;
                voice.PlayOneShot(scream);
            }
            if (state == Creature.State.Investigate && !voice.isPlaying) growlIn = 0; // it heard something, and lets you know
        };
    }

    void Update()
    {
        travelled += agent.velocity.magnitude * Time.deltaTime;
        if (travelled >= stride)
        {
            travelled = 0;
            Play(steps, stepClips, ref lastStep);
        }

        growlIn -= Time.deltaTime;
        if (growlIn <= 0)
        {
            growlIn = Random.Range(minGrowl, maxGrowl);
            if (creature.Current != Creature.State.Chase) Play(voice, growls, ref lastGrowl, growlVolume);
        }

        breath.pitch = creature.Current == Creature.State.Chase ? 1.25f : 1;
    }

    static void Play(AudioSource source, AudioClip[] clips, ref int last, float volume = 1)
    {
        if (clips == null || clips.Length == 0) return;
        last = Footsteps.PickClipIndex(clips.Length, last);
        source.pitch = Random.Range(0.9f, 1.1f);
        source.PlayOneShot(clips[last], volume);
    }
}

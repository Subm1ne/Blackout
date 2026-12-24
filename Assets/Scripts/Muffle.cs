using System.Linq;
using UnityEngine;

/// <summary>World sounds that reach the player through walls, floors and closed doors get quieter and lose their treble.</summary>
public class Muffle : MonoBehaviour
{
    public Collider[] walls, floors, doors;
    public AudioSource[] alwaysClear; // has to be heard across the house
    public float fadeSeconds = 0.3f;

    class Sound
    {
        public AudioSource source;
        public AudioLowPassFilter filter;
        public Collider[] doors; // a door does not muffle its own creak
        public float volume, blocked;
        public bool playing;
    }

    Sound[] sounds;

    void Start() => sounds = FindObjectsByType<AudioSource>(FindObjectsInactive.Include)
        .Where(s => s.spatialBlend > 0 && !s.GetComponentInParent<PlayerController>(true) && !alwaysClear.Contains(s))
        .Select(s => new Sound
        {
            source = s,
            volume = s.volume,
            filter = s.gameObject.AddComponent<AudioLowPassFilter>(),
            doors = doors.Where(d => !d.transform.IsChildOf(s.transform.parent)).ToArray()
        }).ToArray();

    void LateUpdate()
    {
        var camera = Camera.main;
        if (!camera) return;
        var ear = camera.transform.position;
        foreach (var s in sounds)
        {
            var at = s.source.transform.position;
            bool audible = s.source.isPlaying && Vector3.Distance(ear, at) < s.source.maxDistance;
            if (audible)
            {
                float target = Blocked(ear, at, walls, floors, s.doors);
                s.blocked = s.playing ? Mathf.MoveTowards(s.blocked, target, 2 * Time.deltaTime / fadeSeconds) : target; // a new sound starts right
                s.source.volume = s.volume * Loudness(s.blocked);
                s.filter.cutoffFrequency = Cutoff(s.blocked);
            }
            s.playing = audible;
        }
    }

    /// <summary>What stands between the ear and the sound: 0 is nothing, 1 one wall, 2 the most.</summary>
    // shortcut: one straight line, so sound does not bend round an open doorway; cast side rays if that starts to feel wrong
    public static float Blocked(Vector3 ear, Vector3 source, Collider[] walls, Collider[] floors, Collider[] doors)
    {
        float distance = Vector3.Distance(ear, source), blocked = 0;
        var there = new Ray(ear, source - ear);
        var back = new Ray(source, ear - source);
        foreach (var wall in walls) // all walls of a storey are one mesh: hits far apart mean more than one wall
            if (wall.Raycast(there, out var near, distance))
                blocked += wall.Raycast(back, out var far, distance) && Vector3.Distance(near.point, far.point) > 0.6f ? 2 : 1;
        foreach (var floor in floors)
            if (floor.Raycast(there, out _, distance)) blocked += 1.5f;
        foreach (var door in doors)
            if (door.Raycast(there, out _, distance)) blocked += 0.6f;
        return Mathf.Min(blocked, 2);
    }

    public static float Loudness(float blocked) => Mathf.Pow(0.5f, blocked);

    public static float Cutoff(float blocked) => Mathf.Max(600, 20000 * Mathf.Pow(0.09f, blocked));
}

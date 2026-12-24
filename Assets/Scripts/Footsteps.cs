using UnityEngine;

[RequireComponent(typeof(PlayerController), typeof(CharacterController))]
public class Footsteps : MonoBehaviour
{
    public AudioSource source;
    public AudioClip[] wood, carpet, tile;
    public AudioClip[] creaks; // wood only; a creak can draw the creature
    public float walkStride = 1.6f, runStride = 2.2f, creakChance = 0.15f, creakHearing = 8, carpetVolume = 0.5f;

    PlayerController player;
    CharacterController body;
    SurfaceType surface;
    float travelled;
    int last = -1, lastCreak = -1;
    Creature creature;

    void Awake()
    {
        player = GetComponent<PlayerController>();
        body = GetComponent<CharacterController>();
    }

    void Start() => creature = FindAnyObjectByType<Creature>();

    void OnControllerColliderHit(ControllerColliderHit hit)
    {
        if (hit.normal.y > 0.5f && hit.collider.TryGetComponent(out Surface floor)) surface = floor.type;
    }

    void Update()
    {
        if (!body.isGrounded) return;
        travelled += new Vector2(body.velocity.x, body.velocity.z).magnitude * Time.deltaTime;
        if (travelled < (player.IsRunning ? runStride : walkStride)) return;
        travelled = 0;
        Step();
    }

    void Step()
    {
        if (surface == SurfaceType.Wood && !player.IsCrouching && creaks != null && creaks.Length > 0
            && Random.value < creakChance)
        {
            lastCreak = PickClipIndex(creaks.Length, lastCreak);
            source.PlayOneShot(creaks[lastCreak]);
            if (creature) creature.HearNoise(transform.position, creakHearing);
        }

        var clips = surface == SurfaceType.Carpet ? carpet : surface == SurfaceType.Tile ? tile : wood;
        if (clips == null || clips.Length == 0) return;
        last = PickClipIndex(clips.Length, last);
        source.pitch = Random.Range(0.9f, 1.1f);
        float volume = player.IsCrouching ? 0.35f : player.IsRunning ? 1f : 0.7f;
        source.PlayOneShot(clips[last], surface == SurfaceType.Carpet ? volume * carpetVolume : volume);
    }

    /// <summary>Random index that never repeats the previous one; -1 when there are no clips.</summary>
    public static int PickClipIndex(int count, int last)
    {
        if (count <= 0) return -1;
        if (count == 1) return 0;
        if (last < 0 || last >= count) return Random.Range(0, count);
        int index = Random.Range(0, count - 1);
        return index >= last ? index + 1 : index;
    }
}

using System;
using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public class Creature : MonoBehaviour
{
    public enum State { Patrol, Investigate, Chase }

    public PlayerController player;
    public GameState game;
    public Menu menu;
    public Transform eyes, face; // face: the head bone, what the player sees when caught
    public Transform[] patrolPoints;
    public float walkSpeed = 1.5f, chaseSpeed = 3.8f, poweredChaseSpeed = 4.3f;
    public float sightRange = 14, sightAngle = 60, runHearing = 12, walkHearing = 4;
    public float speedUpPerCatch = 0.2f, topSpeed = 4.4f; // topSpeed stays under the player's run
    public float giveUpSeconds = 5, catchDistance = 1.3f, doorReach = 1.3f;
    public float roarSeconds = 1.5f; // it stops and roars when it sees the player: the moment to run

    public State Current { get; private set; }
    public event Action<State> StateChanged;

    NavMeshAgent agent;
    Animator animator; // optional: the Mixamo model's animator, driven by "Speed"
    Door[] doors;
    Vector3 lastKnown;
    float lostSeconds, roarLeft;
    int point = -1;
    bool caught, heardNoise;

    void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        animator = GetComponentInChildren<Animator>();
    }

    void Start()
    {
        game.PowerRestored += () =>
        {
            chaseSpeed = Mathf.Max(chaseSpeed, poweredChaseSpeed); // the house wakes it up
            heardNoise = true; // and the fuse box gives the player away
        };
        doors = Array.FindAll(FindObjectsByType<Door>(), door => door.openAngle != 0);
        NextPatrolPoint();
    }

    /// <summary>A sound the player made at a spot, such as a creaking floorboard.</summary>
    public void HearNoise(Vector3 at, float range)
    {
        if (!player.IsHidden && Vector3.Distance(transform.position, at) < range) heardNoise = true;
    }

    /// <summary>After a catch: back to patrolling from the room farthest from the player, a little faster.</summary>
    public void Release()
    {
        var far = patrolPoints[0].position;
        for (int i = 1; i < patrolPoints.Length; i++)
            if (PlayerDistance(i) > Vector3.Distance(far, player.transform.position)) far = patrolPoints[i].position;
        agent.Warp(far);
        agent.isStopped = caught = heardNoise = false;
        if (roarLeft > 0) EndRoar();
        walkSpeed += speedUpPerCatch;
        chaseSpeed = Mathf.Min(chaseSpeed + speedUpPerCatch, topSpeed);
        Current = State.Patrol;
        StateChanged?.Invoke(Current);
        NextPatrolPoint();
    }

    void Update()
    {
        if (caught) return;
        bool sees = Sees();
        bool hears = Hears() || heardNoise;
        heardNoise = false;
        if (sees || hears) lastKnown = player.transform.position;
        lostSeconds = sees ? 0 : lostSeconds + Time.deltaTime;
        bool arrived = !agent.pathPending && agent.remainingDistance < 0.5f;

        var next = Decide(Current, sees, hears, lostSeconds, giveUpSeconds, arrived);
        if (next != Current)
        {
            Current = next;
            StateChanged?.Invoke(next);
            if (next == State.Chase) StartRoar();
        }
        if (roarLeft > 0) Roar();

        agent.speed = Current == State.Chase ? chaseSpeed : walkSpeed;
        if (Current == State.Chase) agent.SetDestination(sees ? player.transform.position : lastKnown);
        else if (Current == State.Investigate) agent.SetDestination(lastKnown);
        else if (arrived) NextPatrolPoint();

        OpenNearbyDoors();
        if (animator) animator.SetFloat("Speed", agent.velocity.magnitude);

        if (!player.IsHidden && Vector3.Distance(transform.position, player.transform.position) < catchDistance)
        {
            caught = true;
            agent.isStopped = true;
            menu.Caught();
        }
    }

    void StartRoar()
    {
        roarLeft = roarSeconds;
        agent.isStopped = true;
        agent.velocity = Vector3.zero;
        if (animator) animator.CrossFadeInFixedTime("Roar", 0.15f, 0, 1.1f); // the clip takes a second to rear up first
    }

    void Roar()
    {
        var to = player.transform.position - transform.position;
        to.y = 0;
        if (to != Vector3.zero)
            transform.rotation = Quaternion.RotateTowards(transform.rotation, Quaternion.LookRotation(to), 240 * Time.deltaTime);
        roarLeft -= Time.deltaTime;
        if (roarLeft <= 0) EndRoar();
    }

    void EndRoar()
    {
        roarLeft = 0;
        agent.isStopped = false;
        if (animator) animator.CrossFadeInFixedTime("Locomotion", 0.25f);
    }

    public static State Decide(State current, bool sees, bool hears, float lostSeconds, float giveUp, bool arrived)
    {
        if (sees) return State.Chase;
        if (current == State.Chase) return lostSeconds > giveUp ? State.Investigate : State.Chase;
        if (hears) return State.Investigate;
        if (current == State.Investigate && arrived) return State.Patrol;
        return current;
    }

    void OpenNearbyDoors()
    {
        var here = transform.position;
        foreach (var door in doors)
        {
            var center = door.Center;
            float height = center.y - here.y;
            if (door.IsOpen || height < 0 || height > 2.5f) continue; // closed door on this floor only
            if (new Vector2(center.x - here.x, center.z - here.z).magnitude < doorReach) door.Open(here);
        }
    }

    bool Sees()
    {
        if (player.IsHidden) return false;
        // aim at the chest: the head sits above the controller's capsule, so a ray there misses
        var to = player.transform.position + Vector3.up * 0.8f - eyes.position;
        if (to.magnitude > sightRange || Vector3.Angle(eyes.forward, to) > sightAngle) return false;
        return Physics.Raycast(eyes.position, to, out var hit, sightRange,
                   Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore)
               && hit.collider.GetComponentInParent<PlayerController>() == player;
    }

    bool Hears()
    {
        if (player.IsHidden || player.IsCrouching || !player.IsMoving) return false;
        float range = player.IsRunning ? runHearing : walkHearing;
        return Vector3.Distance(transform.position, player.transform.position) < range;
    }

    float PlayerDistance(int i) => Vector3.Distance(patrolPoints[i].position, player.transform.position);

    void NextPatrolPoint()
    {
        if (patrolPoints.Length == 0) return;
        // the nearer of two random rooms: it drifts towards the player, so it stays within earshot in a big house
        int a = Footsteps.PickClipIndex(patrolPoints.Length, point), b = Footsteps.PickClipIndex(patrolPoints.Length, point);
        point = PlayerDistance(a) < PlayerDistance(b) ? a : b;
        agent.SetDestination(patrolPoints[point].position);
    }
}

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
    public Transform eyes;
    public Transform[] patrolPoints;
    public float walkSpeed = 1.5f, chaseSpeed = 3.8f, poweredChaseSpeed = 4.3f;
    public float sightRange = 14, sightAngle = 60, runHearing = 12, walkHearing = 4;
    public float giveUpSeconds = 5, catchDistance = 1.3f;

    public State Current { get; private set; }
    public event Action<State> StateChanged;

    NavMeshAgent agent;
    Vector3 lastKnown;
    float lostSeconds;
    int point = -1;
    bool caught;

    void Awake() => agent = GetComponent<NavMeshAgent>();

    void Start()
    {
        game.PowerRestored += () => chaseSpeed = poweredChaseSpeed; // the house wakes it up
        NextPatrolPoint();
    }

    void Update()
    {
        if (caught) return;
        bool sees = Sees();
        bool hears = Hears();
        if (sees || hears) lastKnown = player.transform.position;
        lostSeconds = sees ? 0 : lostSeconds + Time.deltaTime;
        bool arrived = !agent.pathPending && agent.remainingDistance < 0.5f;

        var next = Decide(Current, sees, hears, lostSeconds, giveUpSeconds, arrived);
        if (next != Current)
        {
            Current = next;
            StateChanged?.Invoke(next);
        }

        agent.speed = Current == State.Chase ? chaseSpeed : walkSpeed;
        if (Current == State.Chase) agent.SetDestination(sees ? player.transform.position : lastKnown);
        else if (Current == State.Investigate) agent.SetDestination(lastKnown);
        else if (arrived) NextPatrolPoint();

        if (!player.IsHidden && Vector3.Distance(transform.position, player.transform.position) < catchDistance)
        {
            caught = true;
            agent.isStopped = true;
            menu.Caught();
        }
    }

    public static State Decide(State current, bool sees, bool hears, float lostSeconds, float giveUp, bool arrived)
    {
        if (sees) return State.Chase;
        if (current == State.Chase) return lostSeconds > giveUp ? State.Investigate : State.Chase;
        if (hears) return State.Investigate;
        if (current == State.Investigate && arrived) return State.Patrol;
        return current;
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

    void NextPatrolPoint()
    {
        if (patrolPoints.Length == 0) return;
        point = Footsteps.PickClipIndex(patrolPoints.Length, point);
        agent.SetDestination(patrolPoints[point].position);
    }
}

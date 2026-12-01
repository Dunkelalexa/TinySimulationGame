using System;
using UnityEngine;
using UnityEngine.AI;


public class Enemy : Character          //inheritance
{
    public enum State
    {
        Idle,
        Fight
    }

    [SerializeField] private EnemyType type;

    private State currentState = State.Idle;
    private Transform currentTarget;
    private float wanderTime;
    private Vector3 startPosition;          //where the enemy starts
    public EnemyType Type => type;
    public State CurrentState => currentState;
    public override float Strength => type.Strength;

    private void Start()
    {
        startPosition = transform.position;
        _agent.speed = type.MoveSpeed;
        ApplyTint(type.IdleTint);

    }

    private void Update()
    {
        SenseTarget();
        HandleState();
    }

    private void SenseTarget()
    {
        Collider[] hits = Physics.OverlapSphere(transform.position, type.DetectionRadius, type.TargetLayer);

        if (hits.Length > 0) 
        {
            currentTarget = hits[0].transform;
            ChangeState(State.Fight);
        }
        else
        {
            currentTarget = null;
            ChangeState(State.Idle);
        }
    }


    private void HandleState()
    {
        switch (currentState)
        {
            case State.Idle:
                HandleIdle();
                break;
            case State.Fight:
                HandleFight();
                break;
        }
    }

    private void HandleIdle()
    {
        if (Time.time >= wanderTime || (!_agent.pathPending && _agent.remainingDistance < 0.5f))            //patrols around its starting point
            PickNewWanderDestination();
    }

    private void PickNewWanderDestination()
    {
        wanderTime = Time.time + type.WanderInterval;

        Vector3 randomDir = UnityEngine.Random.insideUnitSphere * type.WanderRadius;     //random point inside a sphere
        randomDir.y = 0f;
        Vector3 target = startPosition + randomDir;                         //around its start, so it stays in the center

        if (NavMesh.SamplePosition(target, out NavMeshHit hit, 2f, NavMesh.AllAreas))
            _agent.SetDestination(hit.position);
    }

    private void HandleFight()
    {
        if (currentTarget == null)
        {
            ChangeState(State.Idle);
            return;
        }

        if (NavMesh.SamplePosition(currentTarget.position, out NavMeshHit hit, 2f, NavMesh.AllAreas))
            _agent.SetDestination(hit.position);

        float dist = Vector3.Distance(transform.position, currentTarget.position);
        if (dist <= type.EatDistance)
            ResolveFight();

    }

    private void ResolveFight()
    {
        Creature creature = currentTarget.GetComponent<Creature>();
        if (creature == null || !creature.IsAvailable || !IsAvailable) return;

        IEdible loser;                                  //it can be eaten is IEdible
        if (creature.Strength >= type.Strength)
        {
            loser = this;                               // if the creature is stronger the enemy gets eaten
            GameManager.Instance.WinGame();
        }
        else
        {
            loser = creature;                           // if the enemy is stronger the creature gets eaten
            GameManager.Instance.GameOver(); 
        }

        loser.Consume();
    }

    private void ChangeState(State newState)
    {
        if (currentState == newState) return;

        currentState = newState;

        switch (currentState)
        {
            case State.Idle:
                ApplyTint(type.IdleTint);
                _agent.ResetPath();
                break;
            case State.Fight:
                ApplyTint(type.FightTint);
                break;
        }
    }
    
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, type.DetectionRadius);
    }
}

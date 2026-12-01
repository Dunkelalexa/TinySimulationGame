using UnityEngine;
using UnityEngine.AI;


[RequireComponent(typeof(NavMeshAgent))]

public class Enemy : MonoBehaviour, IEdible
{
    public enum State
    {
        Idle,
        Fight
    }

    [SerializeField] private EnemyType type;

    private NavMeshAgent _agent;
    private Renderer bodyRenderer;
    private State currentState = State.Idle;
    private Transform currentTarget;

    private bool eaten;

    public EnemyType Type => type;
    public State CurrentState => currentState;
    public Vector3 Position => transform.position;
    public bool IsAvailable => !eaten;

    private void Awake()
    {
        _agent = GetComponent<NavMeshAgent>();
        bodyRenderer = GetComponent<Renderer>();
    }

    private void Start()
    {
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
                break;
            case State.Fight:
                HandleFight();
                break;
        }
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

        Vector3 a = transform.position;
        Vector3 b = currentTarget.position;
        a.y = 0f;                                   
        b.y = 0f;

        if (Vector3.Distance(a, b) <= type.EatDistance)
            ResolveFight();

    }

    private void ResolveFight()
    {
        Creature creature = currentTarget.GetComponent<Creature>();
        if (creature == null || !creature.IsAvailable || !IsAvailable) return;

        IEdible loser;                                  //it can be eaten 
        if (creature.strength >= type.Strength)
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
    public float Consume()
    {
        if (eaten) return 0f;

        eaten = true;
        Destroy(gameObject);
        return type.Strength;
    }

    private void ApplyTint(Color tint)
    {
        Material mat = bodyRenderer.material;
        Color final = tint;
        final.a = 1f;
        mat.color = final;

    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, type.DetectionRadius);
    }
}

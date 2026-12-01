using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]

public class Creature : MonoBehaviour, IEdible
{
    public enum State
    {
        IdleWander,
        SeekFood,
        Flee
    }

    [SerializeField] private CreatureSpecies species;


    public float hunger = 0f;
    public float strength = 0f;
    
    //Internal State
    private float _currentVisualScale = 1f;

    private NavMeshAgent _agent;
    private State currentState = State.IdleWander;

    private Color baseColor = Color.white;

    private float nextWanderTime;
    private Transform currentFoodTarget;
    private Transform currentThreatTarget;

    private Renderer bodyRenderer;

    private float currentSpeed;
    private bool eaten;

    //properties
    public CreatureSpecies Species => species;
    public bool IsHungry => hunger >= species.HungerTresholdToSeekFood;
    public bool HasReachedDestination => !_agent.pathPending && _agent.remainingDistance < 0.5f;
    public State CurrentState => currentState;  
    public float Hunger => hunger;
    public Vector3 Position => transform.position;
    public bool IsAvailable => !eaten;


    private void Awake()
    {
        _agent = GetComponent<NavMeshAgent>();
        bodyRenderer = GetComponent<Renderer>();
    }

    private void Start()
    {
        currentSpeed = species.MoveSpeed;
        _agent.speed = species.MoveSpeed;   //telling what the speed will be

        _currentVisualScale = 1f;

        ChangeState(State.IdleWander);
        PickNewWanderDestination();
    }

    private void Update()
    {
        UpdateHunger();
        SenseThreats();
        SenseFood();                        //is sensing for food all the time because is in the update

        HandleState();
    }

    private void SenseThreats()
    {
        Collider[] hits = Physics.OverlapSphere(transform.position, species.ThreatDetecionRadius, species.ThreatLayer);

        if (hits.Length > 0)
        {
            Transform closestThreat = null;
            float closestDisT = Mathf.Infinity;

            foreach (Collider hit in hits)
            {
                float dist = Vector3.Distance(transform.position, hit.transform.position);
                if (dist < closestDisT)
                {
                    closestDisT = dist;
                    closestThreat = hit.transform;
                }
            }

            currentThreatTarget = closestThreat;
            ChangeState(State.Flee);
        }
        else
        {
            if (currentState == State.Flee)
            {
                currentThreatTarget = null;
                if (hunger >= species.HungerTresholdToSeekFood) ChangeState(State.SeekFood);
                else ChangeState(State.IdleWander);
            }
        }
    }

    private void UpdateHunger()
    {
        hunger += species.HungerIncreasePerSecond * Time.deltaTime;
        hunger = Mathf.Clamp(hunger, 0f, 1000f);
    }

    
    private void SenseFood()
    {
        if (currentState == State.Flee) return;         //checks that we are not fleeing

        if (hunger < species.HungerTresholdToSeekFood)
        {
            if (currentState != State.IdleWander) ChangeState(State.IdleWander);   //if the creature is not hungry it will go the idle state
            return;
        }

        /* if (currentState == State.SeekFood && currentFoodTarget != null) return; */ //if the creature is hungry and already found food- commented so the creature takes other food and doesnt lock in in one

        Collider[] hits = Physics.OverlapSphere(transform.position, species.FoodDetecionRadius, species.FoodLayer);         //puts everything that is inside the sphere that has a collider and the foodlayer in the array 
        if (hits.Length == 0)
        {
            ChangeState(State.IdleWander);
            currentFoodTarget = null;
            return;
        }

        Transform closestFood = null;
        float closestDisT = Mathf.Infinity;

        foreach (Collider hit in hits)
        {
            float dist = Vector3.Distance(transform.position, hit.transform.position);
            if (dist < closestDisT)
            {
                closestDisT = dist;
                closestFood = hit.transform;
            }
        }

        currentFoodTarget = closestFood;

        if (currentFoodTarget != null)
        {
            ChangeState(State.SeekFood);
            return;
        }
    }

    private void HandleState()
    {
        switch (currentState)
        {
            case State.IdleWander:
                HandleIdleWander();
                break;
            case State.SeekFood:
                HandleSeekFood();
                break;
            case State.Flee:
                HandleFlee();
                break;
        }
    }


    private void HandleSeekFood()
    {
        if (currentFoodTarget == null)
        {
            ChangeState(State.IdleWander);
            return;
        }

        SetDestinationOnNavMesh(currentFoodTarget.position);

        float dist = Vector3.Distance(transform.position, currentFoodTarget.transform.position);
        if (dist <= species.EatDistance)
            EatFood(currentFoodTarget.gameObject);
    }

    private void EatFood(GameObject food)
    {
        hunger = species.HungerWhenFull;
        FoodType foodType = food.GetComponent<Food>().foodType;

        Destroy(food);
        currentFoodTarget = null;

        _currentVisualScale = Mathf.Min(species.MaxVisualScale, _currentVisualScale + foodType.sizeGain);
        transform.localScale = Vector3.one * _currentVisualScale;
        currentSpeed = Mathf.Max(1.5f, currentSpeed + foodType.speedChange);     //minimun speed will be 1.5 so the creature wont be too slow
        strength += foodType.strength;

        if (hunger >= species.HungerTresholdToSeekFood) ChangeState(State.SeekFood);
        else ChangeState(State.IdleWander);
    }

    private void HandleFlee()
    {
        float distToThreat = Vector3.Distance(transform.position, currentThreatTarget.position);
        if (distToThreat < species.ThreatDetecionRadius)
        {
            Vector3 dirAway = (transform.position - currentThreatTarget.position).normalized;
            Vector3 FleeTarget = transform.position + dirAway * species.FleeDistance;
            SetDestinationOnNavMesh(FleeTarget);
        }
        else
        {
            currentThreatTarget = null;
            if (hunger >= species.HungerTresholdToSeekFood) ChangeState(State.SeekFood);
            else ChangeState(State.IdleWander);
        }
    }
    private void HandleIdleWander()
    {
        if (Time.time >= nextWanderTime || _agent.remainingDistance < 0.5f)
            PickNewWanderDestination();
    }

    private void PickNewWanderDestination()
    {
        nextWanderTime = Time.time + species.WanderInterval;

        Vector3 randomDir = UnityEngine.Random.insideUnitSphere * species.WanderRadius;             //asking for a random point in the sphere
        randomDir.y = 0f;
        Vector3 target = transform.position + randomDir;                                    //this the endpoint

        SetDestinationOnNavMesh(target);
    }

    void SetDestinationOnNavMesh(Vector3 target)
    {
        if (!_agent.enabled) return;

        if (NavMesh.SamplePosition(target, out NavMeshHit hit, species.WanderRadius, NavMesh.AllAreas))  //is checking if the point(target)touch the navmesh
        {
            _agent.speed = currentSpeed;
            _agent.SetDestination(hit.position);
        }
    }


    private void ChangeState(State newState)            //changed the name of IdleWander to newState
    {
        if (currentState == newState) return;

        currentState = newState;
        //TODO: Add event invoke

        switch (currentState)
        {
            case State.IdleWander:
                ApplyTint(species.IdleTint);
                break;
            case State.SeekFood:
                ApplyTint(species.SeekTint);
                break;
            case State.Flee:
                ApplyTint(species.FleeTint);
                break;
        }
    }
    public float Consume()
    {
        if (eaten) return 0f;

        eaten = true;
        Destroy(gameObject);
        return strength;
    }

    public void ApplyTint(Color tint)
    {
        Material mat = bodyRenderer.material;
        Color final = baseColor * tint;
        final.a = 1f;
        mat.color = final;
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(transform.position, species.FoodDetecionRadius);


    }
}

using UnityEngine;

[CreateAssetMenu(fileName = "EnemyType", menuName = "Scriptable Objects/EnemyType")]
public class EnemyType : ScriptableObject
{
    [Header("Identity")]
    [SerializeField] private string displayName = "Enemy";       
   

    [Header("Stats")]
    [SerializeField] private float moveSpeed = 3.5f;
    [SerializeField] private float strength = 3f;

    [Header("Perception")]
    [SerializeField] private float detectionRadius = 6f;
    [SerializeField] private float eatDistance = 2f;
    [SerializeField] private float wanderRadius = 3f;
    [SerializeField] private float wanderInterval = 3f;
    [SerializeField] private LayerMask targetLayer;


    [Header("Visual")]
    [SerializeField] private Color idleTint = Color.white;
    [SerializeField] private Color fightTint = Color.yellow;

    public string DisplayName => displayName;
   

    public float MoveSpeed => moveSpeed;
    public float Strength => strength;
    public float DetectionRadius => detectionRadius;
    public float EatDistance => eatDistance;
    public float WanderRadius => wanderRadius;
    public float WanderInterval => wanderInterval;

    public LayerMask TargetLayer => targetLayer;
    public Color IdleTint => idleTint;
    public Color FightTint => fightTint;

}

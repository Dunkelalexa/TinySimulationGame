using System.ComponentModel;
using UnityEngine;

[CreateAssetMenu(fileName = "CreatureSpecies", menuName = "Scriptable Objects/CreatureSpecies")]
public class CreatureSpecies : ScriptableObject
{
    [Header("Identity")]
    [SerializeField] private string displayName = "Creature";       //is going to let save values in unity
    [SerializeField] private Creature prefab;


    [Header("Movement")]
    public float moveSpeed = 3f;
    public float wanderRadius = 10f;
    public float wanderInterval = 3f;

    [Header("Needs / Hunger")]
    [SerializeField] private float maxHunger = 0f;
    [SerializeField] private float hungerIncreasePerSecond = 2f;
    [SerializeField] private float hungerTresholdToSeekFood = 40f;
    [SerializeField] private float hungerWhenFull = 5f;

    [Header("Perception")]
    [SerializeField] private LayerMask foodLayer;
    [SerializeField] private LayerMask threatLayer;
    [SerializeField] private float foodDetecionRadius = 15f;
    [SerializeField] private float threatDetecionRadius = 10f;
    [SerializeField] private float eatDistance = 1.2f;
    [SerializeField] private float fleeDistance = 12f;

    [Header("Visual")]
    [SerializeField] private Color idleTint = Color.white;
    [SerializeField] private Color seekTint = Color.yellow;
    [SerializeField] private Color fleeTint = Color.red;

    [Header("Growth")]
    [SerializeField] private float sizeIncreasePerFood = 0.2f;
    [SerializeField] private float maxVisualScale = 3f;


    public string DisplayName => displayName;
    public Creature Prefab => prefab;

    public float MoveSpeed => moveSpeed;
    public float WanderRadius => wanderRadius;
    public float WanderInterval => wanderInterval;
    public float MaxHunger => maxHunger;
    public float HungerIncreasePerSecond => hungerIncreasePerSecond;
    public float HungerTresholdToSeekFood => hungerTresholdToSeekFood;
    public float HungerWhenFull => hungerWhenFull;

    public LayerMask FoodLayer => foodLayer;
    public LayerMask ThreatLayer => threatLayer;
    public float FoodDetecionRadius => foodDetecionRadius;
    public float ThreatDetecionRadius => threatDetecionRadius;
    public float EatDistance => eatDistance;
    public float FleeDistance => fleeDistance;
    public Color IdleTint => idleTint;
    public Color SeekTint => seekTint;
    public Color FleeTint => fleeTint;
    public float SizeIncreasePerFood => sizeIncreasePerFood;
    public float MaxVisualScale => maxVisualScale;

}

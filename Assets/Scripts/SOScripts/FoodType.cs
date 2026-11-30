using UnityEngine;

[CreateAssetMenu(fileName = "FoodType", menuName = "Scriptable Objects/FoodType")]

public class FoodType : ScriptableObject
{
    [Header("Type of Food")]
    [SerializeField] private string displayName = "Food";
    [SerializeField] private Food prefab;

    [Header("Attributes")]
    public Color color;
    public float sizeGain;
    public float speedChange;
    public float strength;


    public string DisplayName => displayName;
    public Food Prefab => prefab;

}

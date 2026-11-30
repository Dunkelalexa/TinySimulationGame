using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class FoodSpawner : ClickSpawner
{
    [Header("Spawn Properties")]
    [SerializeField] private FoodType foodType;
    [SerializeField] private float heightOffset = 1f;


    protected override void spawn(Vector3 point)
    {
        Instantiate(foodType.Prefab, point + Vector3.up * heightOffset, Quaternion.identity);
    }
}

using UnityEngine;
using UnityEngine.UIElements;

public interface IEdible
{
    Vector3 Position { get; }               //where it is in the world
    bool IsAvailable { get; }               //false after eaten, so it cant be eaten twice by mistake
    float Consume();                        
}

public static class Edible
{
    public static bool IsValid(IEdible edible)
    {
        if (edible is Object unityObject)
            return unityObject != null && edible.IsAvailable;   //checks the object exists and can be eaten

        return edible != null && edible.IsAvailable;
    }
}
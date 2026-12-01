using UnityEngine;

public class IsometricCamera : MonoBehaviour
{
    [SerializeField] private Transform target;
    [SerializeField] private Vector3 offset = new Vector3(-10f, 10f, -10f);

    private void LateUpdate()                  //runs after the player moved in that frame
    {
        if (target == null) return;
        transform.position = target.position + offset;
    }
}

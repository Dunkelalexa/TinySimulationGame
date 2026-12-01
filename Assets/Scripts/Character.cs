using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public abstract class Character : MonoBehaviour, IEdible
{
    protected NavMeshAgent _agent;                  //protected so the children can use it
    protected Renderer bodyRenderer;

    private bool eaten;                             

    //IEdible
    public Vector3 Position => transform.position;
    public bool IsAvailable => !eaten;

    public abstract float Strength { get; }         //each subclass will decide it

    protected virtual void Awake()
    {
        _agent = GetComponent<NavMeshAgent>();
        bodyRenderer = GetComponent<Renderer>();
    }

    //characters can eat each other
    public float Consume()
    {
        if (eaten) return 0f;

        eaten = true;
        Destroy(gameObject);
        return Strength;
    }

    //to change the color of the states
    public void ApplyTint(Color tint)
    {
        Material mat = bodyRenderer.material;
        Color final = tint;
        final.a = 1f;
        mat.color = final;
    }
}
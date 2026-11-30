using UnityEngine;

public class Food : MonoBehaviour, IEdible
{
    [SerializeField] private float nutrition = 40f;
    [SerializeField] private FoodType type;

    private bool eaten;
    private Renderer bodyRenderer;

    public Vector3 Position => transform.position;
    public bool IsAvailable => !eaten;

    public FoodType foodType => type;

    public float Consume()
    {
        if (eaten) return 0f;

        eaten = true;
        Destroy(gameObject);
        return nutrition;
    }

    private void Awake()
    {
        bodyRenderer = GetComponent<Renderer>();
    }

    private void Start()
    {
        ApplyTint(type.color);
    }

    public void ApplyTint(Color tint)
    {
        Material mat = bodyRenderer.material;
        Color final = tint;
        final.a = 1f;
        mat.color = final;
    }
}

using UnityEngine;

public class Blocks : MonoBehaviour
{
    public BlockType blockType;

    public enum BlockType
    {
        Ice,
        Metal,
        Slime,
        Cloud,
        none
    }
    private Rigidbody2D rb;
    private SpriteRenderer sr;
    void ApplyProperties()
    {
        if (rb == null) return;

        switch (blockType)
        {
            case BlockType.Ice:
                rb.gravityScale = 1f;
                rb.linearDamping = 0f;
                sr.color = Color.cyan;
                break;

            case BlockType.Metal:
                rb.mass = 2f;
                rb.gravityScale = 1f;
                sr.color = Color.gray;
                break;

            case BlockType.Slime:
                rb.sharedMaterial = Resources.Load<PhysicsMaterial2D>("Bouncy");
                sr.color = Color.green;
                break;

            case BlockType.Cloud:
                rb.gravityScale = 0.3f;
                sr.color = Color.white;
                break;

            case BlockType.none:
                sr.color = Color.white;
                break;
        }
    }
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        sr = GetComponent<SpriteRenderer>();

        ApplyProperties();
    }
}

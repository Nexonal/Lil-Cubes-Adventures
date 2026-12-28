using UnityEngine;
using System.Collections;

public class PlayerAbsorb : MonoBehaviour
{
    [Header("Player Colors")]
    public SpriteRenderer spriteRenderer;

    [Header("Current Power")]
    public Blocks.BlockType currentPower;
    private bool canAbsorb;
    private Blocks nearbyBlock;

    [SerializeField] private GameObject blockPrefab;
    [SerializeField] private Transform spitPoint;
    [SerializeField] private float spitForce = 8f;

    public PhysicsMaterial2D slimeMaterial;
    public Rigidbody2D rb;

    private Blocks.BlockType? heldBlock = null;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    IEnumerator ReenableCollision(Collider2D blockCol, Collider2D playerCol)
    {
        yield return new WaitForSeconds(0.2f);

        if (blockCol != null && playerCol != null)
        {
            Physics2D.IgnoreCollision(blockCol, playerCol, false);
        }
    }
    void ResetPowers()
    {
        rb.mass = 1f;
        rb.gravityScale = 1f;
        rb.linearDamping = 1f;
        rb.sharedMaterial = null;

        spriteRenderer.color = Color.white;
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        Blocks block = collision.GetComponent<Blocks>();

        if (block != null)
        {
            canAbsorb = true;
            nearbyBlock = block;
        }
    }
    private void OnTriggerExit2D(Collider2D collision)
    {
        Blocks block = collision.GetComponent<Blocks>();

        if (block != null)
        {
            canAbsorb = false;
            nearbyBlock = null;
        }
    }

    void ApplyPower(Blocks.BlockType power)
    {
        ResetPowers();

        switch (power)
        {


            case Blocks.BlockType.Ice:
                rb.linearDamping = 0;
                spriteRenderer.color = Color.lightCyan;
                Debug.Log("Ice Power: Freeze enemies");
                break;

            case Blocks.BlockType.Metal:

                spriteRenderer.color = Color.gray;
                rb.mass = 1.5f;
        
                Debug.Log("Metal Power: Higher defense");
                break;

            case Blocks.BlockType.Slime:
                spriteRenderer.color = Color.green;

                rb.sharedMaterial = slimeMaterial;

                Debug.Log("Slime: Faster movement");
                break;

            case Blocks.BlockType.Cloud:

                rb.gravityScale = 0.3f;
                Debug.Log("Cloud: low gravity");
                break;

        }
    }
    void AbsorbBlock()
    {
        if (heldBlock != null) return;
        if (nearbyBlock == null) return;

        heldBlock = nearbyBlock.blockType;
        currentPower = nearbyBlock.blockType;

        ApplyPower(currentPower);

        Destroy(nearbyBlock.gameObject);

        nearbyBlock = null;
        canAbsorb = false;
    }

    void spitBlock()
    {
        if (heldBlock == null)
            return;

        Vector3 mouseWorld = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        mouseWorld.z = 0f;

        Vector2 dir = (mouseWorld - spitPoint.position).normalized;

        Vector3 spawnPos = spitPoint.position + (Vector3)(dir * 0.6f);

        GameObject block = Instantiate(blockPrefab, spawnPos, Quaternion.identity);

        Blocks blockScript = block.GetComponent<Blocks>();
        blockScript.blockType = heldBlock.Value;

        Rigidbody2D blockRb = block.GetComponent<Rigidbody2D>();
        Collider2D blockCol = block.GetComponent<Collider2D>();
        Collider2D playerCol = GetComponent<Collider2D>();

        Physics2D.IgnoreCollision(blockCol, playerCol, true);
        StartCoroutine(ReenableCollision(blockCol, playerCol));

        if (blockRb != null)
        {
            blockRb.linearVelocity = dir * spitForce;
        }

        heldBlock = null;

        currentPower = default;
        ResetPowers();

    }

    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (canAbsorb && Input.GetKeyDown(KeyCode.E))
        {
            AbsorbBlock();
        }
        if (Input.GetKeyDown(KeyCode.Q))
        {
            spitBlock();
        }
    }
}

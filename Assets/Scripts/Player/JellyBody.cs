using UnityEngine;

public class JellyBody : MonoBehaviour
{
    public float stretchFactor = 0.2f;
    public float smooth = 8f;

    [SerializeField] float swayStrength = 5f;
    [SerializeField] float swaySmoothness = 8f;

    private Rigidbody2D rb;
    private Vector3 originalScale;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        originalScale = transform.localScale;
    }

    void Update()
    {
        Vector2 velocity = rb.linearVelocity;

        // how fast player is moving
        float speed = velocity.magnitude;

        // stretch direction
        Vector3 targetScale = originalScale;

        if (speed > 0.1f)
        {
            Vector2 dir = velocity.normalized;

            // stretch horizontally/vertically based on movement
            targetScale.x = originalScale.x + Mathf.Abs(dir.x) * speed * stretchFactor;
            targetScale.y = originalScale.y + Mathf.Abs(dir.y) * speed * stretchFactor;

            // squash compensation (keeps volume feeling)
            float squash = 1f / (1f + speed * stretchFactor);
            targetScale *= squash;
        }

        transform.localScale = Vector3.Lerp(
            transform.localScale,
            targetScale,
            Time.deltaTime * smooth
        );
    }
    float currentAngle;

    void LateUpdate()
    {
        float targetAngle = -rb.linearVelocity.x * swayStrength;

        currentAngle = Mathf.Lerp(
            currentAngle,
            targetAngle,
            Time.deltaTime * swaySmoothness
        );

        transform.rotation = Quaternion.Euler(
            0,
            0,
            currentAngle
        );
    }

}

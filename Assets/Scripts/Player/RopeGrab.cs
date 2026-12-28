using UnityEngine;

public class RopeGrab : MonoBehaviour
{
    private HingeJoint2D ropeJoint;
    private Rigidbody2D rb;

    [SerializeField] private float releaseBoost = 3f;


    public void Attach(Rigidbody2D ropeEnd)
    {
        if (ropeJoint != null) return;

        ropeJoint = gameObject.AddComponent<HingeJoint2D>();
        ropeJoint.connectedBody = ropeEnd;
    }
    void Release()
    {
        Rigidbody2D ropeRb = ropeJoint.connectedBody;

 
        Vector2 ropeVelocity = ropeRb.linearVelocity;

        Destroy(ropeJoint);

        rb.linearVelocity = ropeVelocity * releaseBoost;
    }



    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
        if (ropeJoint != null && Input.GetKeyDown(KeyCode.Space))
        {
            Release();
        }
    }
}
